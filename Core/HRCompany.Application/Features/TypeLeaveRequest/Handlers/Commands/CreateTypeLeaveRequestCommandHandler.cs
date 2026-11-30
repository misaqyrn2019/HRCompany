using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.Features.TypeLeaveRequest.Requests.Commands;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HRCompany.Domain.Models;
using HRCompany.Application.DTOs.TypeLeaveRequest;
using HRCompany.Application.Exception;

namespace HRCompany.Application.Features.TypeLeaveRequest.Handlers.Commands
{
    public class CreateTypeLeaveRequestCommandHandler : IRequestHandler<CreateTypeLeaveRequestCommand, Unit>
    {
        private readonly IMapper _mapper;
        private readonly ITypeLeaveRequestRepository _TypeLeaveRequestRepository;
        public CreateTypeLeaveRequestCommandHandler(IMapper mapper, ITypeLeaveRequestRepository TypeLeaveRequestRepository)
        {
            _mapper = mapper;
            _TypeLeaveRequestRepository = TypeLeaveRequestRepository;
        }

        public async Task<Unit> Handle(CreateTypeLeaveRequestCommand request, CancellationToken cancellationToken)
        {
                var query = _mapper.Map<Domain.Models.TypeLeaveRequest>(request.createTypeLeaveRequestDto);
                query = await _TypeLeaveRequestRepository.Add(query);

                return Unit.Value;
        }
    }
}
