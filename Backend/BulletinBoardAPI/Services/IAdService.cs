using BulletinBoardAPI.Models;

namespace BulletinBoardAPI.Services
{
    public interface IAdService
    {
        Task<IEnumerable<Ad>> GetAllAdsAsync();
        Task<Ad?> GetAdByIdAsync(int id);
        Task<Ad> CreateAdAsync(Ad ad);
        Task<Ad?> UpdateAdAsync(int id, Ad ad);
        Task<bool> DeleteAdAsync(int id);
        Task<IEnumerable<Ad>> SearchAdsAsync(string searchTerm, string? category = null);
        Task<IEnumerable<string>> GetCategoriesAsync();
    }
}
