using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO.Classes;

namespace BLL.Intefaces
{
    public interface IInvention
    {
        //Get all the invention of a trip
        Task<List<InventionDTO>> GetAllToTrip(int id);
        Task<int> AddAsync(InventionDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
