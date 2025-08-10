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
using _13_library.UI;
using FluentValidation;

namespace _13_library
{
    public partial class FormUserManage : Form
    {
        // private readonly UserDto _User;
        private readonly IUserService _userService;
        private readonly IValidator<UserRegisterDto> _userRegisterValidator;


        public FormUserManage(IUserService userService, IValidator<UserRegisterDto> userRegisterValidator)
        {
            _userService = userService;
            _userRegisterValidator = userRegisterValidator;

            InitializeComponent();

            searchControlUser.SetSearchOptions(new List<string> { "学号/职工号", "姓名", "用户名", "邮箱", "权限" });


            searchControlUser.OnSearch += SearchControlUser_OnSearch;

            LoadUsers();
        }

        // 查询用户
        private void SearchControlUser_OnSearch(object sender, UI.SearchControl.SearchEventArgs e)
        {
            var field = e.SearchType switch
            {
                "学号/职工号" => "UserId",
                "姓名" => "FullName",
                "用户名" => "Username",
                "邮箱" => "Email",
                "权限" => "Role",
                _ => null
            };
            var result = _userService.Search(e.SearchText, field);
            if (result.Success)
                searchControlUser.SetSearchResult(ToUserDataTable(result.Data));
            else
                MessageBox.Show(result.Message);
        }

        // 加载用户
        private void LoadUsers()
        {
            var result = _userService.GetAll();
            if (result.Success)
            {
                var available = result.Data;
                searchControlUser.SetSearchResult(ToUserDataTable(available));
            }
        }

        // 工具：UserDto列表转DataTable
        private DataTable ToUserDataTable(IEnumerable<UserDto> users)
        {
            var dt = new DataTable();
            dt.Columns.Add("Id", typeof(int));
            dt.Columns.Add("学号/职工号", typeof(string));
            dt.Columns.Add("姓名", typeof(string));
            dt.Columns.Add("用户名", typeof(string));
            dt.Columns.Add("邮箱", typeof(string));
            dt.Columns.Add("权限", typeof(string));
            foreach (var u in users)
            {
                dt.Rows.Add(u.Id, u.UserId, u.FullName, u.Username, u.Email, u.Role);
            }
            return dt;
        }

        private void btnAddAccount_Click(object sender, EventArgs e)
        {
            // 创建并显示注册窗口
            using (var signForm = new FormSign(_userService, _userRegisterValidator))
            {
                // 设置为管理员添加模式（如果需要特殊处理）
                signForm.IsAdminAdd = true;

                // 显示模态窗口
                if (signForm.ShowDialog() == DialogResult.OK)
                {
                    // 注册成功后刷新用户列表
                    LoadUsers();
                    MessageBox.Show("用户添加成功");
                }
            }
        }

        // _userService中现在没有修改一整个用户的直接方法，只有更新密码的服务。
        private void btnChangeRole_Click(object sender, EventArgs e)
        {
            if (searchControlUser.DgvShow.CurrentRow == null)
            {
                MessageBox.Show("请选择要修改权限的用户");
                return;
            }
            if (MessageBox.Show("确定要修改选中用户的权限吗?", "确认", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            try
            {
                var userId = Convert.ToInt32(searchControlUser.DgvShow.CurrentRow.Cells["学号/职工号"].Value);
                var user = _userService.Search($"{userId}", "UserId");
                var Id = user.Data.FirstOrDefault().Id;

                var currentRole = user.Data.FirstOrDefault().Role;
                var newRole = currentRole == Core.Enums.UserRole.Admin ? Core.Enums.UserRole.Member : Core.Enums.UserRole.Admin;
                var result = _userService.UpdateRole(Id, newRole);
                if (result.Success)
                {
                    // 刷新用户列表
                    LoadUsers();
                    MessageBox.Show("权限修改成功");

                }
                else
                {
                    MessageBox.Show(result.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("修改权限失败: " + ex.Message);
            }
        }


        private void btnDeleteAccount_Click(object sender, EventArgs e)
        {

            if (searchControlUser.DgvShow.CurrentRow == null)
            {
                MessageBox.Show("请选择要删除的用户");
                return;
            }

            if (MessageBox.Show("确定要删除选中的用户吗?", "确认", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                var userId = Convert.ToInt32(searchControlUser.DgvShow.CurrentRow.Cells["学号/职工号"].Value);
                var user = _userService.Search($"{userId}", "UserId");
                var Id = user.Data.FirstOrDefault().Id;

                var result = _userService.Delete(Id);
                if (result.Success)
                {
                    // 从DgvShow中移除行
                    searchControlUser.DgvShow.Rows.RemoveAt(searchControlUser.DgvShow.CurrentRow.Index);
                    MessageBox.Show("删除成功");
                }
                else
                {
                    MessageBox.Show(result.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("删除失败: " + ex.Message);
            }

        }
    }
}
