using _13_library.Core.Common;
using _13_library.Core.DTOs;
using _13_library.Core.Enums;
using _13_library.Service.Interfaces;
using _13_library.Service.Validation;
using FluentValidation;
using FluentValidation.Results;


namespace _13_library.UI
{
    public partial class FormSign : Form
    {

        // 在FormSign类中添加属性
        public bool IsAdminAdd { get; set; } = false;

        private readonly IUserService _userService;

        // private readonly UserRegisterValidator _userValidator; ?? 为什么用下面这种
        private readonly IValidator<UserRegisterDto> _registerValidator;

        public FormSign(IUserService userService, IValidator<UserRegisterDto> registerValidator)
        {
            _userService = userService;
            _registerValidator = registerValidator;
            InitializeComponent();
        }


        private void btnSignIn_Click(object sender, EventArgs e)
        {
            string userId = txtId.Text.Trim();
            string fullName = txtFullNameInSign.Text.Trim();
            string username = txtUserNameInSign.Text.Trim();
            string email = txtEmaiInSign.Text.Trim();
            string password = txtUserPwdInSign.Text.Trim();
            string ensuerPassword = txtUserPwdEnsuerInSign.Text.Trim();

            // 基本验证
            if (string.IsNullOrEmpty(userId) ||
                string.IsNullOrEmpty(fullName) ||
                string.IsNullOrEmpty(username) ||
                string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(ensuerPassword))
            {
                MessageBox.Show("所有字段不能为空");
                return;
            }
            // 验证密码是否一致
            if (password != ensuerPassword)
            {
                MessageBox.Show("两次输入的密码不一致");
                txtUserPwdEnsure.Focus();
                return;
            }

            // 创建用户DTO
            var registerDto = new UserRegisterDto
            {
                UserId = userId,
                FullName = fullName,
                Username = username,
                Email = email,
                Password = password
            };

            // 使用验证器验证DTO
            var validationResult = _registerValidator.Validate(registerDto);
            if (!validationResult.IsValid)
            {
                string errorMessage = string.Join(Environment.NewLine, validationResult.Errors.Select(e => e.ErrorMessage));
                MessageBox.Show(errorMessage);
                return;
            }

            // 调用服务添加用户
            var result = _userService.Register(registerDto);
            if (result.Success)
            {
                if (IsAdminAdd)
                {
                    MessageBox.Show("管理员添加成功，请登录！");
                }
                else
                {
                    MessageBox.Show("注册成功，请登录！");
                }
                this.Close();
            }
            else
            {
                MessageBox.Show($"注册失败：{result.Message}");
            }
        }

        private void btnCancelSign_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}
