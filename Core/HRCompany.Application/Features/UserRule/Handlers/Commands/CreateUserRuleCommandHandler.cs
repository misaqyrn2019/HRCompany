using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.Features.UserRule.Requests.Commands;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HRCompany.Domain.Models;
using HRCompany.Application.DTOs.Province;
using HRCompany.Application.DTOs.Province.Validator;
using HRCompany.Application.Exception;

namespace HRCompany.Application.Features.UserRule.Handlers.Commands
{
    public class CreateUserRuleCommandHandler : IRequestHandler<CreateUserRuleCommand, Unit>
    {
        private readonly IMapper _mapper;
        private readonly IUserRuleRepository _userRuleRepository;
        public CreateUserRuleCommandHandler(IMapper mapper, IUserRuleRepository userRuleRepository)
        {
            _mapper = mapper;
            _userRuleRepository = userRuleRepository;
        }

        public async Task<Unit> Handle(CreateUserRuleCommand request, CancellationToken cancellationToken)
        {
            //var Validator = new CreateUserRuleDtoValidator();
            //var ValidationResult = await Validator.ValidateAsync(request.createUserRuleDto);
            //if (ValidationResult.IsValid)
            //{
                var query = _mapper.Map<Domain.Models.UserRule>(request.createUserRuleDto);
                query = await _userRuleRepository.Add(query);

                return Unit.Value;
            //}
            //else
            //    throw new ValidationException(ValidationResult);
        }
    }
}
