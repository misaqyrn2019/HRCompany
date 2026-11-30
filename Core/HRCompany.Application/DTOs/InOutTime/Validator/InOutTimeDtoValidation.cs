using FluentValidation;

namespace HRCompany.Application.DTOs.InOutTime.Validator
{
    public class InOutTimeDtoValidation : AbstractValidator<InOutTimeDto>
    {
        public InOutTimeDtoValidation()
        {
            Include(new IInOutTimeDtoValidation());
        }
    }
}
