namespace _13_library
{
    partial class FormBorrowManage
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
            cmbSearch = new ComboBox();
            btnAgree = new Button();
            btnDisagree = new Button();
            dgvBorrowLog = new DataGridView();
            txtSearch = new TextBox();
            btnSearch = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvBorrowLog).BeginInit();
            SuspendLayout();
            // 
            // cmbSearch
            // 
            cmbSearch.FormattingEnabled = true;
            cmbSearch.Location = new Point(143, 85);
            cmbSearch.Name = "cmbSearch";
            cmbSearch.Size = new Size(159, 28);
            cmbSearch.TabIndex = 15;
            cmbSearch.Text = "请选择查询方式";
            // 
            // btnAgree
            // 
            btnAgree.Location = new Point(255, 396);
            btnAgree.Name = "btnAgree";
            btnAgree.Size = new Size(94, 29);
            btnAgree.TabIndex = 16;
            btnAgree.Text = "同意借阅";
            btnAgree.UseVisualStyleBackColor = true;
            // 
            // btnDisagree
            // 
            btnDisagree.Location = new Point(421, 396);
            btnDisagree.Name = "btnDisagree";
            btnDisagree.Size = new Size(94, 29);
            btnDisagree.TabIndex = 17;
            btnDisagree.Text = "拒绝借阅";
            btnDisagree.UseVisualStyleBackColor = true;
            // 
            // dgvBorrowLog
            // 
            dgvBorrowLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBorrowLog.Location = new Point(143, 134);
            dgvBorrowLog.Name = "dgvBorrowLog";
            dgvBorrowLog.RowHeadersWidth = 51;
            dgvBorrowLog.Size = new Size(514, 231);
            dgvBorrowLog.TabIndex = 18;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(356, 86);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(159, 27);
            txtSearch.TabIndex = 21;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(563, 87);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 29);
            btnSearch.TabIndex = 22;
            btnSearch.Text = "查询";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // FormBorrowManage
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(dgvBorrowLog);
            Controls.Add(btnDisagree);
            Controls.Add(btnAgree);
            Controls.Add(cmbSearch);
            Name = "FormBorrowManage";
            Text = "FormBorrowManage";
            ((System.ComponentModel.ISupportInitialize)dgvBorrowLog).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ComboBox cmbSearch;
        private Button btnAgree;
        private Button btnDisagree;
        private DataGridView dgvBorrowLog;
        private TextBox txtSearch;
        private Button btnSearch;
    }
}