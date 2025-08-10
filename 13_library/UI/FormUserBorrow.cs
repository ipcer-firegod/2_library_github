using _13_library.Core.DTOs;
using _13_library.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace _13_library
{
    public partial class FormUserBorrow : Form
    {
        private readonly UserDto _currentUser;
        private readonly IBookService _bookService;
        private readonly IBorrowService _borrowService;

        public FormUserBorrow(UserDto user, IBookService bookService, IBorrowService borrowService)
        {
            _currentUser = user;
            _bookService = bookService;
            _borrowService = borrowService;
            InitializeComponent();

            // 设置查询控件选项
            searchControlBook.SetSearchOptions(new List<string> { "书名", "作者", "ISBN", "描述" });
            searchControlRecord.SetSearchOptions(new List<string> { "书名", "借阅者姓名", "借阅日期", "到期日期" });


            // 绑定事件
            searchControlBook.OnSearch += SearchControlBook_OnSearch;
            searchControlRecord.OnSearch += SearchControlRecord_OnSearch;

            // btnBorrow.Click += BtnBorrow_Click;
            // btnReturn.Click += BtnReturn_Click;
            // btnRenew.Click += BtnRenew_Click;

            // 初始加载
            LoadAvailableBooks();
            LoadUserBorrowRecords();

            //// 加载配置文件 // 是这样吗？？
            //var configuration = new ConfigurationBuilder()
            //    .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            //    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            //    .Build();
        }

        // 查询可借图书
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
                searchControlBook.SetSearchResult(ToBookDataTable(result.Data));
            else
                MessageBox.Show(result.Message);
        }

        // 查询我的借阅记录
        private void SearchControlRecord_OnSearch(object sender, UI.SearchControl.SearchEventArgs e)
        {
            var allRecords = _borrowService.GetAll();
            if (!allRecords.Success)
            {
                MessageBox.Show(allRecords.Message);
                return;
            }
            var userRecords = allRecords.Data.Where(r => r.UserId == _currentUser.Id);

            IEnumerable<BorrowRecordDto> filtered = userRecords;
            if (!string.IsNullOrEmpty(e.SearchText))
            {
                switch (e.SearchType)
                {
                    case "书名":
                        filtered = userRecords.Where(r => r.BookTitle?.Contains(e.SearchText) == true);
                        break;
                    case "借阅者姓名":
                        filtered = userRecords.Where(r => r.UserName?.Contains(e.SearchText) == true);
                        break;
                    case "借阅日期":
                        filtered = userRecords.Where(r => r.BorrowDate.ToString("yyyy-MM-dd").Contains(e.SearchText));
                        break;
                    case "到期日期":
                        filtered = userRecords.Where(r => r.DueDate.ToString("yyyy-MM-dd").Contains(e.SearchText));
                        break;
                }
            }
            searchControlRecord.SetSearchResult(ToBorrowRecordDataTable(filtered));
        }

        // 加载可借图书
        private void LoadAvailableBooks()
        {
            var result = _bookService.GetAll();
            if (result.Success)
            {
                var available = result.Data.Where(b => b.AvailableCopies > 0);
                searchControlBook.SetSearchResult(ToBookDataTable(available));
            }
        }

        // 加载当前用户借阅记录
        private void LoadUserBorrowRecords()
        {
            //var allRecords = _borrowService.Search($"{_currentUser.Id}", "UserId");
            var result = _borrowService.GetAll();//Search($"{_currentUser.Id}", "UserId");
            if (result.Success)
            {
                var userRecords = result.Data.Where(r => r.UserId == _currentUser.Id);
                searchControlRecord.SetSearchResult(ToBorrowRecordDataTable(userRecords));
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

        // 工具：BorrowRecordDto列表转DataTable
        private DataTable ToBorrowRecordDataTable(IEnumerable<BorrowRecordDto> records)
        {
            var dt = new DataTable();
            dt.Columns.Add("Id", typeof(int));
            dt.Columns.Add("书名", typeof(string));
            dt.Columns.Add("借阅者姓名", typeof(string));
            dt.Columns.Add("借阅日期", typeof(string));
            dt.Columns.Add("到期日期", typeof(string));
            dt.Columns.Add("归还日期", typeof(string));
            dt.Columns.Add("备注", typeof(string));
            foreach (var r in records)
            {
                dt.Rows.Add(r.Id, r.BookTitle, r.UserName, r.BorrowDate.ToString("yyyy-MM-dd"), r.DueDate.ToString("yyyy-MM-dd"),
                    r.ReturnDate?.ToString("yyyy-MM-dd") ?? "", r.Notes ?? "");
            }
            return dt;
        }


        // 借书
        private void btnBorrow_Click(object sender, EventArgs e)
        {
            var dt = searchControlBook.Controls.OfType<DataGridView>().FirstOrDefault();
            if (dt == null || dt.SelectedRows.Count == 0)
            {
                MessageBox.Show("请选择要借阅的图书");
                return;
            }
            var row = dt.SelectedRows[0];
            int bookId = Convert.ToInt32(row.Cells["Id"].Value);

            var borrowDto = new BorrowRecordDto
            {
                BookId = bookId,
                UserId = _currentUser.Id,
                BorrowDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(30)
            };
            var result = _borrowService.Add(borrowDto);
            if (result.Success)
            {
                MessageBox.Show("借阅成功！");
                LoadAvailableBooks();
                LoadUserBorrowRecords();
            }
            else
            {
                MessageBox.Show($"借阅失败：{result.Message}");
            }
        }


        // 归还
        private void btnReturn_Click(object sender, EventArgs e)
        {
            var dt = searchControlRecord.Controls.OfType<DataGridView>().FirstOrDefault();
            if (dt == null || dt.SelectedRows.Count == 0)
            {
                MessageBox.Show("请选择要归还的记录");
                return;
            }
            var row = dt.SelectedRows[0];
            int recordId = Convert.ToInt32(row.Cells["Id"].Value);

            // 检查借阅记录是否已归还 //
            var borrowRecordResult = _borrowService.GetById(recordId);
            if (!borrowRecordResult.Success)
            {
                MessageBox.Show($"获取借阅记录失败：{borrowRecordResult.Message}");
                return;
            }
            var borrowRecord = borrowRecordResult.Data;
            if (borrowRecord.ReturnDate != null)
            {
                MessageBox.Show("该图书已经归还，无法重复归还！");
                return;
            }

            var result = _borrowService.ReturnBook(recordId);
            if (result.Success)
            {
                MessageBox.Show("归还成功！");
                LoadAvailableBooks();
                LoadUserBorrowRecords();
            }
            else
            {
                MessageBox.Show($"归还失败：{result.Message}");
            }
        }

        // 续借
        private void btnRenew_Click(object sender, EventArgs e)
        {
            var dt = searchControlRecord.Controls.OfType<DataGridView>().FirstOrDefault();
            if (dt == null || dt.SelectedRows.Count == 0)
            {
                MessageBox.Show("请选择要续借的记录");
                return;
            }
            var row = dt.SelectedRows[0];
            int recordId = Convert.ToInt32(row.Cells["Id"].Value);

            // 检查借阅记录是否已归还 //
            var borrowRecordResult = _borrowService.GetById(recordId);
            if (!borrowRecordResult.Success)
            {
                MessageBox.Show($"获取借阅记录失败：{borrowRecordResult.Message}");
                return;
            }
            var borrowRecord = borrowRecordResult.Data;
            if (borrowRecord.ReturnDate != null)
            {
                MessageBox.Show("该图书已经归还，无法续借！");
                return;
            }
            
            // 这里假设续借就是延长到期日30天
            var allRecords = _borrowService.Search($"{_currentUser.Id}", "UserId");
            var record = allRecords.Data.FirstOrDefault(r => r.Id == recordId && r.UserId == _currentUser.Id);
            if (record == null)
            {
                MessageBox.Show("未找到该借阅记录");
                return;
            }
            record.DueDate = record.DueDate.AddDays(30);
            var result = _borrowService.Update(record);
            if (result.Success)
            {
                MessageBox.Show("续借成功！");
                LoadUserBorrowRecords();
            }
            else
            {
                MessageBox.Show($"续借失败：{result.Message}");
            }
        }


    }
}