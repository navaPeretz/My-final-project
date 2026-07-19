using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dal;

namespace Dal.Interface
{
    public interface ITrip
    {
        Task<List<Trip>> GetAllAsync();
        Task<Trip> GetByIdAsync(int id);
        Task<bool> UpdateAsync(Trip entity);
        Task<int> AddAsync(Trip entity);
        Task<bool> DeleteAsync(int id);
    }
}
