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
    public class InventionRepository : IInvention
    {
        private readonly IContaxt context;
        private readonly ILogger<string> logger;

        public InventionRepository(IContaxt context, ILogger<string> logger)
        {
            this.context = context;
            this.logger = logger;
        }

        public async Task<int> AddAsync(Invention Invent)
        {
            try
            {
                var newInvention = await this.context.Inventions.AddAsync(Invent);
                await context.SaveChangesAsync();
                return newInvention.Entity.Id;
            }
            catch (Exception ex)
            {
                logger.LogError("The invention was failed" + ex.Message.ToString());
                return 0;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var invention = await GetByIdAsync(id);
                context.Inventions.Remove(invention);
                await context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError("failed to delete invention" + ex.Message.ToString());
                return false;
            }
        }

        public async Task<List<Invention>> GetAllAsync()
        {
            try
            {
                return await context.Inventions.Include(t => t.IdUserNavigation).Include(t => t.IdTripNavigation)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                logger.LogError("failed to get inventions" + ex.Message.ToString());
                return new List<Invention>();
            }
        }

        public async Task<Invention> GetByIdAsync(int id)
        {
            try
            {
                var invention = await context.Inventions
                    .Include(t => t.IdTripNavigation)
                    .Include(t => t.IdUserNavigation)
                    .FirstOrDefaultAsync(p => p.Id == id);
                if (invention == null)
                {
                    logger.LogError("The invention is null");
                    return new Invention();
                }
                return invention;
            }
            catch (Exception ex)
            {
                logger.LogError("failed to get invention" + ex.Message.ToString());
                return new Invention();
            }
        }
    }
}
