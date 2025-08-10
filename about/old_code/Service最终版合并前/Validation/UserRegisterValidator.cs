using System.Text.RegularExpressions;
using _13_library.Core.DTOs;
using FluentValidation;

namespace _13_library.Service.Validators
{
    public class UserRegisterValidator : AbstractValidator<UserRegisterDto>
    {
        public UserRegisterValidator()
        {

            RuleFor(x => x.UserId).NotEmpty().WithMessage("用户ID不能为空");
            
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("姓名不能为空")
                .MaximumLength(50).WithMessage("姓名长度不能超过50个字符");

            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("用户名不能为空")
                .MaximumLength(20).WithMessage("用户名长度不能超过20个字符")
                .Matches(new Regex(@"^[a-zA-Z0-9_]+$")).WithMessage("用户名只能包含字母、数字和下划线");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("邮箱不能为空")
                .EmailAddress().WithMessage("邮箱格式不正确");

            RuleFor(x => x.Password).MinimumLength(6).WithMessage("密码至少6位");
        }
    }
}