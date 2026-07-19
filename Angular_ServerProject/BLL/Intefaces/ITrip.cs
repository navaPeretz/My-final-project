using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO.Classes;

namespace BLL.Intefaces
{
    public interface ITrip
    {
        Task<List<TripDTO>> GetAllTripAsync();
        Task<TripDTO> GetTripByIdAsync(int id);
        Task<int> AddNewTripAsync(TripDTO tripDTO);
        Task<bool> UpdateTripAsync(TripDTO tripDTO);
        Task<List<InventionDTO>> GetAllInventionAsync(int id);
    }
}
