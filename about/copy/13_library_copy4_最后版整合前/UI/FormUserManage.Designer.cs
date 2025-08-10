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
            btnChangeRole = new Button();
            btnDeleteAccount = new Button();
            searchControlUser = new _13_library.UI.SearchControl();
            SuspendLayout();
            // 
            // btnAddAccount
            // 
            btnAddAccount.Location = new Point(130, 360);
            btnAddAccount.Name = "btnAddAccount";
            btnAddAccount.Size = new Size(94, 29);
            btnAddAccount.TabIndex = 1;
            btnAddAccount.Text = "添加账户";
            btnAddAccount.UseVisualStyleBackColor = true;
            btnAddAccount.Click += btnAddAccount_Click;
            // 
            // btnChangeRole
            // 
            btnChangeRole.Anchor = AnchorStyles.Top;
            btnChangeRole.Location = new Point(349, 360);
            btnChangeRole.Name = "btnChangeRole";
            btnChangeRole.Size = new Size(94, 29);
            btnChangeRole.TabIndex = 2;
            btnChangeRole.Text = "修改权限";
            btnChangeRole.UseVisualStyleBackColor = true;
            btnChangeRole.Click += btnChangeRole_Click;
            // 
            // btnDeleteAccount
            // 
            btnDeleteAccount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDeleteAccount.Location = new Point(565, 360);
            btnDeleteAccount.Name = "btnDeleteAccount";
            btnDeleteAccount.Size = new Size(94, 29);
            btnDeleteAccount.TabIndex = 27;
            btnDeleteAccount.Text = "删除账户";
            btnDeleteAccount.UseVisualStyleBackColor = true;
            btnDeleteAccount.Click += btnDeleteAccount_Click;
            // 
            // searchControlUser
            // 
            searchControlUser.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            searchControlUser.Location = new Point(93, 3);
            searchControlUser.Name = "searchControlUser";
            searchControlUser.Size = new Size(606, 351);
            searchControlUser.TabIndex = 28;
            // 
            // FormUserManage
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(searchControlUser);
            Controls.Add(btnDeleteAccount);
            Controls.Add(btnChangeRole);
            Controls.Add(btnAddAccount);
            Name = "FormUserManage";
            Text = "FormUserManage";
            ResumeLayout(false);
        }

        #endregion

        private Button btnAddAccount;
        private Button btnChangeRole;
        private Button btnDeleteAccount;
        private UI.SearchControl searchControlUser;
    }
}