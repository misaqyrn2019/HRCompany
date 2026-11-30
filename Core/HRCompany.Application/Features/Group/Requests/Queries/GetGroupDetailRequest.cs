using HRCompany.Application.DTOs.Group;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.Group.Requests.Queries
{
    public class GetGroupDetailRequest : IRequest<GroupDto>
    {
        public GetGroupDetailRequest(int Id)
        {
            this.Id = Id;
        }
        public int Id { get; set; }
    }
}
