using FluentValidation;

namespace HRCompany.Application.DTOs.Province.Validator
{
    public class IProvinceDtoValidator : AbstractValidator<IProvinceDto>
    {
        public IProvinceDtoValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThanOrEqualTo(1).WithMessage("GreaterThanOrEqualTo 1")
                .NotEmpty().WithMessage("Name can not be empty")
                .NotNull().WithMessage("Name can not be null");

            RuleFor(x => x.Name)
                .MinimumLength(2).WithMessage("Minimum Length must be greather than 2")
                .NotEmpty().WithMessage("Name can not be empty")
                .NotNull().WithMessage("Name can not be null");
        }
    }
}
