using _13_library.Core.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _13_library
{
    public partial class FormMain : Form
    {
        private readonly UserDto _currentUser;
        public FormMain(UserDto user)
        {
            _currentUser = user;
            InitializeComponent();
            // 需要时传递给子窗体
        }

        private void mnuitmBorrow_Click(object sender, EventArgs e)
        {
            FormUserBorrow borrowForm = new FormUserBorrow(_currentUser);
            borrowForm.MdiParent = this; // 设置为主窗口的子窗口
            borrowForm.Show(); // 显示借阅窗口
        }


        private void mnuitmBookManage_Click(object sender, EventArgs e)
        {
            FormBookManage bookManageForm = new FormBookManage();
            bookManageForm.MdiParent = this; // 设置为主窗口的子窗口
            bookManageForm.Show(); // 显示图书管理窗口
        }

        private void mnuitmBorrowManage_Click(object sender, EventArgs e)
        {
            FormBorrowManage borrowManageForm = new FormBorrowManage();
            borrowManageForm.MdiParent = this; // 设置为主窗口的子窗口
            borrowManageForm.Show(); // 显示借阅管理窗口
        }

        private void mnuitmUserManage_Click(object sender, EventArgs e)
        {
            FormUserManage userManageForm = new FormUserManage();
            userManageForm.MdiParent = this; // 设置为主窗口的子窗口
            userManageForm.Show(); // 显示用户管理窗口
        }

        private void mnuitmUserProfile_Click(object sender, EventArgs e)
        {
            FormUserProfile formUserProfile = new FormUserProfile();
            formUserProfile.MdiParent = this;
            formUserProfile.Show(); // 显示用户个人信息窗口
        }
    }
}
