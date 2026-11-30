using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.DTOs.InOutTime;
using HRCompany.Application.DTOs.InOutTime.Validator;
using HRCompany.Application.Features.InOutTime.Requests.Queries;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.InOutTime.Handlers.Queries
{
    public class GetInOutTimeWithDateAndPersonnelRequestHandler : IRequestHandler<GetInOutTimeWithDateAndPersonnelRequest, List<InOutTimeDto>>
    {
        private readonly IMapper _mapper;
        private readonly IInOutTimeRepository _inOutTimeRepository;
        public GetInOutTimeWithDateAndPersonnelRequestHandler(IMapper mapper, IInOutTimeRepository inOutTimeRepository)
        {
            _mapper = mapper;
            _inOutTimeRepository = inOutTimeRepository;
        }
        public async Task<List<InOutTimeDto>> Handle(GetInOutTimeWithDateAndPersonnelRequest request, CancellationToken cancellationToken)
        {
            if (request.StartDate.HasValue &&
               request.EndDate.HasValue &&
               request.IdPersonnel.HasValue)
            {
                var query = await _inOutTimeRepository.GetPersonnelWithDate(
                    request.StartDate.Value,
                    request.EndDate.Value,
                    request.IdPersonnel.Value,
                    request.UserName ?? string.Empty);

                return _mapper.Map<List<InOutTimeDto>>(query);
            }
            else
                throw new NotImplementedException();
        }
    }
}
