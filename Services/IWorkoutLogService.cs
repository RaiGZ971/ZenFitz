using ZenFitz.Models;

namespace ZenFitz.Services
{
    public interface IWorkoutLogService
    {
        Task<WorkoutLog?> GetWorkoutAsync(int id);
        Task<IEnumerable<WorkoutLog>> GetAllWorkoutsAsync();
        Task<IEnumerable<WorkoutLog>> GetWorkoutsByDateAsync(DateTime date);
        Task CreateWorkoutAsync(WorkoutLog workout);
        Task UpdateWorkoutAsync(WorkoutLog workout);
        Task DeleteWorkoutAsync(int id);
        Task<double> GetTotalWorkoutHoursAsync();
    }
}
