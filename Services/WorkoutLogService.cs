using ZenFitz.Data.Repositories;
using ZenFitz.Models;

namespace ZenFitz.Services
{
    public class WorkoutLogService : IWorkoutLogService
    {
        private readonly IRepository<WorkoutLog> _repository;

        public WorkoutLogService(IRepository<WorkoutLog> repository)
        {
            _repository = repository;
        }

        public async Task<WorkoutLog?> GetWorkoutAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<WorkoutLog>> GetAllWorkoutsAsync()
        {
            var workouts = await _repository.GetAllAsync();
            return workouts.OrderByDescending(w => w.DateCompleted);
        }

        public async Task<IEnumerable<WorkoutLog>> GetWorkoutsByDateAsync(DateTime date)
        {
            var allWorkouts = await _repository.GetAllAsync();
            return allWorkouts
                .Where(w => w.DateCompleted.Date == date.Date)
                .OrderByDescending(w => w.DateCompleted);
        }

        public async Task CreateWorkoutAsync(WorkoutLog workout)
        {
            workout.DateCompleted = DateTime.UtcNow;
            await _repository.AddAsync(workout);
        }

        public async Task UpdateWorkoutAsync(WorkoutLog workout)
        {
            await _repository.UpdateAsync(workout);
        }

        public async Task DeleteWorkoutAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<double> GetTotalWorkoutHoursAsync()
        {
            var workouts = await _repository.GetAllAsync();
            return workouts.Sum(w => w.DurationMinutes / 60.0);
        }
    }
}
