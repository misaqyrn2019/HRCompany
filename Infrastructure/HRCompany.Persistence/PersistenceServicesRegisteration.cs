using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HRCompany.Application.Contracts.Repositories;
using HRCompany.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HRCompany.Persistence
{
    public static class PersistenceServicesRegisteration
    {
        public static IServiceCollection ConfigurePersistenceServices
            (this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<HRCompanyDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("HRCompanyConnectionString"));
            });

            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            services.AddScoped<IProvinceRepository, ProvinceRepository>();
            services.AddScoped<IInOutTimeRepository, InOutTimeRepository>();
            services.AddScoped<IUserRuleRepository, UserRuleRepository>();
            services.AddScoped<IPeriodeDateRepository, PeriodeDateRepository>();
            services.AddScoped<IGroupRepository, GroupRepository>();
            services.AddScoped<IVerifyRepository, VerifyRepository>();
            services.AddScoped<ITypeLeaveRequestRepository, TypeLeaveRequestRepository>();
            services.AddScoped<ICityRepository, CityRepository>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IPersonnelRepository, PersonnelRepository>();
            services.AddScoped<WorktimeService>();
            services.AddScoped<ICalendarRepository, CalendarRepository>();

            return services;
        }
    }
}
