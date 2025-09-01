using BulletinBoardAPI.Models;
using BulletinBoardAPI.Repositories;

namespace BulletinBoardAPI.Services
{
    public class AdService : IAdService
    {
        private readonly IAdRepository _adRepository;
        private readonly ILogger<AdService> _logger;

        public AdService(IAdRepository adRepository, ILogger<AdService> logger)
        {
            _adRepository = adRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<Ad>> GetAllAdsAsync()
        {
            _logger.LogInformation("Getting all ads");
            return await _adRepository.GetAllAsync();
        }

        public async Task<Ad?> GetAdByIdAsync(int id)
        {
            _logger.LogInformation("Getting ad by id: {Id}", id);

            if (id <= 0)
            {
                _logger.LogWarning("Invalid ad id: {Id}", id);
                return null;
            }

            return await _adRepository.GetByIdAsync(id);
        }

        public async Task<Ad> CreateAdAsync(Ad ad)
        {
            _logger.LogInformation("Creating new ad with title: {Title}", ad.Title);

            if (ad == null)
            {
                throw new ArgumentNullException(nameof(ad));
            }

            // Validate required fields
            if (string.IsNullOrWhiteSpace(ad.Title))
            {
                throw new ArgumentException("Title is required", nameof(ad));
            }

            if (string.IsNullOrWhiteSpace(ad.Description))
            {
                throw new ArgumentException("Description is required", nameof(ad));
            }

            if (string.IsNullOrWhiteSpace(ad.Category))
            {
                throw new ArgumentException("Category is required", nameof(ad));
            }

            if (string.IsNullOrWhiteSpace(ad.ContactEmail))
            {
                throw new ArgumentException("Contact email is required", nameof(ad));
            }

            if (ad.Price < 0)
            {
                throw new ArgumentException("Price cannot be negative", nameof(ad));
            }

            return await _adRepository.CreateAsync(ad);
        }

        public async Task<Ad?> UpdateAdAsync(int id, Ad ad)
        {
            _logger.LogInformation("Updating ad with id: {Id}", id);

            if (id <= 0)
            {
                _logger.LogWarning("Invalid ad id: {Id}", id);
                return null;
            }

            if (ad == null)
            {
                throw new ArgumentNullException(nameof(ad));
            }

            // Validate required fields
            if (string.IsNullOrWhiteSpace(ad.Title))
            {
                throw new ArgumentException("Title is required", nameof(ad));
            }

            if (string.IsNullOrWhiteSpace(ad.Description))
            {
                throw new ArgumentException("Description is required", nameof(ad));
            }

            if (string.IsNullOrWhiteSpace(ad.Category))
            {
                throw new ArgumentException("Category is required", nameof(ad));
            }

            if (string.IsNullOrWhiteSpace(ad.ContactEmail))
            {
                throw new ArgumentException("Contact email is required", nameof(ad));
            }

            if (ad.Price < 0)
            {
                throw new ArgumentException("Price cannot be negative", nameof(ad));
            }

            return await _adRepository.UpdateAsync(id, ad);
        }

        public async Task<bool> DeleteAdAsync(int id)
        {
            _logger.LogInformation("Deleting ad with id: {Id}", id);

            if (id <= 0)
            {
                _logger.LogWarning("Invalid ad id: {Id}", id);
                return false;
            }

            return await _adRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<Ad>> SearchAdsAsync(string searchTerm, string? category = null)
        {
            _logger.LogInformation("Searching ads with term: {SearchTerm}, category: {Category}", searchTerm, category);

            if (string.IsNullOrWhiteSpace(searchTerm) && string.IsNullOrWhiteSpace(category))
            {
                return await GetAllAdsAsync();
            }

            return await _adRepository.SearchAsync(searchTerm, category);
        }

        public async Task<IEnumerable<string>> GetCategoriesAsync()
        {
            _logger.LogInformation("Getting all categories");

            var ads = await _adRepository.GetAllAsync();
            return ads.Select(a => a.Category)
                     .Distinct()
                     .OrderBy(c => c)
                     .ToList();
        }
    }
}
