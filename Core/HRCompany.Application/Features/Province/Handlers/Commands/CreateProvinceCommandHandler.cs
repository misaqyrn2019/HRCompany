using AutoMapper;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Application.Features.Province.Requests.Commands;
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

namespace HRCompany.Application.Features.Province.Handlers.Commands
{
    public class CreateProvinceCommandHandler : IRequestHandler<CreateProvinceCommand, Unit>
    {
        private readonly IMapper _mapper;
        private readonly IProvinceRepository _provinceRepository;
        public CreateProvinceCommandHandler(IMapper mapper, IProvinceRepository provinceRepository)
        {
            _mapper = mapper;
            _provinceRepository = provinceRepository;
        }

        public async Task<Unit> Handle(CreateProvinceCommand request, CancellationToken cancellationToken)
        {
            var Validator = new CreateProvinceDtoValidator();
            var ValidationResult = await Validator.ValidateAsync(request.createProvinceDto);
            if (ValidationResult.IsValid)
            {
                var query = _mapper.Map<Domain.Models.Province>(request.createProvinceDto);
                query = await _provinceRepository.Add(query);

                return Unit.Value;
            }
            else
                throw new ValidationException(ValidationResult);
        }
    }
}
