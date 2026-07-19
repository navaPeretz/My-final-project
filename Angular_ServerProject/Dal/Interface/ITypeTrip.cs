using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dal;

namespace Dal.Interface
{
    public interface ITypeTrip
    {
        Task<List<TypeTrip>> GetAllAsync();
        Task<TypeTrip> GetByIdAsync(int id);
        Task<int> AddAsync(TypeTrip entity);
        Task<bool> DeleteAsync(int id);



    }
}
