using FluentValidation;

namespace HRCompany.Application.DTOs.Province.Validator
{
    public class DeleteProvinceDtoValidator : AbstractValidator<DeleteProvinceDto>
    {
        public DeleteProvinceDtoValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThanOrEqualTo(1).WithMessage("GreaterThanOrEqualTo 1")
                .NotEmpty().WithMessage("Name can not be empty")
                .NotNull().WithMessage("Name can not be null");
        }
    }
}
