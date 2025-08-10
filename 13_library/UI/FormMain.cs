using _13_library.Core.DTOs;
using _13_library.Service.Interfaces;
using FluentValidation;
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
        public MenuStrip MunMainMenu { get { return munMainMenu; } }

        private readonly UserDto _currentUser;
        private readonly IBookService _bookService;
        private readonly IBorrowService _borrowService;
        private readonly IUserService _userService;
        private readonly IValidator<UserRegisterDto> _userRegisterValidator;
        public FormMain(UserDto user, IBookService bookService, IBorrowService borrowService, IUserService userService, IValidator<UserRegisterDto> userRegisterValidator)
        {
            _currentUser = user;
            _bookService = bookService;
            _borrowService = borrowService;
            _userRegisterValidator = userRegisterValidator;
            _userService = userService;
            InitializeComponent();
            lblWelcome.Text = $"欢迎，{_currentUser.FullName}";
            // 可根据角色显示不同菜单
            // 需要时传递给子窗体
        }

        private void mnuitmBorrow_Click(object sender, EventArgs e)
        {
            FormUserBorrow borrowForm = new FormUserBorrow(_currentUser, _bookService, _borrowService);
            borrowForm.MdiParent = this; // 设置为主窗口的子窗口
            borrowForm.Show(); // 显示借阅窗口
        }


        private void mnuitmBookManage_Click(object sender, EventArgs e)
        {
            FormBookManage bookManageForm = new FormBookManage(_bookService);
            bookManageForm.MdiParent = this; // 设置为主窗口的子窗口
            bookManageForm.Show(); // 显示图书管理窗口
        }

        private void mnuitmBorrowManage_Click(object sender, EventArgs e)
        {
            FormBorrowManage borrowManageForm = new FormBorrowManage(_borrowService);
            borrowManageForm.MdiParent = this; // 设置为主窗口的子窗口
            borrowManageForm.Show(); // 显示借阅管理窗口
        }

        private void mnuitmUserManage_Click(object sender, EventArgs e)
        {
            FormUserManage userManageForm = new FormUserManage(_userService, _userRegisterValidator);

            userManageForm.MdiParent = this; // 设置为主窗口的子窗口
            userManageForm.Show(); // 显示用户管理窗口
        }

        private void mnuitmUserProfile_Click(object sender, EventArgs e)
        {
            FormUserProfile formUserProfile = new FormUserProfile(_currentUser,_userService);
            formUserProfile.MdiParent = this;
            formUserProfile.Show(); // 显示用户个人信息窗口
        }
    }
}
