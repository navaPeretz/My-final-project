using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dal;

namespace Dal.Interface
{
    public interface IInvention
    {
        Task<List<Invention>> GetAllAsync();
        Task<Invention> GetByIdAsync(int id);
        Task<int> AddAsync(Invention entity);
        Task<bool> DeleteAsync(int id);
    }
}
