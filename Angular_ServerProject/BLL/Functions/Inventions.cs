using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using BLL.Intefaces;
using Dal.Repositories;
using DTO.Classes;
using Microsoft.Extensions.Logging;

namespace BLL.Functions
{
    internal class Inventions : IInvention
    {
        private readonly Dal.Interface.IInvention inventionRepository;
        private readonly IMapper mapper;
        private readonly ILogger<string> logger;
        private readonly BLL.Intefaces.ITrip tripBll;

        public Inventions(Dal.Interface.IInvention inventionRepository, IMapper mapper, ILogger<string> logger, BLL.Intefaces.ITrip tripBll)
        {
            this.inventionRepository = inventionRepository;
            this.mapper = mapper;
            this.logger = logger;
            this.tripBll = tripBll;
        }
        public async Task<int> AddAsync(InventionDTO dto)
        {
            try
            {
                int answer = -1;
                var trip = await tripBll.GetTripByIdAsync(dto.IdTrip);
                if (trip.Date > DateTime.Now && dto.NumPlace > 0 && trip.NumEmptyPlace >= dto.NumPlace)
                {
                    dto.DateInvent = DateTime.Now.Date;
                    dto.HourInvent = DateTime.Now.TimeOfDay;
                    var mapInvention = mapper.Map<Dal.Invention>(dto);
                    answer = await inventionRepository.AddAsync(mapInvention);
                    var trip1 = await tripBll.GetTripByIdAsync(dto.IdTrip);
                    trip1.NumEmptyPlace = trip1.NumEmptyPlace - dto.NumPlace;
                    var res = await tripBll.UpdateTripAsync(trip1);
                }

                return answer;
            }
            catch (Exception ex)
            {
                logger.LogError("faild to add trip of in the service" + ex.Message);
                throw ex;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var inven = await inventionRepository.GetByIdAsync(id);
                if(inven.Id == 0)
                {
                    return false;
                }
                if (inven.IdTripNavigation.Date > DateTime.Now)
                {
                    await inventionRepository.DeleteAsync(id);
                    var trip = await tripBll.GetTripByIdAsync(inven.IdTripNavigation.Id);
                    trip.NumEmptyPlace = trip.NumEmptyPlace + inven.NumPlace;
                    await tripBll.UpdateTripAsync(trip);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                logger.LogError("faild to delete product in the service" + ex.Message);
                throw ex;
            }
        }

        public async Task<List<InventionDTO>> GetAllToTrip(int id)
        {
            try
            {
                return await tripBll.GetAllInventionAsync(id);
            }
            catch (Exception ex)
            {
                logger.LogError("faild to get all trips in the service" + ex.Message);
                //TODO: handele exception
                throw ex;
            }
        }
    }
}
