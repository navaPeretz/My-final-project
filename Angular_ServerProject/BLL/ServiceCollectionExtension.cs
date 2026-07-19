using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL.Functions;
using BLL.Intefaces;
using Dal;
using DTO;
using Microsoft.Extensions.DependencyInjection;

namespace BLL
{
    public static class ServiceCollectionExtension
    {
        public static void AddServices(this IServiceCollection services)
        {
            //dal זימון של פונקציית ההרחבה מה
            services.AddRepositories();
            //טיפול בהזרקות של שכבה זו
            services.AddScoped<ITypeTrips, BLL.Functions.TypeTrip>();
            services.AddScoped<ITrip, BLL.Functions.Trip>();
            services.AddScoped<IInvention, BLL.Functions.Inventions>();
            services.AddScoped<IUsers, BLL.Functions.Users>();

            services.AddSingleton<IContaxt, TripDbContext>();
            services.AddAutoMapper(typeof(Mapper));
        }
    }
}
