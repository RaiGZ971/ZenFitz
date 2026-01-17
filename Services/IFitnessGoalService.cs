using ZenFitz.Models;

namespace ZenFitz.Services
{
    public interface IFitnessGoalService
    {
        Task<FitnessGoal?> GetGoalAsync(int id);
        Task<IEnumerable<FitnessGoal>> GetAllGoalsAsync();
        Task<IEnumerable<FitnessGoal>> GetGoalsByCategoryAsync(string category);
        Task<IEnumerable<FitnessGoal>> GetActiveGoalsAsync();
        Task CreateGoalAsync(FitnessGoal goal);
        Task UpdateGoalAsync(FitnessGoal goal);
        Task DeleteGoalAsync(int id);
        Task UpdateProgressAsync(int goalId, int progress);
        Task CompleteGoalAsync(int goalId);
    }
}
