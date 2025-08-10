namespace _13_library.UI
{
    partial class SearchControl
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent() //private
        {
            cmbSearch = new ComboBox();
            btnSearch = new Button();
            txtSearch = new TextBox();
            mySqlCommand1 = new MySql.Data.MySqlClient.MySqlCommand();
            btnRefresh = new Button();
            btnClear = new Button();
            dgvShow = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvShow).BeginInit();
            SuspendLayout();
            // 
            // cmbSearch
            // 
            cmbSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbSearch.FormattingEnabled = true;
            cmbSearch.Location = new Point(35, 274);
            cmbSearch.Name = "cmbSearch";
            cmbSearch.Size = new Size(175, 28);
            cmbSearch.TabIndex = 19;
            cmbSearch.Text = "请选择查询方式";
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(35, 317);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 29);
            btnSearch.TabIndex = 16;
            btnSearch.Text = "查询";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.Location = new Point(257, 274);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(313, 27);
            txtSearch.TabIndex = 18;
            // 
            // mySqlCommand1
            // 
            mySqlCommand1.CacheAge = 0;
            mySqlCommand1.Connection = null;
            mySqlCommand1.EnableCaching = false;
            mySqlCommand1.Transaction = null;
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Top;
            btnRefresh.Location = new Point(257, 317);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(94, 29);
            btnRefresh.TabIndex = 20;
            btnRefresh.Text = "刷新";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnClear
            // 
            btnClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClear.Location = new Point(476, 317);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 21;
            btnClear.Text = "清空";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // dgvShow
            // 
            dgvShow.BackgroundColor = SystemColors.Control;
            dgvShow.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvShow.Dock = DockStyle.Top;
            dgvShow.Location = new Point(0, 0);
            dgvShow.Name = "dgvShow";
            dgvShow.RowHeadersWidth = 51;
            dgvShow.Size = new Size(610, 256);
            dgvShow.TabIndex = 17;
            // 
            // SearchControl
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvShow);
            Controls.Add(btnClear);
            Controls.Add(btnRefresh);
            Controls.Add(cmbSearch);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Name = "SearchControl";
            Size = new Size(610, 348);
            ((System.ComponentModel.ISupportInitialize)dgvShow).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbSearch;
        private Button btnSearch;
        private TextBox txtSearch;
        private MySql.Data.MySqlClient.MySqlCommand mySqlCommand1;
        private Button btnRefresh;
        private Button btnClear;
        private DataGridView dgvShow;
    }
}
