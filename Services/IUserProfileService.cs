using ZenFitz.Models;

namespace ZenFitz.Services
{
    public interface IUserProfileService
    {
        Task<UserProfile?> GetUserProfileAsync(int id);
        Task<IEnumerable<UserProfile>> GetAllUserProfilesAsync();
        Task CreateUserProfileAsync(UserProfile userProfile);
        Task UpdateUserProfileAsync(UserProfile userProfile);
        Task DeleteUserProfileAsync(int id);
        Task AddExperienceAsync(int userId, int experience);
    }
}
