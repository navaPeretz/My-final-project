using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dal;

namespace Dal.Interface
{
    public interface IUser
    {
        Task<List<User>> GetAllAsync();
        Task<User> GetByEmailAndPasswordAsync(string mail, string password);
        Task<bool> UpdateAsync(User entity);
        Task<int> AddAsync(User entity);
        Task<bool> DeleteAsync(int id);
    }
}
