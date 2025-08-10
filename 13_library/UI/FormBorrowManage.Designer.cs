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
            btnAgree = new Button();
            btnDisagree = new Button();
            searchControlRecord2 = new _13_library.UI.SearchControl();
            SuspendLayout();
            // 
            // btnAgree
            // 
            btnAgree.Location = new Point(128, 360);
            btnAgree.Name = "btnAgree";
            btnAgree.Size = new Size(94, 29);
            btnAgree.TabIndex = 16;
            btnAgree.Text = "同意借阅";
            btnAgree.UseVisualStyleBackColor = true;
            btnAgree.Visible = false;
            // 
            // btnDisagree
            // 
            btnDisagree.Location = new Point(351, 360);
            btnDisagree.Name = "btnDisagree";
            btnDisagree.Size = new Size(94, 29);
            btnDisagree.TabIndex = 17;
            btnDisagree.Text = "拒绝借阅";
            btnDisagree.UseVisualStyleBackColor = true;
            btnDisagree.Visible = false;
            // 
            // searchControlRecord2
            // 
            searchControlRecord2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            searchControlRecord2.Location = new Point(93, 3);
            searchControlRecord2.Name = "searchControlRecord2";
            searchControlRecord2.Size = new Size(606, 351);
            searchControlRecord2.TabIndex = 18;
            // 
            // FormBorrowManage
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(searchControlRecord2);
            Controls.Add(btnDisagree);
            Controls.Add(btnAgree);
            Name = "FormBorrowManage";
            Text = "FormBorrowManage";
            ResumeLayout(false);
        }

        #endregion
        private Button btnAgree;
        private Button btnDisagree;
        private UI.SearchControl searchControlRecord2;
    }
}