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
    public class CreateInOutTimeCommandRequestHandler : IRequestHandler<CreateInOutTimeCommandRequest, CreateInOutTimeDto>
    {
        private readonly IMapper _mapper;
        private readonly IInOutTimeRepository _inOutTimeRepository;
        public CreateInOutTimeCommandRequestHandler(IInOutTimeRepository inOutTimeRepository, IMapper mapper)
        {
            _mapper = mapper;
            _inOutTimeRepository = inOutTimeRepository;
        }
        public async Task<CreateInOutTimeDto> Handle(CreateInOutTimeCommandRequest request, CancellationToken cancellationToken)
        {
            var Validator = new CreateInOutTimeDtoValidation();
            var ValidationResult = await Validator.ValidateAsync(request.createInOutTimeDto);
            if (ValidationResult.IsValid)
            {
                var query = _mapper.Map<Domain.Models.InOutTime>(request.createInOutTimeDto);
                var saved = await _inOutTimeRepository.Add(query);
                return _mapper.Map<CreateInOutTimeDto>(saved);
            }
            else
                throw new ValidationException(ValidationResult);
        }
    }
}
