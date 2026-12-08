using AgriConnect.FarmerService.Data;
using AgriConnect.FarmerService.Model.Entity;
using AgriConnect.FarmerService.Model.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.FarmerService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CropListingController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public CropListingController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpPost]
        public async Task<IActionResult> AddCropListing(
            AddCropListingDTO addCropListingDTO)
        {
            var farmer = await dbContext.Farmers
                .FindAsync(addCropListingDTO.FarmerId);

            if (farmer == null)
            {
                return NotFound("Farmer not found");
            }

            var cropListing = new CropListing()
            {
                FarmerId = addCropListingDTO.FarmerId,
                CropName = addCropListingDTO.CropName,
                Quantity = addCropListingDTO.Quantity,
                Price = addCropListingDTO.Price,
                Location = addCropListingDTO.Location
            };

            await dbContext.CropListings.AddAsync(cropListing);
            await dbContext.SaveChangesAsync();

            return Ok(cropListing);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCropListings()
        {
            var cropListings = await dbContext.CropListings
                .ToListAsync();

            return Ok(cropListings);
        }
    }
}