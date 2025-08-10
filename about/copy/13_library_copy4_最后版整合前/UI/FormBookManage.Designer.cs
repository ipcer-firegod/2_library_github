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
            searchControlBook2 = new _13_library.UI.SearchControl();
            SuspendLayout();
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(129, 360);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 30);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "增加图书";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnModify
            // 
            btnModify.Anchor = AnchorStyles.Top;
            btnModify.Location = new Point(350, 360);
            btnModify.Name = "btnModify";
            btnModify.Size = new Size(94, 30);
            btnModify.TabIndex = 6;
            btnModify.Text = "修改图书";
            btnModify.UseVisualStyleBackColor = true;
            btnModify.Click += btnModify_Click;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDelete.Location = new Point(566, 360);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 30);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "删除图书";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // searchControlBook2
            // 
            searchControlBook2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            searchControlBook2.Location = new Point(93, 3);
            searchControlBook2.Name = "searchControlBook2";
            searchControlBook2.Size = new Size(606, 351);
            searchControlBook2.TabIndex = 8;
            // 
            // FormBookManage
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDelete);
            Controls.Add(btnModify);
            Controls.Add(btnAdd);
            Controls.Add(searchControlBook2);
            Name = "FormBookManage";
            Text = "FormBookManage";
            ResumeLayout(false);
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
        private Button button5;
        private UI.SearchControl searchControlBook2;
    }
}