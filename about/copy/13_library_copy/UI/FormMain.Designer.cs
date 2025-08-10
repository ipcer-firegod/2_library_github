namespace _13_library
{
    partial class FormMain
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
            munMainMenu = new MenuStrip();
            mnuitmBorrow = new ToolStripMenuItem();
            pnlShow = new Panel();
            ssInfo = new StatusStrip();
            mnuitmUserProfile = new ToolStripMenuItem();
            mnuitmBookManage = new ToolStripMenuItem();
            mnuitmBorrowManage = new ToolStripMenuItem();
            mnuitmUserManage = new ToolStripMenuItem();
            lblWelcome = new Label();
            munMainMenu.SuspendLayout();
            pnlShow.SuspendLayout();
            SuspendLayout();
            // 
            // munMainMenu
            // 
            munMainMenu.ImageScalingSize = new Size(20, 20);
            munMainMenu.Items.AddRange(new ToolStripItem[] { mnuitmBorrow, mnuitmBookManage, mnuitmBorrowManage, mnuitmUserManage, mnuitmUserProfile });
            munMainMenu.Location = new Point(0, 0);
            munMainMenu.Name = "munMainMenu";
            munMainMenu.Size = new Size(800, 28);
            munMainMenu.TabIndex = 0;
            munMainMenu.Text = "menuStrip1";
            // 
            // mnuitmBorrow
            // 
            mnuitmBorrow.Name = "mnuitmBorrow";
            mnuitmBorrow.Size = new Size(83, 24);
            mnuitmBorrow.Text = "图书借阅";
            // 
            // pnlShow
            // 
            pnlShow.Controls.Add(lblWelcome);
            pnlShow.Dock = DockStyle.Fill;
            pnlShow.Location = new Point(0, 28);
            pnlShow.Name = "pnlShow";
            pnlShow.Size = new Size(800, 422);
            pnlShow.TabIndex = 1;
            // 
            // ssInfo
            // 
            ssInfo.ImageScalingSize = new Size(20, 20);
            ssInfo.Location = new Point(0, 428);
            ssInfo.Name = "ssInfo";
            ssInfo.Size = new Size(800, 22);
            ssInfo.TabIndex = 2;
            ssInfo.Text = "statusStrip1";
            // 
            // mnuitmUserProfile
            // 
            mnuitmUserProfile.Name = "mnuitmUserProfile";
            mnuitmUserProfile.Size = new Size(83, 24);
            mnuitmUserProfile.Text = "个人信息";
            // 
            // mnuitmBookManage
            // 
            mnuitmBookManage.Name = "mnuitmBookManage";
            mnuitmBookManage.Size = new Size(83, 24);
            mnuitmBookManage.Text = "图书管理";
            // 
            // mnuitmBorrowManage
            // 
            mnuitmBorrowManage.Name = "mnuitmBorrowManage";
            mnuitmBorrowManage.Size = new Size(83, 24);
            mnuitmBorrowManage.Text = "借阅管理";
            // 
            // mnuitmUserManage
            // 
            mnuitmUserManage.Name = "mnuitmUserManage";
            mnuitmUserManage.Size = new Size(83, 24);
            mnuitmUserManage.Text = "用户管理";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lblWelcome.Location = new Point(227, 79);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(347, 39);
            lblWelcome.TabIndex = 3;
            lblWelcome.Text = "欢迎登录图书管理系统！";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(ssInfo);
            Controls.Add(pnlShow);
            Controls.Add(munMainMenu);
            MainMenuStrip = munMainMenu;
            Name = "FormMain";
            Text = "FormMain";
            munMainMenu.ResumeLayout(false);
            munMainMenu.PerformLayout();
            pnlShow.ResumeLayout(false);
            pnlShow.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip munMainMenu;
        private Panel pnlShow;
        private StatusStrip ssInfo;
        private ToolStripMenuItem mnuitmBorrow;
        private ToolStripMenuItem mnuitmUserProfile;
        private ToolStripMenuItem mnuitmBookManage;
        private ToolStripMenuItem mnuitmBorrowManage;
        private ToolStripMenuItem mnuitmUserManage;
        private Label lblWelcome;
    }
}