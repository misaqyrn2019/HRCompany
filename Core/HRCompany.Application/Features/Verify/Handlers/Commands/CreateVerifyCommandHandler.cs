using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.Features.Verify.Requests.Commands;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HRCompany.Domain.Models;
using HRCompany.Application.DTOs.Verify;
using HRCompany.Application.Exception;

namespace HRCompany.Application.Features.Verify.Handlers.Commands
{
    public class CreateVerifyCommandHandler : IRequestHandler<CreateVerifyCommand, Unit>
    {
        private readonly IMapper _mapper;
        private readonly IVerifyRepository _VerifyRepository;
        public CreateVerifyCommandHandler(IMapper mapper, IVerifyRepository VerifyRepository)
        {
            _mapper = mapper;
            _VerifyRepository = VerifyRepository;
        }

        public async Task<Unit> Handle(CreateVerifyCommand request, CancellationToken cancellationToken)
        {
                var query = _mapper.Map<Domain.Models.Verify>(request.createVerifyDto);
                query = await _VerifyRepository.Add(query);

                return Unit.Value;
        }
    }
}
