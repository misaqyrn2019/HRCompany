using HRCompany.Application.DTOs.Verify;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.Verify.Requests.Commands
{
    public class UpdateVerifyCommand : IRequest<UpdateVerifyDto>
    {
        public UpdateVerifyDto updateVerifyDto { get; set; }
    }
}
