namespace _13_library
{
    partial class FormUserProfile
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
            btnModify = new Button();
            btnSignOut = new Button();
            SuspendLayout();
            // 
            // btnModify
            // 
            btnModify.Location = new Point(81, 108);
            btnModify.Name = "btnModify";
            btnModify.Size = new Size(134, 29);
            btnModify.TabIndex = 0;
            btnModify.Text = "修改个人信息";
            btnModify.UseVisualStyleBackColor = true;
            // 
            // btnSignOut
            // 
            btnSignOut.Location = new Point(101, 170);
            btnSignOut.Name = "btnSignOut";
            btnSignOut.Size = new Size(94, 29);
            btnSignOut.TabIndex = 1;
            btnSignOut.Text = "退出登录";
            btnSignOut.UseVisualStyleBackColor = true;
            // 
            // FormUserProfile
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(297, 300);
            Controls.Add(btnSignOut);
            Controls.Add(btnModify);
            Name = "FormUserProfile";
            Text = "FormUserProfile";
            ResumeLayout(false);
        }

        #endregion

        private Button btnModify;
        private Button btnSignOut;
    }
}