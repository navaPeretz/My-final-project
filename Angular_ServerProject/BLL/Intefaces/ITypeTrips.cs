using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO.Classes;

namespace BLL.Intefaces
{
    public interface ITypeTrips
    {
        Task<int> AddNewTypeTripAsync(TypeTripDTO typeTrip);
        Task<bool> DeleteAsync(int id);
        Task<List<TypeTripDTO>> GetAllTypeTripAsync();

    }
}
