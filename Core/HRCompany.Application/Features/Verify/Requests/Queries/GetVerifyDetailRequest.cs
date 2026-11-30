using HRCompany.Application.DTOs.Verify;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.Verify.Requests.Queries
{
    public class GetVerifyDetailRequest : IRequest<VerifyDto>
    {
        public GetVerifyDetailRequest(int Id)
        {
            this.Id = Id;
        }
        public int Id { get; set; }
    }
}
