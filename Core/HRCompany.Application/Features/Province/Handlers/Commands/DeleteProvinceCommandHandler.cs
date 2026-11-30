using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.Features.Province.Requests.Commands;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.Province.Handlers.Commands
{
    public class DeleteProvinceCommandHandler : IRequestHandler<DeleteProvinceCommand, Unit>
    {
        private readonly IMapper _mapper;
        private readonly IProvinceRepository _provinceRepository;
        public DeleteProvinceCommandHandler(IMapper mapper, IProvinceRepository provinceRepository)
        {
            _mapper = mapper;
            _provinceRepository = provinceRepository;
        }
        public async Task<Unit> Handle(DeleteProvinceCommand request, CancellationToken cancellationToken)
        {
            var query = _mapper.Map<Domain.Models.Province>(request.deleteProvinceDto);
            await _provinceRepository.Delete(query);

            return Unit.Value;
        }
    }
}
