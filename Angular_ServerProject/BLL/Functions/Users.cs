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
    internal class Users : IUsers
    {
        private readonly Dal.Interface.IUser userRepository;
        private readonly IMapper mapper;
        private readonly ILogger<string> logger;
        public Users(Dal.Interface.IUser userRepository, IMapper mapper, ILogger<string> logger)
        {
            this.userRepository = userRepository;
            this.mapper = mapper;
            this.logger = logger;
        }
        //עדיין לא עשיתי בדיקת תקינות
        public async Task<int> AddNewUserAsync(UserDTO user)
        {
            try
            {
                var mapUser = mapper.Map<Dal.User>(user);
                return await userRepository.AddAsync(mapUser);
            }
            catch (Exception ex)
            {
                logger.LogError("faild to add type of in the service" + ex.Message);
                throw ex;
            }
        }
        public async Task<List<TripDTO>> GetAllTrips(int idUser)
        {
            var user = (await userRepository.GetAllAsync()).Where(u => u.Id == idUser).ToList()[0];
            var allTrips = new List<TripDTO>();
            var userDal = mapper.Map<User>(user);
            var inve = userDal.Inventions;

            foreach (var invention in inve)
            {
                var trip = mapper.Map<TripDTO>(invention.IdTripNavigation);
                allTrips.Add(trip);
            }

            return allTrips;
        }
        public async Task<bool> DeleteUserAsync(int id)
        {
            try
            {
                var thisUser = (await userRepository.GetAllAsync()).Where(u => u.Id == id).ToList()[0];

                if(thisUser.Inventions.Count > 0)
                {
                    return false;
                }

                return await userRepository.DeleteAsync(id);
            }
            catch (Exception ex)
            {
                logger.LogError("faild to delete product in the service" + ex.Message);
                throw ex;
            }
        }

        

        public async Task<List<UserDTO>> GetAllUsersAsync()
        {
            try
            {
                var answer = await userRepository.GetAllAsync();
                return mapper.Map<List<UserDTO>>(answer);
            }
            catch (Exception ex)
            {
                logger.LogError("faild to get all products in the service" + ex.Message);
                throw ex;
            }
        }

        public async Task<UserDTO> GetUserByMailAndPassword(string mail, string password)
        {
            try
            {
                var answer = await userRepository.GetByEmailAndPasswordAsync(mail, password);
                return mapper.Map<UserDTO>(answer);
            }
            catch (Exception ex)
            {
                logger.LogError("faild to get user in the service" + ex.Message);
                throw ex;
            }
        }
        //בדיקות תקינות
        public async Task<bool> UpdateUserAsync(UserDTO user)
        {
            try
            {
                var mapUser = mapper.Map<User>(user);
                var answer = await userRepository.UpdateAsync(mapUser);
                return answer;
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
