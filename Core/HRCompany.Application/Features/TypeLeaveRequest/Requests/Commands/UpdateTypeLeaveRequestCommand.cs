using HRCompany.Application.DTOs.TypeLeaveRequest;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.TypeLeaveRequest.Requests.Commands
{
    public class UpdateTypeLeaveRequestCommand : IRequest<UpdateTypeLeaveRequestDto>
    {
        public UpdateTypeLeaveRequestDto updateTypeLeaveRequestDto { get; set; }
    }
}
