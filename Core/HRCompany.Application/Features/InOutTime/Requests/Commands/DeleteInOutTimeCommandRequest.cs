using HRCompany.Application.DTOs.InOutTime;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.InOutTime.Requests.Commands
{
    public class DeleteInOutTimeCommandRequest : IRequest<DeleteInOutTimeDto>
    {
        public DeleteInOutTimeDto deleteInOutTimeDto { get; set; }
    }
}
