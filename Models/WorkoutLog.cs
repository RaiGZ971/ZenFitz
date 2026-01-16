namespace ZenFitz.Models
{
    public class WorkoutLog
    {
        public int Id { get; set; }
        public string ExerciseName { get; set; }
        public int Sets { get; set; }
        public int Reps { get; set; }
        public double Weight { get; set; } // in kg
        public DateTime DateCompleted { get; set; }
        public int DurationMinutes { get; set; }
        public string Notes { get; set; }
    }
}
