using AgriConnect.FarmerService.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.FarmerService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MarketplaceController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public MarketplaceController(
            ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetCropListings()
        {
            var crops = await (
                from crop in dbContext.CropListings
                join farmer in dbContext.Farmers
                on crop.FarmerId equals farmer.FarmerId
                select new
                {
                    crop.CropListingId,
                    crop.CropName,
                    crop.Quantity,
                    crop.Price,
                    crop.Location,
                    farmer.FullName,
                    farmer.PhoneNumber
                }
            ).ToListAsync();

            return Ok(crops);
        }
    }
}