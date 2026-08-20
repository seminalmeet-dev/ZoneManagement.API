using Microsoft.Extensions.DependencyInjection;
using ZoneManagement.Application.Interfaces;
using ZoneManagement.Persistence.Connection;
using ZoneManagement.Persistence.Repositories;

namespace ZoneManagement.Persistence.DependencyInjection
{
    public static class PersistenceRegistration
    {
        public static IServiceCollection AddPersistence(this IServiceCollection services)
        {
            services.AddSingleton<DbConnectionFactory>();

            services.AddScoped<IZoneRepository, ZoneRepository>();
            services.AddScoped<ILoginRepository, LoginRepository>();
            services.AddScoped<ITitleRepository, TitleRepository>();

            return services;
        }
    }
}