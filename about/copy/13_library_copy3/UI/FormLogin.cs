
using _13_library.Service.Interfaces;
using _13_library.Service.Validation;
using _13_library.UI;

namespace _13_library
{
    public partial class FormLogin : Form
    {
        //public FormLogin()
        //{
        //    InitializeComponent();
        //}
        private readonly IUserService _userService;

        // 通过构造函数进行依赖注入
        public FormLogin(IUserService userService)
        {
            _userService = userService;
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUserName.Text.Trim();
            string password = txtUserPwd.Text.Trim();

            // 简单验证输入     （不是已经有Validator了吗？还需这个么？）
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("请输入用户名和密码");
                return;
            }

            //bool isValid = _userService.ValidateUserCredentials(username, password);
            //if (isValid)
            //{
            //    // 登录成功，打开主窗口
            //    this.Hide();
            //    FormMain mainForm = new FormMain();
            //    mainForm.Closed += (s, args) => this.Close();
            //    mainForm.Show();
            //}
            bool isValid = _userService.ValidateUserCredentials(username, password);
            if (isValid)
            {
                // 获取当前用户信息
                var user = _userService.GetUserByUsername(username);
                if (user == null)
                {
                    MessageBox.Show("用户信息获取失败");
                    return;
                }

                this.Hide();
                FormMain mainForm = new FormMain(user); // 传递UserDto
                mainForm.Closed += (s, args) => this.Close();
                mainForm.Show();
            }
            else
            {
                // 登录失败，显示错误消息
                MessageBox.Show("用户名或密码错误");
                // 清空密码框
                txtUserPwd.Text = string.Empty;
            }
        }

        private void btnSign_Click(object sender, EventArgs e)
        {
            // 打开注册窗口
            FormSign signForm = new FormSign(_userService, new UserValidator());
            signForm.ShowDialog();
        }

    }
}
