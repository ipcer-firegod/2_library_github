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
    public partial class FormBorrowManage : Form
    {
        private readonly IBorrowService _borrowService;
        public FormBorrowManage(IBorrowService borrowService)
        {
            _borrowService = borrowService;
            InitializeComponent();

            searchControlRecord2.SetSearchOptions(new List<string> { "书名", "借阅者用户名", "借阅日期", "到期日期" });

            searchControlRecord2.OnSearch += SearchControlRecord_OnSearch;

            LoadUserBorrowRecords();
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
            var userRecords = allRecords.Data;

            IEnumerable<BorrowRecordDto> filtered = userRecords;
            if (!string.IsNullOrEmpty(e.SearchText))
            {
                switch (e.SearchType)
                {
                    case "书名":
                        filtered = userRecords.Where(r => r.BookTitle?.Contains(e.SearchText) == true);
                        break;
                    case "借阅者用户名":
                        filtered = userRecords.Where(r => r.BookTitle?.Contains(e.SearchText) == true);
                        break;
                    case "借阅日期":
                        filtered = userRecords.Where(r => r.BorrowDate.ToString("yyyy-MM-dd").Contains(e.SearchText));
                        break;
                    case "到期日期":
                        filtered = userRecords.Where(r => r.DueDate.ToString("yyyy-MM-dd").Contains(e.SearchText));
                        break;
                }
            }
            searchControlRecord2.SetSearchResult(ToBorrowRecordDataTable(filtered));
        }

        // 加载当前用户借阅记录
        private void LoadUserBorrowRecords()
        {
            //var allRecords = _borrowService.Search($"{_currentUser.Id}", "UserId");
            var result = _borrowService.GetAll();
            if (result.Success)
            {
                var userRecords = result.Data;
                searchControlRecord2.SetSearchResult(ToBorrowRecordDataTable(userRecords));
            }
        }

        // 工具：BorrowRecordDto列表转DataTable
        private DataTable ToBorrowRecordDataTable(IEnumerable<BorrowRecordDto> records)
        {
            var dt = new DataTable();
            dt.Columns.Add("Id", typeof(int));
            dt.Columns.Add("书名", typeof(string));
            dt.Columns.Add("借阅者用户名", typeof(string));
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

    }
}
