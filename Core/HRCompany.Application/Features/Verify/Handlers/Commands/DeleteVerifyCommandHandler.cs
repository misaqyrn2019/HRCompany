using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.Features.Verify.Requests.Commands;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.Verify.Handlers.Commands
{
    public class DeleteVerifyCommandHandler : IRequestHandler<DeleteVerifyCommand, Unit>
    {
        private readonly IMapper _mapper;
        private readonly IVerifyRepository _VerifyRepository;
        public DeleteVerifyCommandHandler(IMapper mapper, IVerifyRepository VerifyRepository)
        {
            _mapper = mapper;
            _VerifyRepository = VerifyRepository;
        }
        public async Task<Unit> Handle(DeleteVerifyCommand request, CancellationToken cancellationToken)
        {
            var query = _mapper.Map<Domain.Models.Verify>(request.deleteVerifyDto);
            await _VerifyRepository.Delete(query);

            return Unit.Value;
        }
    }
}
