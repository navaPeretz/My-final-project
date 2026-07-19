using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dal;
using Dal.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Dal.Repositories
{
    public class TypeTripRepository : ITypeTrip
    {
        private readonly IContaxt context;
        private readonly ILogger<string> logger;

        public TypeTripRepository(IContaxt context, ILogger<string> logger)
        {
            this.context = context;
            this.logger = logger;
        }

        public async Task<int> AddAsync(TypeTrip typeTrip)
        {
            try
            {
                var newTypeTrip = await this.context.TypeTrips.AddAsync(typeTrip);
                await context.SaveChangesAsync();
                return newTypeTrip.Entity.Id;
            }
            catch (Exception ex)
            {
                logger.LogError("failed to add type of trip" + ex.Message.ToString());
                return -1;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var typeTrip = await GetByIdAsync(id);
                context.TypeTrips.Remove(typeTrip);
                await context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError("failed to delete type of trip" + ex.Message.ToString());
                return false;
            }
        }

        public async Task<List<TypeTrip>> GetAllAsync()
        {
            try
            {
                return await context.TypeTrips.ToListAsync();
            }
            catch (Exception ex)
            {
                logger.LogError("failed to get types of trips" + ex.Message.ToString());
                return new List<TypeTrip>();
            }
        }

        public async Task<TypeTrip> GetByIdAsync(int id)
        {
            try
            {
                var typeTrip = await context.TypeTrips.FirstOrDefaultAsync(p => p.Id == id);
                if (typeTrip == null)
                {
                    logger.LogError("The Product is null");
                    return new TypeTrip();
                }
                return typeTrip;
            }
            catch (Exception ex)
            {
                logger.LogError("failed to get type of trip" + ex.Message.ToString());
                return new TypeTrip();
            }
        }
    }
}
