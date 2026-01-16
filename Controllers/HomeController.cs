using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ZenFitz.Models;

namespace ZenFitz.Controllers
{
    public class HomeController : Controller
    {

        public IActionResult Index()
        {
            return RedirectToAction("Dashboard");
        }

        public IActionResult Dashboard()
        {
            // Mock user profile
            var userProfile = new UserProfile
            {
                Id = 1,
                Name = "Gian Ramilo",
                Level = 5,
                CurrentExp = 7500,
                ExpToNextLevel = 10000,
                TotalWorkoutHours = 42.5,
                TotalWorkouts = 23,
                CurrentStreak = 12,
                CreatedDate = DateTime.Now.AddMonths(-2)
            };

            return View(userProfile);
        }

        public IActionResult Workouts()
        {
            // Mock workout logs
            var workouts = new List<WorkoutLog>
            {
                new WorkoutLog
                {
                    Id = 1,
                    ExerciseName = "Bench Press",
                    Sets = 4,
                    Reps = 8,
                    Weight = 100,
                    DateCompleted = DateTime.Now.AddDays(-1),
                    DurationMinutes = 45,
                    Notes = "New personal record!"
                },
                new WorkoutLog
                {
                    Id = 2,
                    ExerciseName = "Squats",
                    Sets = 3,
                    Reps = 10,
                    Weight = 120,
                    DateCompleted = DateTime.Now.AddDays(-2),
                    DurationMinutes = 35,
                    Notes = "Good form today"
                },
                new WorkoutLog
                {
                    Id = 3,
                    ExerciseName = "Deadlift",
                    Sets = 3,
                    Reps = 5,
                    Weight = 140,
                    DateCompleted = DateTime.Now.AddDays(-3),
                    DurationMinutes = 40,
                    Notes = "Feel the power"
                }
            };

            return View(workouts);
        }

        public IActionResult Goals()
        {
            // Mock fitness goals
            var goals = new List<FitnessGoal>
            {
                new FitnessGoal
                {
                    Id = 1,
                    GoalName = "Reach 120kg Squat",
                    Description = "Increase squat strength to 120kg",
                    TargetValue = 120,
                    CurrentProgress = 105,
                    Category = "Strength",
                    TargetDate = DateTime.Now.AddMonths(3),
                    IsCompleted = false
                },
                new FitnessGoal
                {
                    Id = 2,
                    GoalName = "100 Total Workouts",
                    Description = "Complete 100 workout sessions",
                    TargetValue = 100,
                    CurrentProgress = 23,
                    Category = "Volume",
                    TargetDate = DateTime.Now.AddMonths(6),
                    IsCompleted = false
                },
                new FitnessGoal
                {
                    Id = 3,
                    GoalName = "30-Day Streak",
                    Description = "Maintain 30 consecutive days of workouts",
                    TargetValue = 30,
                    CurrentProgress = 12,
                    Category = "Consistency",
                    TargetDate = DateTime.Now.AddMonths(1),
                    IsCompleted = false
                }
            };

            return View(goals);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
