using BulletinBoardAPI.Models;

namespace BulletinBoardAPI.Repositories
{
    public interface IAdRepository
    {
        Task<IEnumerable<Ad>> GetAllAsync();
        Task<Ad?> GetByIdAsync(int id);
        Task<Ad> CreateAsync(Ad ad);
        Task<Ad?> UpdateAsync(int id, Ad ad);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<Ad>> SearchAsync(string searchTerm, string? category = null);
    }
}
