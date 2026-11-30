using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.DTOs.TypeLeaveRequest;
using HRCompany.Application.Features.TypeLeaveRequest.Requests.Commands;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.TypeLeaveRequest.Handlers.Commands
{
    public class UpdateTypeLeaveRequestCommandHandler : IRequestHandler<UpdateTypeLeaveRequestCommand, UpdateTypeLeaveRequestDto>
    {
        private readonly IMapper _mapper;
        private readonly ITypeLeaveRequestRepository _TypeLeaveRequestRepository;
        public UpdateTypeLeaveRequestCommandHandler(IMapper mapper,ITypeLeaveRequestRepository TypeLeaveRequestRepository)
        {
            _mapper = mapper;
            _TypeLeaveRequestRepository = TypeLeaveRequestRepository;
        }

        public async Task<UpdateTypeLeaveRequestDto> Handle(UpdateTypeLeaveRequestCommand request, CancellationToken cancellationToken)
        {
            var query = _mapper.Map<Domain.Models.TypeLeaveRequest>(request.updateTypeLeaveRequestDto);
            query = await _TypeLeaveRequestRepository.Update(query);

            return _mapper.Map<UpdateTypeLeaveRequestDto>(query);
        }
    }
}
