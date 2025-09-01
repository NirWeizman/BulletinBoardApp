using Microsoft.AspNetCore.Mvc;
using BulletinBoardAPI.Models;
using BulletinBoardAPI.Services;

namespace BulletinBoardAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdsController : ControllerBase
    {
        private readonly IAdService _adService;
        private readonly ILogger<AdsController> _logger;

        public AdsController(IAdService adService, ILogger<AdsController> logger)
        {
            _adService = adService;
            _logger = logger;
        }

        /// <summary>
        /// Get all ads
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Ad>>> GetAds()
        {
            try
            {
                var ads = await _adService.GetAllAdsAsync();
                return Ok(ads);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all ads");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get ad by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Ad>> GetAd(int id)
        {
            try
            {
                var ad = await _adService.GetAdByIdAsync(id);

                if (ad == null)
                {
                    return NotFound($"Ad with id {id} not found");
                }

                return Ok(ad);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting ad with id {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Create a new ad
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<Ad>> CreateAd([FromBody] Ad ad)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var createdAd = await _adService.CreateAdAsync(ad);
                return CreatedAtAction(nameof(GetAd), new { id = createdAd.Id }, createdAd);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid data provided for ad creation");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating ad");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Update an existing ad
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<Ad>> UpdateAd(int id, [FromBody] Ad ad)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var updatedAd = await _adService.UpdateAdAsync(id, ad);

                if (updatedAd == null)
                {
                    return NotFound($"Ad with id {id} not found");
                }

                return Ok(updatedAd);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid data provided for ad update");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating ad with id {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Delete an ad
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAd(int id)
        {
            try
            {
                var result = await _adService.DeleteAdAsync(id);

                if (!result)
                {
                    return NotFound($"Ad with id {id} not found");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting ad with id {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Search ads
        /// </summary>
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Ad>>> SearchAds([FromQuery] string? searchTerm, [FromQuery] string? category)
        {
            try
            {
                var ads = await _adService.SearchAdsAsync(searchTerm ?? "", category);
                return Ok(ads);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching ads");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get all categories
        /// </summary>
        [HttpGet("categories")]
        public async Task<ActionResult<IEnumerable<string>>> GetCategories()
        {
            try
            {
                var categories = await _adService.GetCategoriesAsync();
                return Ok(categories);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting categories");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
