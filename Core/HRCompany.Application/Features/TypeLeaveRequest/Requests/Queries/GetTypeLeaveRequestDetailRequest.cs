using HRCompany.Application.DTOs.TypeLeaveRequest;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.TypeLeaveRequest.Requests.Queries
{
    public class GetTypeLeaveRequestDetailRequest : IRequest<TypeLeaveRequestDto>
    {
        public GetTypeLeaveRequestDetailRequest(int Id)
        {
            this.Id = Id;
        }
        public int Id { get; set; }
    }
}
