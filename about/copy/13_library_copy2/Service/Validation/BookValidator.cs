using _13_library.Core.Common;
using _13_library.Core.DTOs;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_library.Service.Validation
{
    internal class BookValidator : AbstractValidator<BookDto>
    {
        public BookValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("书名不能为空")
                .MaximumLength(100).WithMessage("书名长度不能超过100个字符");

            RuleFor(x => x.Author)
                .NotEmpty().WithMessage("作者不能为空")
                .MaximumLength(50).WithMessage("作者名称不能超过50个字符");

            RuleFor(x => x.ISBN)
                .NotEmpty().WithMessage("ISBN不能为空")
                .Length(10, 13).WithMessage("ISBN长度必须在10-13个字符之间");

            RuleFor(x => x.PublicationDate)
                .LessThanOrEqualTo(DateTime.Now).WithMessage("出版日期不能晚于当前日期");

            RuleFor(x => x.TotalCopies)
                .GreaterThanOrEqualTo(0).WithMessage("总藏书量必须大于等于0");

            RuleFor(x => x.AvailableCopies)
                .GreaterThanOrEqualTo(0).WithMessage("可借数量不能小于0")
                .LessThanOrEqualTo(x => x.TotalCopies).WithMessage("可借数量不能大于总藏书量");
        }
    }
}
