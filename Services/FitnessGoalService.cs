using ZenFitz.Data.Repositories;
using ZenFitz.Models;

namespace ZenFitz.Services
{
    public class FitnessGoalService : IFitnessGoalService
    {
        private readonly IRepository<FitnessGoal> _repository;

        public FitnessGoalService(IRepository<FitnessGoal> repository)
        {
            _repository = repository;
        }

        public async Task<FitnessGoal?> GetGoalAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<FitnessGoal>> GetAllGoalsAsync()
        {
            var goals = await _repository.GetAllAsync();
            return goals.OrderBy(g => g.IsCompleted).ThenBy(g => g.TargetDate);
        }

        public async Task<IEnumerable<FitnessGoal>> GetGoalsByCategoryAsync(string category)
        {
            var goals = await _repository.GetAllAsync();
            return goals
                .Where(g => g.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
                .OrderBy(g => g.IsCompleted)
                .ThenBy(g => g.TargetDate);
        }

        public async Task<IEnumerable<FitnessGoal>> GetActiveGoalsAsync()
        {
            var goals = await _repository.GetAllAsync();
            return goals
                .Where(g => !g.IsCompleted)
                .OrderBy(g => g.TargetDate);
        }

        public async Task CreateGoalAsync(FitnessGoal goal)
        {
            goal.CurrentProgress = 0;
            goal.IsCompleted = false;
            await _repository.AddAsync(goal);
        }

        public async Task UpdateGoalAsync(FitnessGoal goal)
        {
            await _repository.UpdateAsync(goal);
        }

        public async Task DeleteGoalAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task UpdateProgressAsync(int goalId, int progress)
        {
            var goal = await _repository.GetByIdAsync(goalId);
            if (goal != null)
            {
                goal.CurrentProgress = progress;

                // Auto-complete if target reached
                if (goal.CurrentProgress >= goal.TargetValue)
                {
                    goal.IsCompleted = true;
                }

                await _repository.UpdateAsync(goal);
            }
        }

        public async Task CompleteGoalAsync(int goalId)
        {
            var goal = await _repository.GetByIdAsync(goalId);
            if (goal != null)
            {
                goal.IsCompleted = true;
                await _repository.UpdateAsync(goal);
            }
        }
    }
}
