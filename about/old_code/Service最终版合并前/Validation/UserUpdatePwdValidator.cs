using _13_library.Core.DTOs;
using FluentValidation;

namespace _13_library.Service.Validators
{
    public class UserUpdatePwdDtoValidator : AbstractValidator<UserUpdatePwdDto>
    {
        public UserUpdatePwdDtoValidator()
        {
            RuleFor(x => x.Username).NotEmpty().WithMessage("用户名不能为空");
            RuleFor(x => x.NewPassword).MinimumLength(6).WithMessage("新密码至少6位");
        }
    }
}