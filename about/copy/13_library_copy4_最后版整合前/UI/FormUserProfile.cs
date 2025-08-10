using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using _13_library.Core.DTOs;
using _13_library.Service.Interfaces;

namespace _13_library
{
    public partial class FormUserProfile : Form
    {
        private readonly UserDto _currentUser;
        private readonly IUserService _userService;
        public FormUserProfile(UserDto user, IUserService userService)
        {
            _currentUser = user;
            _userService = userService;
            InitializeComponent();

            textBox1.Text = _currentUser.UserId;
            textBox2.Text = _currentUser.FullName;
            textBox3.Text = _currentUser.Username;
            textBox4.Text = _currentUser.Email;

        }

        private void btnModify_Click(object sender, EventArgs e)
        {
            try
            {
                var dto = new UserUpdateProfileDto
                {
                    oldUserId = textBox1.Text,
                    UserId = textBox5.Text,  // 保持字符串类型，避免类型转换错误
                    FullName = textBox6.Text,
                    Username = textBox7.Text,
                    Email = textBox8.Text
                };

                var result = _userService.UpdateUserProfile(dto);
                if (result.Success)
                {
                    MessageBox.Show("个人信息修改成功");
                    // // 更新当前用户信息
                    _currentUser.UserId = dto.UserId;
                    _currentUser.FullName = dto.FullName;
                    _currentUser.Username = dto.Username;
                    _currentUser.Email = dto.Email;
                    // 同步更新界面显示
                    textBox1.Text = _currentUser.UserId;
                    textBox2.Text = _currentUser.FullName;
                    textBox3.Text = _currentUser.Username;
                    textBox4.Text = _currentUser.Email;
                }
                else
                {
                    MessageBox.Show("修改失败: " + result.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("操作失败: " + ex.Message);
            }

        }
        private void btnUpdatePwd_Click(object sender, EventArgs e)
        {
            if (textBox9.Text == "" || textBox10.Text == "" || textBox11.Text == "")
            {
                MessageBox.Show("请输入值");
                return;
            }
            if (textBox10.Text != textBox11.Text)
            {
                MessageBox.Show("两次输入密码不一致");
                return;
            }

            var dto = new UserUpdatePwdDto
            {
                Username = textBox3.Text,
                OldPassword = textBox9.Text,
                NewPassword = textBox10.Text,
            };
            var result = _userService.UpdatePassword(dto);
            if (result.Success)
            {
                MessageBox.Show("密码修改成功");
            }
            else
            {
                MessageBox.Show("修改失败: " + result.Message);
            }

        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定要退出登录吗?", "确认", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                // 关闭整个应用程序而非仅当前窗口
                Application.Exit();
            }
        }


    }
}
