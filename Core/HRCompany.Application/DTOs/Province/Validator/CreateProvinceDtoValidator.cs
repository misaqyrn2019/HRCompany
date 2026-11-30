using FluentValidation;

namespace HRCompany.Application.DTOs.Province.Validator
{
    public class CreateProvinceDtoValidator : AbstractValidator<CreateProvinceDto>
    {
        public CreateProvinceDtoValidator()
        {
            RuleFor(x => x.Name)
                .MinimumLength(2).WithMessage("Minimum Length must be greather than 2")
                .NotEmpty().WithMessage("Name can not be empty")
                .NotNull().WithMessage("Name can not be null");
        }
    }
}
