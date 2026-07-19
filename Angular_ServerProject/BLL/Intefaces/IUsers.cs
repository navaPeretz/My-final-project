using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO.Classes;

namespace BLL.Intefaces
{
    public interface IUsers
    {
        Task<List<UserDTO>> GetAllUsersAsync();
        Task<UserDTO> GetUserByMailAndPassword(string mail, string password);
        Task<int> AddNewUserAsync(UserDTO user);
        Task<bool> UpdateUserAsync(UserDTO user);
        Task<bool> DeleteUserAsync(int id);
        Task<List<TripDTO>> GetAllTrips(int idUser);

    }
}
