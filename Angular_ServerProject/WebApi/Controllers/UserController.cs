using DTO.Classes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        readonly BLL.Intefaces.IUsers userService;

        public UserController(BLL.Intefaces.IUsers userService)
        {
            this.userService = userService;
        }

        [HttpGet]

        public async Task<List<UserDTO>> GetAllUsers()
        {
            try
            {
                return await userService.GetAllUsersAsync();
            }
            catch (Exception ex)
            {
                return new List<UserDTO>();
            }
        }

        [HttpGet]
        [Route("/byMailAndPassword")]

        public async Task<UserDTO> GetByEmailAndPassword(string email, string password)
        {
            try
            {
                return await userService.GetUserByMailAndPassword(email, password);
            }
            catch (Exception ex)
            {
                return new UserDTO();
            }
        }

        [HttpPost]

        public async Task<int> AddUser(UserDTO user)
        {
            try
            {
                return await userService.AddNewUserAsync(user);
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        [HttpPut]

        public async Task<bool> UpdateUser(UserDTO user)
        {
            try
            {
                return await userService.UpdateUserAsync(user);
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        [HttpDelete]
        public async Task<bool> DeleteUser(int id)
        {
            try
            {
                return await userService.DeleteUserAsync(id);
            }
            catch (Exception ex) 
            { 
                return false;
            }
        }

        [HttpGet]
        [Route("/AllTrip")]
        public async Task<List<TripDTO>> GetAllTripToUser(int id)
        {
            try
            {
                return await userService.GetAllTrips(id);
            }
            catch (Exception ex)
            {
                return new List<TripDTO>();
            }
        }
    }
}
