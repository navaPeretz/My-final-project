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
    public class TripRepository : ITrip
    {
        private readonly IContaxt context;
        private readonly ILogger<string> logger;

        public TripRepository(IContaxt context, ILogger<string> logger)
        {
            this.context = context;
            this.logger = logger;
        }

        public async Task<int> AddAsync(Trip trip)
        {
            try
            {
                var newTrip = await this.context.Trips.AddAsync(trip);
                await context.SaveChangesAsync();
                return newTrip.Entity.Id;
            }
            catch (Exception ex)
            {
                logger.LogError("failed to add trip" + ex.Message.ToString());
                return 0;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var trip = await GetByIdAsync(id); 
                context.Trips.Remove(trip);
                await context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError("failed to delete trip" + ex.Message.ToString());
                return false;
            }
        }

        public async Task<List<Trip>> GetAllAsync()
        {
            try
            { 
                return await context.Trips.Include(t => t.IdTypeNavigation).Include(t => t.Inventions).ThenInclude(i => i.IdUserNavigation).
                    ToListAsync();
            }
            catch (Exception ex)
            {
                logger.LogError("failed to get trips" + ex.Message.ToString());
                return new List<Trip>();
            }
        }

        public async Task<Trip> GetByIdAsync(int id)
        {
            try
            {
                
                var trip = await context.Trips
                   .Include(t => t.IdTypeNavigation)
                   .Include(t => t.Inventions)
                   .ThenInclude(i => i.IdUserNavigation)
                   .FirstOrDefaultAsync(t => t.Id == id);
                if (trip == null)
                {
                    logger.LogError("The Product is null");
                    return new Trip();
                }
                return trip;
            }
            catch (Exception ex)
            {
                logger.LogError("failed to get trip" + ex.Message.ToString());
                return new Trip();
            }
        }

        public async Task<bool> UpdateAsync(Trip entity)
        {
            try
            {
                var tripToUpdate = await GetByIdAsync(entity.Id);
                if (tripToUpdate == null)
                {
                    logger.LogError("the code is not exit");
                    return false;
                }
                tripToUpdate.NumEmptyPlace = entity.NumEmptyPlace;
                tripToUpdate.HourExite = entity.HourExite;
                tripToUpdate.Price = entity.Price;
                tripToUpdate.Picture = entity.Picture;
                tripToUpdate.Destination = entity.Destination;
                tripToUpdate.Date = entity.Date;
                tripToUpdate.IdType = entity.IdType;
                tripToUpdate.LongOfTrip = entity.LongOfTrip;
                await context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError("failed to update trip" + ex.Message.ToString());
                return false;
            }
        }
    }
}
