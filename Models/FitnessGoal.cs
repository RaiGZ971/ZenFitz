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
    }
}
