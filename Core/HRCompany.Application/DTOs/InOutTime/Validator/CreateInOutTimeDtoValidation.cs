using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.DTOs.InOutTime.Validator
{
    public class CreateInOutTimeDtoValidation : AbstractValidator<CreateInOutTimeDto>
    {
        public CreateInOutTimeDtoValidation()
        {
            RuleFor(x => x.IdPersonnel)
                .NotEmpty().WithMessage("can not be empty")
                .NotNull().WithMessage("can not be null")
                .GreaterThanOrEqualTo(1).WithMessage("GreaterThanOrEqualTo 1");

        }
    }
}
