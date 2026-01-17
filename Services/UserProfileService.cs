using ZenFitz.Data.Repositories;
using ZenFitz.Models;

namespace ZenFitz.Services
{
    public class UserProfileService : IUserProfileService
    {
        private readonly IRepository<UserProfile> _repository;

        public UserProfileService(IRepository<UserProfile> repository)
        {
            _repository = repository;
        }

        public async Task<UserProfile?> GetUserProfileAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<UserProfile>> GetAllUserProfilesAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task CreateUserProfileAsync(UserProfile userProfile)
        {
            userProfile.CreatedDate = DateTime.UtcNow;
            userProfile.Level = 1;
            userProfile.CurrentExp = 0;
            userProfile.ExpToNextLevel = 1000;
            userProfile.TotalWorkoutHours = 0;
            userProfile.TotalWorkouts = 0;
            userProfile.CurrentStreak = 0;

            await _repository.AddAsync(userProfile);
        }

        public async Task UpdateUserProfileAsync(UserProfile userProfile)
        {
            await _repository.UpdateAsync(userProfile);
        }

        public async Task DeleteUserProfileAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task AddExperienceAsync(int userId, int experience)
        {
            var user = await _repository.GetByIdAsync(userId);
            if (user != null)
            {
                user.CurrentExp += experience;

                // Level up logic
                while (user.CurrentExp >= user.ExpToNextLevel)
                {
                    user.CurrentExp -= user.ExpToNextLevel;
                    user.Level++;
                    user.ExpToNextLevel = (int)(user.ExpToNextLevel * 1.5); // 50% increase per level
                }

                await _repository.UpdateAsync(user);
            }
        }
    }
}
