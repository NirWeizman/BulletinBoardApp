using BulletinBoardAPI.Models;
using System.Text.Json;

namespace BulletinBoardAPI.Repositories
{
    public class AdRepository : IAdRepository
    {
        private readonly string _dataFilePath;
        private readonly ILogger<AdRepository> _logger;

        public AdRepository(IConfiguration configuration, ILogger<AdRepository> logger)
        {
            _dataFilePath = configuration.GetValue<string>("DataFilePath") ?? "Data/ads.json";
            _logger = logger;

            // Ensure the data directory exists
            var directory = Path.GetDirectoryName(_dataFilePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }

        public async Task<IEnumerable<Ad>> GetAllAsync()
        {
            try
            {
                var ads = await LoadAdsFromFileAsync();
                return ads.Where(a => a.IsActive).OrderByDescending(a => a.CreatedDate);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading ads from file");
                return new List<Ad>();
            }
        }

        public async Task<Ad?> GetByIdAsync(int id)
        {
            try
            {
                var ads = await LoadAdsFromFileAsync();
                return ads.FirstOrDefault(a => a.Id == id && a.IsActive);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting ad by id {Id}", id);
                return null;
            }
        }

        public async Task<Ad> CreateAsync(Ad ad)
        {
            try
            {
                var ads = (await LoadAdsFromFileAsync()).ToList();

                // Generate new ID
                ad.Id = ads.Count > 0 ? ads.Max(a => a.Id) + 1 : 1;
                ad.CreatedDate = DateTime.UtcNow;
                ad.UpdatedDate = DateTime.UtcNow;
                ad.IsActive = true;

                ads.Add(ad);
                await SaveAdsToFileAsync(ads);

                return ad;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating ad");
                throw;
            }
        }

        public async Task<Ad?> UpdateAsync(int id, Ad ad)
        {
            try
            {
                var ads = (await LoadAdsFromFileAsync()).ToList();
                var existingAd = ads.FirstOrDefault(a => a.Id == id && a.IsActive);

                if (existingAd == null)
                    return null;

                // Update properties
                existingAd.Title = ad.Title;
                existingAd.Description = ad.Description;
                existingAd.Category = ad.Category;
                existingAd.Price = ad.Price;
                existingAd.ContactEmail = ad.ContactEmail;
                existingAd.ContactPhone = ad.ContactPhone;
                existingAd.Location = ad.Location;
                existingAd.UpdatedDate = DateTime.UtcNow;

                await SaveAdsToFileAsync(ads);
                return existingAd;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating ad {Id}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var ads = (await LoadAdsFromFileAsync()).ToList();
                var ad = ads.FirstOrDefault(a => a.Id == id && a.IsActive);

                if (ad == null)
                    return false;

                // Soft delete
                ad.IsActive = false;
                ad.UpdatedDate = DateTime.UtcNow;

                await SaveAdsToFileAsync(ads);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting ad {Id}", id);
                return false;
            }
        }

        public async Task<IEnumerable<Ad>> SearchAsync(string searchTerm, string? category = null)
        {
            try
            {
                var ads = await GetAllAsync();

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    searchTerm = searchTerm.ToLower();
                    ads = ads.Where(a =>
                        a.Title.ToLower().Contains(searchTerm) ||
                        a.Description.ToLower().Contains(searchTerm) ||
                        a.Location?.ToLower().Contains(searchTerm) == true
                    );
                }

                if (!string.IsNullOrEmpty(category))
                {
                    ads = ads.Where(a => a.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
                }

                return ads;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching ads");
                return new List<Ad>();
            }
        }

        private async Task<IEnumerable<Ad>> LoadAdsFromFileAsync()
        {
            if (!File.Exists(_dataFilePath))
            {
                return new List<Ad>();
            }

            var json = await File.ReadAllTextAsync(_dataFilePath);
            if (string.IsNullOrEmpty(json))
            {
                return new List<Ad>();
            }

            var ads = JsonSerializer.Deserialize<List<Ad>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return ads ?? new List<Ad>();
        }

        private async Task SaveAdsToFileAsync(IEnumerable<Ad> ads)
        {
            var json = JsonSerializer.Serialize(ads, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            await File.WriteAllTextAsync(_dataFilePath, json);
        }
    }
}
