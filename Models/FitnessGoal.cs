namespace ZenFitz.Models
{
    public class FitnessGoal
    {
        public int Id { get; set; }
        public string GoalName { get; set; }
        public string Description { get; set; }
        public int TargetValue { get; set; }
        public int CurrentProgress { get; set; }
        public string Category { get; set; } // STRENGTH, ENDURANCE, WEIGHT, etc.
        public DateTime TargetDate { get; set; }
        public bool IsCompleted { get; set; }

        // Foreign key
        public int UserId { get; set; }

        // Navigation property - nullable to prevent validation errors
        public UserProfile? User { get; set; }
    }
}
