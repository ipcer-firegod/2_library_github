using _13_library.Core.Common;
using _13_library.Core.DTOs;
using FluentValidation;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace _13_library.Service.Validation
{
    public class UserValidator : AbstractValidator<UserDto>
    {
        public UserValidator()
        {
            // RuleFor(x => x.UserId).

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


            RuleFor(x => x.Role)
                .IsInEnum().WithMessage("角色无效");

            RuleFor(x => x.RegistrationDate)
                .LessThanOrEqualTo(DateTime.Now).WithMessage("注册日期不能晚于当前日期1");//GreaterThanOrEqualTo才行。。。
        }

    }
}
