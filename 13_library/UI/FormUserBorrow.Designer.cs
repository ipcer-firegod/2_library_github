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
            tpgReturn = new TabPage();
            searchControlRecord = new _13_library.UI.SearchControl();
            btnRenew = new Button();
            btnReturn = new Button();
            tabBorrow = new TabControl();
            tpgBorrow = new TabPage();
            btnBorrow = new Button();
            searchControlBook = new _13_library.UI.SearchControl();
            tpgReturn.SuspendLayout();
            tabBorrow.SuspendLayout();
            tpgBorrow.SuspendLayout();
            SuspendLayout();
            // 
            // tpgReturn
            // 
            tpgReturn.Controls.Add(searchControlRecord);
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
            // searchControlRecord
            // 
            searchControlRecord.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            searchControlRecord.Location = new Point(93, 3);
            searchControlRecord.Name = "searchControlRecord";
            searchControlRecord.Size = new Size(606, 351);
            searchControlRecord.TabIndex = 3;
            // 
            // btnRenew
            // 
            btnRenew.Anchor = AnchorStyles.Top;
            btnRenew.Location = new Point(351, 363);
            btnRenew.Name = "btnRenew";
            btnRenew.Size = new Size(94, 29);
            btnRenew.TabIndex = 2;
            btnRenew.Text = "延长借期";
            btnRenew.UseVisualStyleBackColor = true;
            btnRenew.Click += btnRenew_Click;
            // 
            // btnReturn
            // 
            btnReturn.Location = new Point(130, 363);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(94, 29);
            btnReturn.TabIndex = 1;
            btnReturn.Text = "归还所选";
            btnReturn.UseVisualStyleBackColor = true;
            btnReturn.Click += btnReturn_Click;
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
            tpgBorrow.Controls.Add(btnBorrow);
            tpgBorrow.Controls.Add(searchControlBook);
            tpgBorrow.Location = new Point(4, 29);
            tpgBorrow.Name = "tpgBorrow";
            tpgBorrow.Size = new Size(792, 417);
            tpgBorrow.TabIndex = 2;
            tpgBorrow.Text = "图书借阅";
            tpgBorrow.UseVisualStyleBackColor = true;
            // 
            // btnBorrow
            // 
            btnBorrow.Location = new Point(127, 360);
            btnBorrow.Name = "btnBorrow";
            btnBorrow.Size = new Size(94, 29);
            btnBorrow.TabIndex = 1;
            btnBorrow.Text = "借阅";
            btnBorrow.UseVisualStyleBackColor = true;
            btnBorrow.Click += btnBorrow_Click;
            // 
            // searchControlBook
            // 
            searchControlBook.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            searchControlBook.Location = new Point(93, 3);
            searchControlBook.Name = "searchControlBook";
            searchControlBook.Size = new Size(606, 351);
            searchControlBook.TabIndex = 0;
            // 
            // FormUserBorrow
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabBorrow);
            Name = "FormUserBorrow";
            Text = "FormUserBorrow";
            tpgReturn.ResumeLayout(false);
            tabBorrow.ResumeLayout(false);
            tpgBorrow.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private TabPage tpgReturn;
        private Button btnRenew;
        private Button btnReturn;
        private TabPage tpgBorrow;
        private TabControl tabBorrow;
        private Button btnBorrow;
        private UI.SearchControl searchControlBook;
        private UI.SearchControl searchControlRecord;
    }
}