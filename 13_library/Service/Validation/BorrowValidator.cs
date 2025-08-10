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
    public class BorrowValidator : AbstractValidator<BorrowRecordDto>
    {
        public BorrowValidator()
        {
            RuleFor(x => x.BookId).GreaterThan(0).WithMessage("书籍ID无效");

            RuleFor(x => x.UserId).GreaterThan(0).WithMessage("用户ID无效");

            RuleFor(x => x.BorrowDate).NotEqual(default(DateTime)).WithMessage("借阅日期无效");

            RuleFor(x => x.DueDate).NotEqual(default(DateTime)).WithMessage("到期日期无效");

            //RuleFor(x => x.ReturnDate).Must(BeAValidReturnDate).WithMessage("归还日期无效");
            RuleFor(x => x.ReturnDate)
                .Must((dto, returnDate) => !returnDate.HasValue || returnDate >= dto.BorrowDate)
                .WithMessage("归还日期不能早于借阅日期");

            RuleFor(x => x.Notes).MaximumLength(AppConstants.BorrowConstants.MaxNotesLength).WithMessage($"备注长度不能超过{AppConstants.BorrowConstants.MaxNotesLength}个字符");


            /*             RuleFor(x => x.BookTitle)
                            .NotEmpty().WithMessage("书籍标题不能为空")
                            .Length(0, AppConstants.BookConstants.MaxTitleLength).WithMessage($"书籍标题长度不能超过{AppConstants.BookConstants.MaxTitleLength}个字符");

                        RuleFor(x => x.UserName)
                            .NotEmpty().WithMessage("用户名不能为空")
                            .Length(0, AppConstants.UserConstants.MaxNameLength).WithMessage($"用户名长度不能超过{AppConstants.UserConstants.MaxNameLength}个字符");
             */
        }

        // private bool BeAValidReturnDate(DateTime? returnDate)
        // {
        //     if (!returnDate.HasValue) return true;
        //     return returnDate.Value >= DateTime.Now;
        // }
    }
}
