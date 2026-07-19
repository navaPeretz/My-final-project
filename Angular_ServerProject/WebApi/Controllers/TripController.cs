using Dal.Interface;
using DTO.Classes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TripController : ControllerBase
    {
        readonly BLL.Intefaces.ITrip tripService;
        readonly BLL.Intefaces.IInvention inventionService;
        readonly BLL.Intefaces.ITypeTrips typeTripService;

        private ILogger<string> logger;
        public TripController(BLL.Intefaces.ITrip tripService, ILogger<string> logger, BLL.Intefaces.ITypeTrips typeTrip, BLL.Intefaces.IInvention inventionService)
        {
            this.tripService = tripService;
            this.inventionService = inventionService;
            this.typeTripService = typeTrip;
            this.logger = logger;
        }


        [HttpGet]

        public async Task<List<TripDTO>> GetAllTrips()
        {
            try
            {
                return await tripService.GetAllTripAsync();
            }
            catch (Exception ex)
            {
                logger.LogError("faild in api to add product" + ex.Message);
                return new List<TripDTO>(); 
            }
        }

        [HttpGet]
        [Route("/byId")]
        public async Task<TripDTO> GetById(int id) {
            try
            {
                return await tripService.GetTripByIdAsync(id);
            }
            catch (Exception ex)
            {
                logger.LogError("faild in api to add product" + ex.Message);
                return new TripDTO();
            }
        }

        [HttpGet]
        [Route("/InventionToTrip")]
        public async Task<List<InventionDTO>> GetInventionToTripById(int id)
        {
            try
            {
                return await inventionService.GetAllToTrip(id);
            }
            catch (Exception ex)
            {
                logger.LogError("faild in api to add product" + ex.Message);
                return new List<InventionDTO>();
            }
        }
        [HttpPost]
        [Route("/NewTrip")]
        public async Task<int> AddNewTrip(TripDTO newTrip)
        {
            try
            {
                return await tripService.AddNewTripAsync(newTrip);
            }
            catch (Exception ex)
            {
                logger.LogError("faild in api to add trip" + ex.Message);
                return -1;
            }
        }

        [HttpPost]
        [Route("/NewInvention")]
        public async Task<int> AddNewInven(InventionDTO newInve)
        {
            try
            {
                return await inventionService.AddAsync(newInve);
            }
            catch (Exception ex)
            {
                logger.LogError("faild in api to add trip" + ex.Message);
                return -1;
            }
        }

        [HttpPut]
        [Route("/changeTrip")]
        public async Task<bool> UpdateTrip(TripDTO newTrip)
        {
            try
            {
                return await tripService.UpdateTripAsync(newTrip);
            }
            catch (Exception ex)
            {
                logger.LogError("faild in api to add trip" + ex.Message);
                return false;
            }
        }

        [HttpDelete]
        [Route("/removeInvention")]
        public async Task<bool> RemoveInvention(int idInvention)
        {
            try
            {
                return await inventionService.DeleteAsync(idInvention);
            }
            catch (Exception ex)
            {
                logger.LogError("faild in api to add trip" + ex.Message);
                return false;
            }
        }

        //הוספת סוג טיול
        [HttpPost]
        public async Task<int> AddTripType(TypeTripDTO newTripType)
        {
            try
            {
                return await typeTripService.AddNewTypeTripAsync(newTripType);
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        [HttpGet]
        [Route ("AllTypeTrip")]
        public async Task<List<TypeTripDTO>> GetAllTypeTrip()
        {
            try
            {
                return await typeTripService.GetAllTypeTripAsync();
            }
            catch (Exception ex)
            {
                return new List<TypeTripDTO>();
            }
        }
    }
}
