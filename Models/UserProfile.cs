namespace ZenFitz.Models
{
    public class UserProfile
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Level { get; set; }
        public int CurrentExp { get; set; }
        public int ExpToNextLevel { get; set; }
        public double TotalWorkoutHours { get; set; }
        public int TotalWorkouts { get; set; }
        public int CurrentStreak { get; set; }
        public DateTime CreatedDate { get; set; }

        // Navigation properties
        public ICollection<WorkoutLog> WorkoutLogs { get; set; } = new List<WorkoutLog>();
        public ICollection<FitnessGoal> FitnessGoals { get; set; } = new List<FitnessGoal>();
    }
}
