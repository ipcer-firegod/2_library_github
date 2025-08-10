namespace _13_library
{
    partial class FormLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblUserName = new Label();
            lblUserPwd = new Label();
            btnLogin = new Button();
            btnSign = new Button();
            txtUserName = new TextBox();
            txtUserPwd = new TextBox();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft YaHei UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lblTitle.Location = new Point(125, 81);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(164, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "图书管理系统";
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Location = new Point(98, 173);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(54, 20);
            lblUserName.TabIndex = 1;
            lblUserName.Text = "用户名";
            // 
            // lblUserPwd
            // 
            lblUserPwd.AutoSize = true;
            lblUserPwd.Location = new Point(98, 232);
            lblUserPwd.Name = "lblUserPwd";
            lblUserPwd.Size = new Size(39, 20);
            lblUserPwd.TabIndex = 2;
            lblUserPwd.Text = "密码";
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(98, 303);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(94, 29);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "登录";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnSign
            // 
            btnSign.Location = new Point(222, 303);
            btnSign.Name = "btnSign";
            btnSign.Size = new Size(94, 29);
            btnSign.TabIndex = 4;
            btnSign.Text = "注册";
            btnSign.UseVisualStyleBackColor = true;
            btnSign.Click += btnSign_Click;
            // 
            // txtUserName
            // 
            txtUserName.Location = new Point(191, 170);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(125, 27);
            txtUserName.TabIndex = 5;
            // 
            // txtUserPwd
            // 
            txtUserPwd.Location = new Point(191, 229);
            txtUserPwd.Name = "txtUserPwd";
            txtUserPwd.Size = new Size(125, 27);
            txtUserPwd.TabIndex = 6;
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(414, 412);
            Controls.Add(txtUserPwd);
            Controls.Add(txtUserName);
            Controls.Add(btnSign);
            Controls.Add(btnLogin);
            Controls.Add(lblUserPwd);
            Controls.Add(lblUserName);
            Controls.Add(lblTitle);
            Name = "FormLogin";
            Text = "FormLogin";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblUserName;
        private Label lblUserPwd;
        private Button btnLogin;
        private Button btnSign;
        private TextBox txtUserName;
        private TextBox txtUserPwd;
    }
}
