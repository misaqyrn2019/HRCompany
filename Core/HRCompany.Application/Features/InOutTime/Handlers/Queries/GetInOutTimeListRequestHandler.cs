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
    public class GetInOutTimeListRequestHandler :
        IRequestHandler<GetInOutTimeListRequest, List<InOutTimeDto>>
    {
        private readonly IInOutTimeRepository _inOutTimeRepository;
        private readonly IMapper _mapper;
        public GetInOutTimeListRequestHandler(IInOutTimeRepository inOutTimeRepository, IMapper mapper)
        {
            _mapper = mapper;
            _inOutTimeRepository = inOutTimeRepository;
        }
        public async Task<List<InOutTimeDto>> Handle(GetInOutTimeListRequest request, CancellationToken cancellationToken)
        {
            var records = request.FromWorkDate is DateTime from && request.ToWorkDate is DateTime to
                ? await _inOutTimeRepository.GetWorkdays(from, to, request.PersonnelId)
                : await _inOutTimeRepository.GetAll();
            return _mapper.Map<List<InOutTimeDto>>(records);
        }
    }
}
