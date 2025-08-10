using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using _13_library.Core.DTOs;
using _13_library.Service.Interfaces;

namespace _13_library
{
    public partial class FormBookManage : Form
    {
        private readonly IBookService _bookService;
        public FormBookManage(IBookService bookService)
        {
            _bookService = bookService;
            InitializeComponent();

            searchControlBook2.SetSearchOptions(new List<string> { "书名", "作者", "ISBN", "描述" });

            searchControlBook2.OnSearch += SearchControlBook_OnSearch;

            // 初始加载
            LoadBooks();

        }

        // 查询图书
        private void SearchControlBook_OnSearch(object sender, UI.SearchControl.SearchEventArgs e)
        {
            var field = e.SearchType switch
            {
                "书名" => "Title",
                "作者" => "Author",
                "ISBN" => "ISBN",
                "描述" => "Description",
                _ => null
            };
            var result = _bookService.Search(e.SearchText, field);
            if (result.Success)
                searchControlBook2.SetSearchResult(ToBookDataTable(result.Data));
            else
                MessageBox.Show(result.Message);
        }

        // 加载图书
        private void LoadBooks()
        {
            var result = _bookService.GetAll();
            if (result.Success)
            {
                var available = result.Data;
                searchControlBook2.SetSearchResult(ToBookDataTable(available));
            }
        }

        // 工具：BookDto列表转DataTable
        private DataTable ToBookDataTable(IEnumerable<BookDto> books)
        {
            var dt = new DataTable();
            dt.Columns.Add("Id", typeof(int));
            dt.Columns.Add("书名", typeof(string));
            dt.Columns.Add("作者", typeof(string));
            dt.Columns.Add("ISBN", typeof(string));
            dt.Columns.Add("出版日期", typeof(string));
            dt.Columns.Add("可借册数", typeof(int));
            dt.Columns.Add("总册数", typeof(int));
            dt.Columns.Add("描述", typeof(string));

            foreach (var b in books)
            {
                dt.Rows.Add(b.Id, b.Title, b.Author, b.ISBN, b.PublicationDate.ToString("yyyy-MM-dd"), b.AvailableCopies, b.TotalCopies, b.Description);
            }
            return dt;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // 确保所有编辑都已提交
                searchControlBook2.DgvShow.EndEdit();

                // 获取所有行并排除新行模板
                var rows = searchControlBook2.DgvShow.Rows.Cast<DataGridViewRow>()
                    .Where(r => !r.IsNewRow).ToList();

                if (rows.Count == 0)
                {
                    MessageBox.Show("请先在表格中输入图书信息");
                    return;
                }

                // 获取最后一行作为新添加的数据行
                var newRow = rows.Last();

                // 创建图书DTO对象
                var bookDto = new BookDto
                {
                    Title = newRow.Cells["书名"].Value.ToString(),
                    Author = newRow.Cells["作者"].Value.ToString(),
                    ISBN = newRow.Cells["ISBN"].Value.ToString(),
                    PublicationDate = DateTime.Parse(newRow.Cells["出版日期"].Value.ToString()),
                    AvailableCopies = Convert.ToInt32(newRow.Cells["可借册数"].Value),
                    TotalCopies = Convert.ToInt32(newRow.Cells["总册数"].Value),
                    Description = newRow.Cells["描述"].Value.ToString()

                };

                var result = _bookService.Add(bookDto);
                if (result.Success)
                {
                    MessageBox.Show("添加成功");
                    LoadBooks(); // 刷新数据显示
                }
                else
                {
                    MessageBox.Show(result.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("添加失败: " + ex.Message);
            }
        }

        private void btnModify_Click(object sender, EventArgs e)
        {
            if (searchControlBook2.DgvShow.CurrentRow == null)
            {
                MessageBox.Show("请选择要修改的图书");
                return;
            }

            try
            {
                var currentRow = searchControlBook2.DgvShow.CurrentRow;
                var bookId = Convert.ToInt32(currentRow.Cells["Id"].Value);
                var bookDto = new BookDto
                {
                    Id = bookId,
                    Title = currentRow.Cells["书名"].Value.ToString(),
                    Author = currentRow.Cells["作者"].Value.ToString(),
                    ISBN = currentRow.Cells["ISBN"].Value.ToString(),
                    PublicationDate = DateTime.Parse(currentRow.Cells["出版日期"].Value.ToString()),
                    AvailableCopies = Convert.ToInt32(currentRow.Cells["可借册数"].Value),
                    TotalCopies = Convert.ToInt32(currentRow.Cells["总册数"].Value),
                    Description = currentRow.Cells["描述"].Value.ToString()


                };

                var result = _bookService.Update(bookDto);
                if (result.Success)
                {
                    MessageBox.Show("修改成功");
                    LoadBooks(); // 刷新数据
                }
                else
                {
                    MessageBox.Show(result.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("修改失败: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (searchControlBook2.DgvShow.CurrentRow == null)
            {
                MessageBox.Show("请选择要删除的图书");
                return;
            }

            if (MessageBox.Show("确定要删除选中的图书吗?", "确认", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                var bookId = Convert.ToInt32(searchControlBook2.DgvShow.CurrentRow.Cells["Id"].Value);
                var result = _bookService.Delete(bookId);
                if (result.Success)
                {
                    // 从DgvShow中移除行
                    searchControlBook2.DgvShow.Rows.RemoveAt(searchControlBook2.DgvShow.CurrentRow.Index);
                    MessageBox.Show("删除成功");
                }
                else
                {
                    MessageBox.Show(result.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("删除失败: " + ex.Message);
            }
        }
    }
}
