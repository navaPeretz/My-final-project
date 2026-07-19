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
    public class TypeTrip : ITypeTrips
    {
        private readonly Dal.Interface.ITypeTrip typeTripRepository;
        private readonly IMapper mapper;
        private readonly ILogger<string> logger;
        public TypeTrip(Dal.Interface.ITypeTrip typeTripRepository, IMapper mapper, ILogger<string> logger)
        {
            this.typeTripRepository = typeTripRepository;
            this.mapper = mapper;
            this.logger = logger;
        }
    
       

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                return await typeTripRepository.DeleteAsync(id);
            }
            catch (Exception ex)
            {
                logger.LogError("faild to delete product in the service" + ex.Message);
                return false;
            }
        }

        public async Task<List<TypeTripDTO>> GetAllTypeTripAsync()
        {
            try
            {
                var answer = await typeTripRepository.GetAllAsync();
                return mapper.Map<List<TypeTripDTO>>(answer);
            }
            catch (Exception ex)
            {
                logger.LogError("faild to get all products in the service" + ex.Message);
                throw ex;
            }
        }

        public async Task<int> AddNewTypeTripAsync(TypeTripDTO typeTrip)
        {
            try
            {
                var allType = await typeTripRepository.GetAllAsync();
                foreach (var tTrip in allType)
                {
                    if (tTrip.NameType.Equals(typeTrip.NameType))
                    {
                        return -1;
                    }
                }
                var mapTypeTrip = mapper.Map<Dal.TypeTrip>(typeTrip);
                return await typeTripRepository.AddAsync(mapTypeTrip);
            }
            catch (Exception ex)
            {
                logger.LogError("faild to add type of in the service" + ex.Message);
                throw ex;
            }
        }
    }
}
