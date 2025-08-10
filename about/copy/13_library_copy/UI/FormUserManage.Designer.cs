namespace _13_library
{
    partial class FormUserManage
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
            btnAddAccount = new Button();
            button2 = new Button();
            btnSearch = new Button();
            txtSearch = new TextBox();
            dgvUsers = new DataGridView();
            cmbSearch = new ComboBox();
            btnDeleteAccount = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();
            // 
            // btnAddAccount
            // 
            btnAddAccount.Location = new Point(137, 392);
            btnAddAccount.Name = "btnAddAccount";
            btnAddAccount.Size = new Size(94, 29);
            btnAddAccount.TabIndex = 1;
            btnAddAccount.Text = "添加账户";
            btnAddAccount.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(557, 392);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 2;
            button2.Text = "修改权限";
            button2.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(557, 87);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 29);
            btnSearch.TabIndex = 26;
            btnSearch.Text = "查询";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(350, 86);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(159, 27);
            txtSearch.TabIndex = 25;
            // 
            // dgvUsers
            // 
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Location = new Point(137, 134);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.RowHeadersWidth = 51;
            dgvUsers.Size = new Size(514, 231);
            dgvUsers.TabIndex = 24;
            // 
            // cmbSearch
            // 
            cmbSearch.FormattingEnabled = true;
            cmbSearch.Location = new Point(137, 85);
            cmbSearch.Name = "cmbSearch";
            cmbSearch.Size = new Size(159, 28);
            cmbSearch.TabIndex = 23;
            cmbSearch.Text = "请选择查询方式";
            // 
            // btnDeleteAccount
            // 
            btnDeleteAccount.Location = new Point(350, 392);
            btnDeleteAccount.Name = "btnDeleteAccount";
            btnDeleteAccount.Size = new Size(94, 29);
            btnDeleteAccount.TabIndex = 27;
            btnDeleteAccount.Text = "删除账户";
            btnDeleteAccount.UseVisualStyleBackColor = true;
            // 
            // FormUserManage
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDeleteAccount);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(dgvUsers);
            Controls.Add(cmbSearch);
            Controls.Add(button2);
            Controls.Add(btnAddAccount);
            Name = "FormUserManage";
            Text = "FormUserManage";
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnAddAccount;
        private Button button2;
        private Button btnSearch;
        private TextBox txtSearch;
        private DataGridView dgvUsers;
        private ComboBox cmbSearch;
        private Button btnDeleteAccount;
    }
}