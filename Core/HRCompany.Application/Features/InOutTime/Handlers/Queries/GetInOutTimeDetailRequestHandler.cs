using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.DTOs.InOutTime;
using HRCompany.Application.Features.InOutTime.Requests.Queries;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.InOutTime.Handlers.Queries
{
    public class GetInOutTimeDetailRequestHandler : IRequestHandler<GetInOutTimeDetailRequest, InOutTimeDto>
    {
        private readonly IMapper _mapper;
        private readonly IInOutTimeRepository _inOutTimeRepository;
        public GetInOutTimeDetailRequestHandler(IMapper mapper, IInOutTimeRepository inOutTimeRepository)
        {
            _mapper = mapper;
            _inOutTimeRepository = inOutTimeRepository;
        }

        public async Task<InOutTimeDto> Handle(GetInOutTimeDetailRequest request, CancellationToken cancellationToken) =>
            _mapper.Map<InOutTimeDto>(await _inOutTimeRepository.GetDetail(request.Id));
    }
}
