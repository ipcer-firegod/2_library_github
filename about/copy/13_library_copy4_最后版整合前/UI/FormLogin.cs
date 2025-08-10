
using _13_library.Core.DTOs;
using _13_library.Core.Enums;
using _13_library.Service.Interfaces;
using _13_library.Service.Validation;
using _13_library.UI;
using FluentValidation;

namespace _13_library
{
    public partial class FormLogin : Form
    {
        //public FormLogin()
        //{
        //    InitializeComponent();
        //}

        private readonly IValidator<UserLoginDto> _loginValidator;
        private readonly IValidator<UserRegisterDto> _registerValidator;
        private readonly IBookService _bookService;
        private readonly IBorrowService _borrowService;
        private readonly IUserService _userService;
        // 通过构造函数注入依赖
        public FormLogin(
            IUserService userService,
            IValidator<UserLoginDto> loginValidator,
            IValidator<UserRegisterDto> registerValidator,
            IBookService bookService,
            IBorrowService borrowService)
        {
            _userService = userService;
            _loginValidator = loginValidator;
            _registerValidator = registerValidator;
            _bookService = bookService;
            _borrowService = borrowService;
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUserName.Text.Trim();
            string password = txtUserPwd.Text.Trim();

            // 验证输入
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("请输入用户名和密码");
                return;
            }

            // 使用UserLoginDto调用Service的Login方法
            var loginDto = new UserLoginDto { Username = username, Password = password };
            var validationResult = _loginValidator.Validate(loginDto);
            if (!validationResult.IsValid)
            {
                MessageBox.Show(string.Join(Environment.NewLine, validationResult.Errors.Select(e => e.ErrorMessage)));
                return;
            }

            var result = _userService.Login(loginDto);
            var role = result.Data?.Role;

            if (result.Success && result.Data != null)
            {
                // 
                this.Hide();
                FormMain mainForm = new FormMain(result.Data, _bookService, _borrowService, _userService, _registerValidator); // ����UserDto
                if (role == UserRole.Member)
                {
                    mainForm.MunMainMenu.Items[1].Visible = false;
                    mainForm.MunMainMenu.Items[2].Visible = false;
                    mainForm.MunMainMenu.Items[3].Visible = false;
                }

                mainForm.Closed += (s, args) => this.Close();
                mainForm.Show();
            }
            else
            {
                // 登录失败，显示错误消息
                MessageBox.Show(result.Message ?? "登录失败");
                txtUserPwd.Text = string.Empty;
            }
        }

        private void btnSign_Click(object sender, EventArgs e)
        {
            FormSign signForm = new FormSign(_userService, _registerValidator);
            signForm.ShowDialog();
        }

    }
}
