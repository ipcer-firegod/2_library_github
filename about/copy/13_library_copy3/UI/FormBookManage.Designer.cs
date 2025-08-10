namespace _13_library
{
    partial class FormBookManage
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
            btnAdd = new Button();
            btnModify = new Button();
            btnDelete = new Button();
            dgvBorrow = new DataGridView();
            cmbSearch = new ComboBox();
            btnSearch = new Button();
            txtSearch = new TextBox();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvBorrow).BeginInit();
            SuspendLayout();
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new Point(133, 385);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new Size(94, 29);
            this.btnAdd.TabIndex = 5;
            this.btnAdd.Text = "增加图书";
            this.btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnModify
            // 
            btnModify.Location = new Point(278, 385);
            btnModify.Name = "btnModify";
            btnModify.Size = new Size(94, 29);
            btnModify.TabIndex = 6;
            btnModify.Text = "修改图书";
            btnModify.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(426, 385);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "删除图书";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // dgvBorrow
            // 
            dgvBorrow.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBorrow.Location = new Point(133, 103);
            dgvBorrow.Name = "dgvBorrow";
            dgvBorrow.RowHeadersWidth = 51;
            dgvBorrow.Size = new Size(535, 248);
            dgvBorrow.TabIndex = 14;
            // 
            // cmbSearch
            // 
            cmbSearch.FormattingEnabled = true;
            cmbSearch.Location = new Point(133, 48);
            cmbSearch.Name = "cmbSearch";
            cmbSearch.Size = new Size(159, 28);
            cmbSearch.TabIndex = 15;
            cmbSearch.Text = "请选择查询方式";
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(574, 48);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 29);
            btnSearch.TabIndex = 13;
            btnSearch.Text = "查询";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(349, 49);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(159, 27);
            txtSearch.TabIndex = 16;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(574, 385);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(94, 29);
            btnRefresh.TabIndex = 17;
            btnRefresh.Text = "刷新";
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // FormBookManage
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnRefresh);
            Controls.Add(dgvBorrow);
            Controls.Add(cmbSearch);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(this.btnAdd);
            Controls.Add(btnDelete);
            Controls.Add(btnModify);
            Name = "FormBookManage";
            Text = "FormBookManage";
            ((System.ComponentModel.ISupportInitialize)dgvBorrow).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button button1;
        private Button btnAdd;
        private Button btnModify;
        private Button btnDelete;
        private DataGridView dgvBorrow;
        private ComboBox cmbSearch;
        private Button btnSearch;
        private TextBox txtSearch;
        private Button btnRefresh;
        private Button button5;
    }
}