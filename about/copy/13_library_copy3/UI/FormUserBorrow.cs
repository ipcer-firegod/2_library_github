using _13_library.Core.Common;
using _13_library.Core.DTOs;
using _13_library.Data.Database;
using _13_library.Data.Repositories;
using _13_library.Service.Implementations;
using _13_library.Service.Interfaces;
using _13_library.Service.Validation;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _13_library
{
    public partial class FormUserBorrow : Form
    {
        private readonly IBookService _bookService;
        private readonly IBorrowService _borrowService;
        private readonly int _currentUserId;

        public FormUserBorrow(UserDto user)
        {
            InitializeComponent();

            // 加载配置文件 // 是这样吗？？
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // 初始化服务
            _currentUserId = user.Id;
            var databaseHelper = new MysqlHelper(configuration);
            var bookRepository = new BookRepository(databaseHelper);
            var borrowRepository = new BorrowRepository(databaseHelper);
            _bookService = new BookService(bookRepository, borrowRepository);
            _borrowService = new BorrowService(borrowRepository, new BorrowValidator());

            // 加载可用图书
            LoadAvailableBooks();
            // 加载借阅历史
            LoadBorrowHistory();
        }

        #region 图书借阅相关方法
        private void LoadAvailableBooks()
        {
            var availableBooks = _bookService.GetAvailableBooks();
            if (availableBooks != null)
            {
                dgvBorrow.DataSource = availableBooks.ToList();
                // 设置列标题
                SetBorrowGridColumns();
            }
        }
        private void SetBorrowGridColumns()
        {
            // 隐藏不需要的列
            dgvBorrow.Columns["Id"].HeaderText = "图书ID";
            dgvBorrow.Columns["Title"].HeaderText = "书名";
            dgvBorrow.Columns["Author"].HeaderText = "作者";
            dgvBorrow.Columns["ISBN"].HeaderText = "ISBN";
            dgvBorrow.Columns["PublicationDate"].HeaderText = "出版日期";
            dgvBorrow.Columns["IsAvailable"].HeaderText = "可借";
            dgvBorrow.Columns["TotalCopies"].HeaderText = "总数量";
            dgvBorrow.Columns["AvailableCopies"].HeaderText = "可借数量";
            dgvBorrow.Columns["Description"].HeaderText = "描述";
            // 设置列宽
            dgvBorrow.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }


        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("请输入搜索关键词");
                return;
            }

            // 根据选择的查询方式进行搜索
            IEnumerable<BookDto>? books = null;
            switch (cmbSearch.SelectedIndex)
            {
                case 0: // 按书名
                    books = _bookService.SearchBooks(keyword);
                    break;
                case 1: // 按作者
                    books = _bookService.SearchBooks(keyword); // 假设SearchBooks可以搜索作者
                    break;
                case 2: // 按ISBN
                    books = _bookService.SearchBooks(keyword); // 假设SearchBooks可以搜索ISBN
                    break;
            }

            if (books != null && books.Any())
            {
                dgvBorrow.DataSource = books.ToList();
                SetBorrowGridColumns();
            }
            else
            {
                MessageBox.Show("未找到匹配的图书");
            }
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            if (dgvBorrow.SelectedRows.Count == 0)
            {
                MessageBox.Show("请选择要借阅的图书");
                return;
            }

            // 获取选中图书的ID
            int bookId = (int)dgvBorrow.SelectedRows[0].Cells["Id"].Value;

            // 调用借阅服务
            OperationResult result = _bookService.BorrowBook(bookId, _currentUserId);
            if (result.Success)
            {
                MessageBox.Show(result.Message, "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // 强制刷新图书列表和借阅历史
                LoadAvailableBooks();
                LoadBorrowHistory();
            }
            else
            {
                MessageBox.Show(result.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // 即使失败也刷新，确保数据一致性
                LoadAvailableBooks();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAvailableBooks();
            txtSearch.Text = string.Empty;
        }
        #endregion


        #region 图书归还相关方法
        private void LoadBorrowHistory()
        {
            var borrowHistory = _borrowService.GetBorrowRecordsByUserId(_currentUserId);
            if (borrowHistory != null)
            {
                // 只显示未归还的借阅记录
                var unreturnedRecords = borrowHistory.Where(r => r.ReturnDate == null).ToList();
                dgvBorrowHistory.DataSource = unreturnedRecords;
                SetHistoryGridColumns();
            }
        }
        private void SetHistoryGridColumns()
        {
            // 设置列标题
            dgvBorrowHistory.Columns["Id"].HeaderText = "记录ID";
            dgvBorrowHistory.Columns["BookId"].HeaderText = "图书ID";
            dgvBorrowHistory.Columns["BookTitle"].HeaderText = "图书名称";
            dgvBorrowHistory.Columns["BorrowDate"].HeaderText = "借阅日期";
            dgvBorrowHistory.Columns["DueDate"].HeaderText = "应还日期";
            dgvBorrowHistory.Columns["ReturnDate"].HeaderText = "归还日期";

            // 设置列宽
            dgvBorrowHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }


        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (dgvBorrowHistory.SelectedRows.Count == 0)
            {
                MessageBox.Show("请选择要归还的图书");
                return;
            }

            // 获取选中记录的ID
            int recordId = (int)dgvBorrowHistory.SelectedRows[0].Cells["Id"].Value;

            // 调用归还服务
            OperationResult result = _borrowService.ReturnBook(recordId, DateTime.Now);

            if (result.Success)
            {
                MessageBox.Show("归还成功");
                // 刷新借阅历史和图书列表
                LoadBorrowHistory();
                LoadAvailableBooks();
            }
            else
            {
                MessageBox.Show("归还失败: " + result.Message);
            }
        }

        private void btnRenew_Click(object sender, EventArgs e)
        {
            if (dgvBorrowHistory.SelectedRows.Count == 0)
            {
                MessageBox.Show("请选择要延长借期的图书");
                return;
            }

            // 获取选中记录
            int recordId = (int)dgvBorrowHistory.SelectedRows[0].Cells["Id"].Value;
            var record = _borrowService.GetBorrowRecordById(recordId);

            if (record == null)
            {
                MessageBox.Show("未找到该借阅记录");
                return;
            }

            // 延长借期（例如延长14天）
            record.DueDate = record.DueDate.AddDays(14);

            // 更新借阅记录
            OperationResult result = _borrowService.UpdateBorrowRecord(record);

            if (result.Success)
            {
                MessageBox.Show("延长借期成功，新的还书日期为: " + record.DueDate.ToShortDateString());
                LoadBorrowHistory();
            }
            else
            {
                MessageBox.Show("延长借期失败: " + result.Message);
            }
        }

        private void btnRefresh2_Click(object sender, EventArgs e)
        {
            LoadBorrowHistory();
        }


        #endregion

    }
}
