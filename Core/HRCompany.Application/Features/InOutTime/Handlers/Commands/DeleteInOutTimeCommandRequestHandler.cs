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
    public class DeleteInOutTimeCommandRequestHandler : IRequestHandler<DeleteInOutTimeCommandRequest, DeleteInOutTimeDto>
    {
        private readonly IMapper _mapper;
        private readonly IInOutTimeRepository _inOutTimeRepository;
        public DeleteInOutTimeCommandRequestHandler(IInOutTimeRepository inOutTimeRepository, IMapper mapper)
        {
            _mapper = mapper;
            _inOutTimeRepository = inOutTimeRepository;
        }
        public async Task<DeleteInOutTimeDto> Handle(DeleteInOutTimeCommandRequest request, CancellationToken cancellationToken)
        {
            var Validator = new DeleteInOutTimeDtoValidation();
            var ValidationResult = await Validator.ValidateAsync(request.deleteInOutTimeDto);
            if (ValidationResult.IsValid)
            {
                var query = _mapper.Map<Domain.Models.InOutTime>(request.deleteInOutTimeDto);
                await _inOutTimeRepository.Delete(query);

                return request.deleteInOutTimeDto;
            }
            else
                throw new ValidationException(ValidationResult);
        }
    }
}
