using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace BarberSaaS.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Isso registra o MediatR e procura automaticamente todos os Handlers dentro deste projeto
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

            return services;
        }
    }
}