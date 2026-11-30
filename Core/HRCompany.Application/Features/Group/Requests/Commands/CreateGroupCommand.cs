using HRCompany.Application.DTOs.Group;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRCompany.Application.Features.Group.Requests.Commands
{
    public class CreateGroupCommand : IRequest<Unit>
    {
        public CreateGroupDto createGroupDto { get; set; }
    }
}
