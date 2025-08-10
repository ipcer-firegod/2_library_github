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
            btnUpdatePwd = new Button();
            tabControl1 = new TabControl();
            tpgUpdateProfile = new TabPage();
            splitContainer1 = new SplitContainer();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label4 = new Label();
            label9 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            textBox5 = new TextBox();
            label10 = new Label();
            textBox6 = new TextBox();
            textBox7 = new TextBox();
            textBox8 = new TextBox();
            tpgUpdatePwd = new TabPage();
            textBox11 = new TextBox();
            textBox10 = new TextBox();
            textBox9 = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            tabControl1.SuspendLayout();
            tpgUpdateProfile.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            tpgUpdatePwd.SuspendLayout();
            SuspendLayout();
            // 
            // btnModify
            // 
            btnModify.Location = new Point(110, 244);
            btnModify.Name = "btnModify";
            btnModify.Size = new Size(111, 29);
            btnModify.TabIndex = 0;
            btnModify.Text = "修改个人信息";
            btnModify.UseVisualStyleBackColor = true;
            btnModify.Click += btnModify_Click;
            // 
            // btnSignOut
            // 
            btnSignOut.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSignOut.Location = new Point(677, 400);
            btnSignOut.Name = "btnSignOut";
            btnSignOut.Size = new Size(111, 29);
            btnSignOut.TabIndex = 1;
            btnSignOut.Text = "退出登录";
            btnSignOut.UseVisualStyleBackColor = true;
            btnSignOut.Click += btnSignOut_Click;
            // 
            // btnUpdatePwd
            // 
            btnUpdatePwd.Location = new Point(365, 239);
            btnUpdatePwd.Name = "btnUpdatePwd";
            btnUpdatePwd.Size = new Size(111, 29);
            btnUpdatePwd.TabIndex = 2;
            btnUpdatePwd.Text = "更新密码";
            btnUpdatePwd.UseVisualStyleBackColor = true;
            btnUpdatePwd.Click += btnUpdatePwd_Click;
            // 
            // tabControl1
            // 
            tabControl1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tabControl1.Controls.Add(tpgUpdateProfile);
            tabControl1.Controls.Add(tpgUpdatePwd);
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(800, 383);
            tabControl1.TabIndex = 3;
            // 
            // tpgUpdateProfile
            // 
            tpgUpdateProfile.Controls.Add(splitContainer1);
            tpgUpdateProfile.Location = new Point(4, 29);
            tpgUpdateProfile.Name = "tpgUpdateProfile";
            tpgUpdateProfile.Padding = new Padding(3);
            tpgUpdateProfile.Size = new Size(792, 350);
            tpgUpdateProfile.TabIndex = 0;
            tpgUpdateProfile.Text = "修改个人信息";
            tpgUpdateProfile.UseVisualStyleBackColor = true;
            // 
            // splitContainer1
            // 
            splitContainer1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            splitContainer1.Location = new Point(3, 3);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(textBox4);
            splitContainer1.Panel1.Controls.Add(textBox3);
            splitContainer1.Panel1.Controls.Add(textBox2);
            splitContainer1.Panel1.Controls.Add(textBox1);
            splitContainer1.Panel1.Controls.Add(label4);
            splitContainer1.Panel1.Controls.Add(label9);
            splitContainer1.Panel1.Controls.Add(label3);
            splitContainer1.Panel1.Controls.Add(label2);
            splitContainer1.Panel1.Controls.Add(label1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(textBox5);
            splitContainer1.Panel2.Controls.Add(label10);
            splitContainer1.Panel2.Controls.Add(textBox6);
            splitContainer1.Panel2.Controls.Add(btnModify);
            splitContainer1.Panel2.Controls.Add(textBox7);
            splitContainer1.Panel2.Controls.Add(textBox8);
            splitContainer1.Size = new Size(786, 344);
            splitContainer1.SplitterDistance = 390;
            splitContainer1.TabIndex = 1;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(157, 193);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(125, 27);
            textBox4.TabIndex = 12;
            // 
            // textBox3
            // 
            textBox3.Enabled = false;
            textBox3.Location = new Point(157, 150);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(125, 27);
            textBox3.TabIndex = 11;
            // 
            // textBox2
            // 
            textBox2.Enabled = false;
            textBox2.Location = new Point(157, 109);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 10;
            // 
            // textBox1
            // 
            textBox1.Enabled = false;
            textBox1.Location = new Point(157, 67);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(52, 193);
            label4.Name = "label4";
            label4.Size = new Size(39, 20);
            label4.TabIndex = 3;
            label4.Text = "邮箱";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(131, 22);
            label9.Name = "label9";
            label9.Size = new Size(69, 20);
            label9.TabIndex = 8;
            label9.Text = "个人信息";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(52, 150);
            label3.Name = "label3";
            label3.Size = new Size(54, 20);
            label3.TabIndex = 2;
            label3.Text = "用户名";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(52, 109);
            label2.Name = "label2";
            label2.Size = new Size(39, 20);
            label2.TabIndex = 1;
            label2.Text = "姓名";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(52, 67);
            label1.Name = "label1";
            label1.Size = new Size(90, 20);
            label1.TabIndex = 0;
            label1.Text = "学号/职工号";
            // 
            // textBox5
            // 
            textBox5.Location = new Point(103, 67);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(125, 27);
            textBox5.TabIndex = 16;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(116, 22);
            label10.Name = "label10";
            label10.Size = new Size(99, 20);
            label10.TabIndex = 9;
            label10.Text = "修改个人信息";
            // 
            // textBox6
            // 
            textBox6.Location = new Point(103, 109);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(125, 27);
            textBox6.TabIndex = 15;
            // 
            // textBox7
            // 
            textBox7.Location = new Point(103, 150);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(125, 27);
            textBox7.TabIndex = 14;
            // 
            // textBox8
            // 
            textBox8.Location = new Point(103, 193);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(125, 27);
            textBox8.TabIndex = 13;
            // 
            // tpgUpdatePwd
            // 
            tpgUpdatePwd.Controls.Add(textBox11);
            tpgUpdatePwd.Controls.Add(textBox10);
            tpgUpdatePwd.Controls.Add(textBox9);
            tpgUpdatePwd.Controls.Add(label7);
            tpgUpdatePwd.Controls.Add(label6);
            tpgUpdatePwd.Controls.Add(label5);
            tpgUpdatePwd.Controls.Add(btnUpdatePwd);
            tpgUpdatePwd.Location = new Point(4, 29);
            tpgUpdatePwd.Name = "tpgUpdatePwd";
            tpgUpdatePwd.Padding = new Padding(3);
            tpgUpdatePwd.Size = new Size(792, 350);
            tpgUpdatePwd.TabIndex = 1;
            tpgUpdatePwd.Text = "更新密码";
            tpgUpdatePwd.UseVisualStyleBackColor = true;
            // 
            // textBox11
            // 
            textBox11.Location = new Point(365, 175);
            textBox11.Name = "textBox11";
            textBox11.Size = new Size(125, 27);
            textBox11.TabIndex = 8;
            // 
            // textBox10
            // 
            textBox10.Location = new Point(365, 114);
            textBox10.Name = "textBox10";
            textBox10.Size = new Size(125, 27);
            textBox10.TabIndex = 7;
            // 
            // textBox9
            // 
            textBox9.Location = new Point(365, 53);
            textBox9.Name = "textBox9";
            textBox9.Size = new Size(125, 27);
            textBox9.TabIndex = 6;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(216, 175);
            label7.Name = "label7";
            label7.Size = new Size(84, 20);
            label7.TabIndex = 5;
            label7.Text = "确认新密码";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(216, 114);
            label6.Name = "label6";
            label6.Size = new Size(54, 20);
            label6.TabIndex = 4;
            label6.Text = "新密码";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(216, 53);
            label5.Name = "label5";
            label5.Size = new Size(54, 20);
            label5.TabIndex = 3;
            label5.Text = "旧密码";
            // 
            // FormUserProfile
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSignOut);
            Controls.Add(tabControl1);
            Name = "FormUserProfile";
            Text = "FormUserProfile";
            tabControl1.ResumeLayout(false);
            tpgUpdateProfile.ResumeLayout(false);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            tpgUpdatePwd.ResumeLayout(false);
            tpgUpdatePwd.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnModify;
        private Button btnSignOut;
        private Button btnUpdatePwd;
        private TabControl tabControl1;
        private TabPage tpgUpdateProfile;
        private TabPage tpgUpdatePwd;
        private SplitContainer splitContainer1;
        private Label label4;
        private Label label9;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label label10;
        private TextBox textBox4;
        private TextBox textBox3;
        private TextBox textBox2;
        private TextBox textBox1;
        private TextBox textBox5;
        private TextBox textBox6;
        private TextBox textBox7;
        private TextBox textBox8;
        private TextBox textBox10;
        private TextBox textBox9;
        private Label label7;
        private Label label6;
        private Label label5;
        private TextBox textBox11;
    }
}