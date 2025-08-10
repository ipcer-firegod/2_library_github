namespace _13_library
{
    partial class FormUserBorrow
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabBorrow = new TabControl();
            tpgBorrow = new TabPage();
            cmbSearch = new ComboBox();
            dgvBorrow = new DataGridView();
            btnRefresh = new Button();
            btnSearch = new Button();
            txtSearch = new TextBox();
            btnBorrow = new Button();
            tpgReturn = new TabPage();
            lblBorrowHistory = new Label();
            dgvBorrowHistory = new DataGridView();
            btnRefresh2 = new Button();
            btnRenew = new Button();
            btnReturn = new Button();
            tabBorrow.SuspendLayout();
            tpgBorrow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrow).BeginInit();
            tpgReturn.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrowHistory).BeginInit();
            SuspendLayout();
            // 
            // tabBorrow
            // 
            tabBorrow.Controls.Add(tpgBorrow);
            tabBorrow.Controls.Add(tpgReturn);
            tabBorrow.Dock = DockStyle.Fill;
            tabBorrow.Location = new Point(0, 0);
            tabBorrow.Name = "tabBorrow";
            tabBorrow.SelectedIndex = 0;
            tabBorrow.Size = new Size(800, 450);
            tabBorrow.TabIndex = 0;
            // 
            // tpgBorrow
            // 
            tpgBorrow.Controls.Add(cmbSearch);
            tpgBorrow.Controls.Add(dgvBorrow);
            tpgBorrow.Controls.Add(btnRefresh);
            tpgBorrow.Controls.Add(btnSearch);
            tpgBorrow.Controls.Add(txtSearch);
            tpgBorrow.Controls.Add(btnBorrow);
            tpgBorrow.Location = new Point(4, 29);
            tpgBorrow.Name = "tpgBorrow";
            tpgBorrow.Padding = new Padding(3);
            tpgBorrow.Size = new Size(792, 417);
            tpgBorrow.TabIndex = 0;
            tpgBorrow.Text = "图书借阅";
            tpgBorrow.UseVisualStyleBackColor = true;
            // 
            // cmbSearch
            // 
            cmbSearch.FormattingEnabled = true;
            cmbSearch.Items.AddRange(new object[] { "按照书名查询", "按照作者查询", "按照ISBN查询" });
            cmbSearch.Location = new Point(129, 18);
            cmbSearch.Name = "cmbSearch";
            cmbSearch.Size = new Size(151, 28);
            cmbSearch.TabIndex = 15;
            cmbSearch.Text = "请选择查询方式";
            // 
            // dgvBorrow
            // 
            dgvBorrow.BackgroundColor = SystemColors.Control;
            dgvBorrow.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBorrow.Location = new Point(8, 70);
            dgvBorrow.Name = "dgvBorrow";
            dgvBorrow.RowHeadersWidth = 51;
            dgvBorrow.Size = new Size(776, 248);
            dgvBorrow.TabIndex = 10;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(570, 347);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(94, 29);
            btnRefresh.TabIndex = 14;
            btnRefresh.Text = "刷新";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(570, 17);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 29);
            btnSearch.TabIndex = 9;
            btnSearch.Text = "查询";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(345, 17);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(159, 27);
            txtSearch.TabIndex = 12;
            // 
            // btnBorrow
            // 
            btnBorrow.Location = new Point(129, 347);
            btnBorrow.Name = "btnBorrow";
            btnBorrow.Size = new Size(94, 29);
            btnBorrow.TabIndex = 13;
            btnBorrow.Text = "借阅";
            btnBorrow.UseVisualStyleBackColor = true;
            btnBorrow.Click += btnBorrow_Click;
            // 
            // tpgReturn
            // 
            tpgReturn.Controls.Add(lblBorrowHistory);
            tpgReturn.Controls.Add(dgvBorrowHistory);
            tpgReturn.Controls.Add(btnRefresh2);
            tpgReturn.Controls.Add(btnRenew);
            tpgReturn.Controls.Add(btnReturn);
            tpgReturn.Location = new Point(4, 29);
            tpgReturn.Name = "tpgReturn";
            tpgReturn.Padding = new Padding(3);
            tpgReturn.Size = new Size(792, 417);
            tpgReturn.TabIndex = 1;
            tpgReturn.Text = "图书归还";
            tpgReturn.UseVisualStyleBackColor = true;
            // 
            // lblBorrowHistory
            // 
            lblBorrowHistory.AutoSize = true;
            lblBorrowHistory.Font = new Font("Microsoft YaHei UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lblBorrowHistory.Location = new Point(339, 24);
            lblBorrowHistory.Name = "lblBorrowHistory";
            lblBorrowHistory.Size = new Size(114, 32);
            lblBorrowHistory.TabIndex = 4;
            lblBorrowHistory.Text = "借阅历史";
            // 
            // dgvBorrowHistory
            // 
            dgvBorrowHistory.BackgroundColor = SystemColors.Control;
            dgvBorrowHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBorrowHistory.Location = new Point(124, 79);
            dgvBorrowHistory.Name = "dgvBorrowHistory";
            dgvBorrowHistory.RowHeadersWidth = 51;
            dgvBorrowHistory.Size = new Size(535, 248);
            dgvBorrowHistory.TabIndex = 0;
            // 
            // btnRefresh2
            // 
            btnRefresh2.Location = new Point(194, 355);
            btnRefresh2.Name = "btnRefresh2";
            btnRefresh2.Size = new Size(94, 29);
            btnRefresh2.TabIndex = 3;
            btnRefresh2.Text = "刷新";
            btnRefresh2.UseVisualStyleBackColor = true;
            btnRefresh2.Click += btnRefresh2_Click;
            // 
            // btnRenew
            // 
            btnRenew.Location = new Point(504, 355);
            btnRenew.Name = "btnRenew";
            btnRenew.Size = new Size(94, 29);
            btnRenew.TabIndex = 2;
            btnRenew.Text = "延长借期";
            btnRenew.UseVisualStyleBackColor = true;
            btnRenew.Click += btnRenew_Click;
            // 
            // btnReturn
            // 
            btnReturn.Location = new Point(349, 355);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(94, 29);
            btnReturn.TabIndex = 1;
            btnReturn.Text = "归还所选";
            btnReturn.UseVisualStyleBackColor = true;
            btnReturn.Click += btnReturn_Click;
            // 
            // FormUserBorrow
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabBorrow);
            Name = "FormUserBorrow";
            Text = "FormUserBorrow";
            tabBorrow.ResumeLayout(false);
            tpgBorrow.ResumeLayout(false);
            tpgBorrow.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrow).EndInit();
            tpgReturn.ResumeLayout(false);
            tpgReturn.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrowHistory).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabBorrow;
        private TabPage tpgBorrow;
        private TabPage tpgReturn;
        private TextBox txtSearch;
        private DataGridView dgvBorrow;
        private Button btnSearch;
        private Button btnRefresh;
        private Button btnBorrow;
        private Button btnRefresh2;
        private Button btnRenew;
        private Button btnReturn;
        private DataGridView dgvBorrowHistory;
        private Label lblBorrowHistory;
        private ComboBox cmbSearch;
    }
}