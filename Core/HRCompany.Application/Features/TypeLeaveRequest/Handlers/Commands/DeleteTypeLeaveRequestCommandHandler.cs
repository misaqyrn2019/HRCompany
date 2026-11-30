using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.Features.TypeLeaveRequest.Requests.Commands;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.TypeLeaveRequest.Handlers.Commands
{
    public class DeleteTypeLeaveRequestCommandHandler : IRequestHandler<DeleteTypeLeaveRequestCommand, Unit>
    {
        private readonly IMapper _mapper;
        private readonly ITypeLeaveRequestRepository _TypeLeaveRequestRepository;
        public DeleteTypeLeaveRequestCommandHandler(IMapper mapper, ITypeLeaveRequestRepository TypeLeaveRequestRepository)
        {
            _mapper = mapper;
            _TypeLeaveRequestRepository = TypeLeaveRequestRepository;
        }
        public async Task<Unit> Handle(DeleteTypeLeaveRequestCommand request, CancellationToken cancellationToken)
        {
            var query = _mapper.Map<Domain.Models.TypeLeaveRequest>(request.deleteTypeLeaveRequestDto);
            await _TypeLeaveRequestRepository.Delete(query);

            return Unit.Value;
        }
    }
}
