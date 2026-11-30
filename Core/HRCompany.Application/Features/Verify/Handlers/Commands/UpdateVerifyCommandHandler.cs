using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.DTOs.Verify;
using HRCompany.Application.Features.Verify.Requests.Commands;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.Verify.Handlers.Commands
{
    public class UpdateVerifyCommandHandler : IRequestHandler<UpdateVerifyCommand, UpdateVerifyDto>
    {
        private readonly IMapper _mapper;
        private readonly IVerifyRepository _VerifyRepository;
        public UpdateVerifyCommandHandler(IMapper mapper,IVerifyRepository VerifyRepository)
        {
            _mapper = mapper;
            _VerifyRepository = VerifyRepository;
        }

        public async Task<UpdateVerifyDto> Handle(UpdateVerifyCommand request, CancellationToken cancellationToken)
        {
            var query = _mapper.Map<Domain.Models.Verify>(request.updateVerifyDto);
            query = await _VerifyRepository.Update(query);

            return _mapper.Map<UpdateVerifyDto>(query);
        }
    }
}
