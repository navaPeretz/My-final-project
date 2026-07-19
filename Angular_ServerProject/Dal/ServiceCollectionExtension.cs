using Dal;
using Dal.Interface;
using Dal.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Dal
{
    public static class ServiceCollectionExtension
    {
        public static void AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<ITrip, TripRepository>();
            services.AddScoped<ITypeTrip, TypeTripRepository>();
            services.AddScoped<IInvention, InventionRepository>();
            services.AddScoped<IUser, UsersRepository>();

        }
    }
}