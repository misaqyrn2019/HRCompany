using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
namespace HRCompany.Domain
{
    public static class DomainServicesRegisteration
    {
        public static IServiceCollection ConfigureDomainServices(this IServiceCollection services)
        {
            return services;
        }
    }
}
