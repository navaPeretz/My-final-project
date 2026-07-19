using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL.Intefaces;
using Dal.Repositories;
using Dal;
using DTO.Classes;
using Microsoft.Extensions.Logging;
using AutoMapper;

namespace BLL.Functions
{
    public class Trip : ITrip
    {
        private readonly Dal.Interface.ITrip tripRepository;
        private readonly IMapper mapper;
        private readonly ILogger<string> logger;
        public Trip(Dal.Interface.ITrip tripRepository, IMapper mapper, ILogger<string> logger)
        {
            this.tripRepository = tripRepository;
            this.mapper = mapper;
            this.logger = logger;
        }

        public async Task<int> AddNewTripAsync(TripDTO tripDTO)
        {
            try
            {
                if (tripDTO.Date > DateTime.Now && tripDTO.Date <= DateTime.Now.AddMonths(3)
                    && tripDTO.LongOfTrip >= 3 && tripDTO.LongOfTrip <= 12
                    && tripDTO.NumEmptyPlace > 0
                    && tripDTO.Price > 0 && tripDTO.Price <= 900)
                {
                    var mapTrip = mapper.Map<Dal.Trip>(tripDTO);
                    var answer = await tripRepository.AddAsync(mapTrip);

                    return answer;
                }
                return -1;
            }
            catch (Exception ex)
            {
                logger.LogError("faild to add trip of in the service" + ex.Message);
                throw ex;
            }
        }

        public async Task<List<InventionDTO>> GetAllInventionAsync(int idTrip)
        {
            var trip = await tripRepository.GetByIdAsync (idTrip);
            List<InventionDTO> l = new List<InventionDTO>();
            var inve = trip.Inventions;
            foreach (var invention in inve)
            {
                var i = mapper.Map<InventionDTO>(invention);
                l.Add(i);
            }
            return l;
        }

        public async Task<List<TripDTO>> GetAllTripAsync()
        {
            try
            {
                var answer = await tripRepository.GetAllAsync();
                return mapper.Map<List<TripDTO>>(answer);
            }
            catch (Exception ex)
            {
                logger.LogError("faild to get all trips in the service" + ex.Message);
                throw ex;
            }
        }

        public async Task<TripDTO> GetTripByIdAsync(int id)
        {
            try
            {
                var answer = await tripRepository.GetByIdAsync(id);
                return mapper.Map<TripDTO>(answer);
            }
            catch (Exception ex)
            {
                logger.LogError("faild to get trip in the service" + ex.Message);
                throw ex;
            }
        
        }

        //עדין אין בדיקות תקינות
        public async Task<bool> UpdateTripAsync(TripDTO tripDTO)
        {
            try
            {
                if (tripDTO.Date > DateTime.Now && tripDTO.Date >= DateTime.Now.AddMonths(3)
                    && tripDTO.LongOfTrip >= 3 && tripDTO.LongOfTrip <= 1200
                    && tripDTO.NumEmptyPlace >= 0
                    && tripDTO.Price > 0 && tripDTO.Price <= 9000)
                {
                    var mapTrip = mapper.Map<Dal.Trip>(tripDTO);
                    var answer = await tripRepository.UpdateAsync(mapTrip);
                    return answer;
                }
                return false;
            }
            catch (Exception ex)
            {
                logger.LogError("faild to update product in the service" + ex.Message);
                //TODO: handele exception
                throw ex;
            }
        }
    }
}
