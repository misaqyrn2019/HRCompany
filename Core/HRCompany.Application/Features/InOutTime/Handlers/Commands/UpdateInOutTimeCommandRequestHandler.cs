using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.DTOs.InOutTime;
using HRCompany.Application.DTOs.InOutTime.Validator;
using HRCompany.Application.Exception;
using HRCompany.Application.Features.InOutTime.Requests.Commands;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.InOutTime.Handlers.Commands
{
    public class UpdateInOutTimeCommandRequestHandler : IRequestHandler<UpdateInOutTimeCommandRequest, UpdateInOutTimeDto>
    {
        private readonly IMapper _mapper;
        private readonly IInOutTimeRepository _inOutTimeRepository;
        public UpdateInOutTimeCommandRequestHandler(IInOutTimeRepository inOutTimeRepository, IMapper mapper)
        {
            _mapper = mapper;
            _inOutTimeRepository = inOutTimeRepository;
        }

        public async Task<UpdateInOutTimeDto> Handle(UpdateInOutTimeCommandRequest request, CancellationToken cancellationToken)
        {
            var Validator = new UpdateInOutTimeDtoValidation();
            var ValidationResult = await Validator.ValidateAsync(request.updateInOutTimeDto);
            if (ValidationResult.IsValid)
            {
                var query = _mapper.Map<Domain.Models.InOutTime>(request.updateInOutTimeDto);
                var saved = await _inOutTimeRepository.Update(query);
                return _mapper.Map<UpdateInOutTimeDto>(saved);
            }
            else
                throw new ValidationException(ValidationResult);
        }
    }
}
