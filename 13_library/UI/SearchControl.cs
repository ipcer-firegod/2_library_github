using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _13_library.UI
{
    public partial class SearchControl : UserControl
    {
        // // Add this public property to access the data source safely
        public DataGridView DgvShow
        {
            get => dgvShow;
            set => dgvShow = value;
        }

        // 定义查询事件参数类
        public class SearchEventArgs : EventArgs
        {
            public string SearchType { get; set; }
            public string SearchText { get; set; }
        }

        // 定义查询事件
        public event EventHandler<SearchEventArgs> OnSearch;


        public SearchControl()
        {
            InitializeComponent();
        }

        // 设置查询方式下拉框选项
        public void SetSearchOptions(List<string> options)
        {
            cmbSearch.Items.Clear();
            cmbSearch.Items.AddRange(options.ToArray());
            if (options.Count > 0)
                cmbSearch.SelectedIndex = 0;
        }

        // 设置查询结果显示
        public void SetSearchResult(DataTable data)
        {
            dgvShow.DataSource = data;
            dgvShow.Refresh();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (OnSearch != null)
            {
                OnSearch(this, new SearchEventArgs
                {
                    SearchType = cmbSearch.SelectedItem?.ToString(),
                    SearchText = txtSearch.Text.Trim()
                });
            }
        }



        private void btnRefresh_Click(object sender, EventArgs e)
        {
            // 触发当前查询条件的刷新
            if (OnSearch != null && cmbSearch.SelectedItem != null)
            {
                OnSearch(this, new SearchEventArgs
                {
                    SearchType = cmbSearch.SelectedItem.ToString(),
                    SearchText = txtSearch.Text.Trim()
                });
            }
            else
            {
                MessageBox.Show("请选择查询方式并输入查询内容");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // 清空输入框
            txtSearch.Text = string.Empty;
            // 清空数据表格
            dgvShow.DataSource = null;
            dgvShow.Rows.Clear();
            // 重置下拉框选择
            if (cmbSearch.Items.Count > 0)
                cmbSearch.SelectedIndex = 0;
        }
    }
}
