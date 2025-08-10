using _13_library.Core.Common;
using _13_library.Core.DTOs;
using _13_library.Core.Enums;
using _13_library.Service.Interfaces;
using _13_library.Service.Validation;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _13_library.UI
{
    public partial class FormSign : Form
    {
        private readonly IUserService _userService;
        private readonly UserValidator _userValidator;

        public FormSign(IUserService userService, UserValidator userValidator)
        {
            _userService = userService;
            _userValidator = userValidator;
            InitializeComponent();
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            string userId = txtId.Text.Trim();
            string fullName = txtFullNameInSign.Text.Trim();
            string username = txtUserNameInSign.Text.Trim();
            string email = txtEmaiInSign.Text.Trim();
            string password = txtUserPwdInSign.Text.Trim();
            string confirmPassword = txtUserPwdEnsuerInSign.Text.Trim();

            // 基本验证
            if (string.IsNullOrEmpty(userId) ||
                string.IsNullOrEmpty(fullName) ||
                string.IsNullOrEmpty(username) ||
                string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show("所有字段不能为空");
                return;
            }
            // 验证密码是否一致
            if (password != confirmPassword)
            {
                MessageBox.Show("两次输入的密码不一致");
                txtUserPwdEnsure.Focus();
                return;
            }

            // 创建用户DTO
            var userDto = new UserDto
            {
                FullName = fullName,
                Username = username,
                Email = email,
                Role = UserRole.Member,
                IsActive = false,
                RegistrationDate = DateTime.Now
            };

            // 使用验证器验证DTO
            ValidationResult result = _userValidator.Validate(userDto);
            if (!result.IsValid)
            {
                string errorMessage = string.Join(Environment.NewLine, result.Errors);
                MessageBox.Show(errorMessage);
                return;
            }

            // 调用服务添加用户
            OperationResult operationResult = _userService.AddUser(userDto, password);

            if (operationResult.Success)
            {
                MessageBox.Show("注册成功！");
                this.Close();
            }
            else
            {
                MessageBox.Show($"注册失败：{operationResult.Message}");
            }
        }

        private void btnCancelSign_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}
