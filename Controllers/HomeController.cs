using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ZenFitz.Models;
using ZenFitz.Services;

namespace ZenFitz.Controllers
{
    public class HomeController : Controller
    {
        private readonly IUserProfileService _userProfileService;
        private readonly IWorkoutLogService _workoutLogService;
        private readonly IFitnessGoalService _fitnessGoalService;

        public HomeController(
            IUserProfileService userProfileService,
            IWorkoutLogService workoutLogService,
            IFitnessGoalService fitnessGoalService)
        {
            _userProfileService = userProfileService;
            _workoutLogService = workoutLogService;
            _fitnessGoalService = fitnessGoalService;
        }

        public IActionResult Index()
        {
            return RedirectToAction("Dashboard");
        }

        public async Task<IActionResult> Dashboard()
        {
            // Get the current user profile (assuming UserId = 1 for now)
            var userProfile = await _userProfileService.GetUserProfileAsync(1);
            
            if (userProfile == null)
            {
                // Return default if not found
                userProfile = new UserProfile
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
            }

            return View(userProfile);
        }

        public async Task<IActionResult> Workouts()
        {
            // Get all workouts (in real app, you'd filter by user)
            var workouts = await _workoutLogService.GetAllWorkoutsAsync();
            return View(workouts.ToList());
        }

        public async Task<IActionResult> Goals()
        {
            // Get all goals (in real app, you'd filter by user)
            var goals = await _fitnessGoalService.GetAllGoalsAsync();
            return View(goals.ToList());
        }

        [HttpPost]
        public async Task<IActionResult> AddGoal(FitnessGoal goal)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            goal.UserId = 1; // Current user ID
            await _fitnessGoalService.CreateGoalAsync(goal);
            return RedirectToAction("Goals");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateGoal(int id, FitnessGoal goal)
        {
            if (id != goal.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _fitnessGoalService.UpdateGoalAsync(goal);
            return RedirectToAction("Goals");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteGoal(int id)
        {
            await _fitnessGoalService.DeleteGoalAsync(id);
            return RedirectToAction("Goals");
        }

        [HttpPost]
        public async Task<IActionResult> MarkGoalComplete(int id)
        {
            await _fitnessGoalService.CompleteGoalAsync(id);
            return RedirectToAction("Goals");
        }

        [HttpPost]
        public async Task<IActionResult> AddWorkout(WorkoutLog workout)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            workout.UserId = 1; // Current user ID
            await _workoutLogService.CreateWorkoutAsync(workout);
            return RedirectToAction("Workouts");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteWorkout(int id)
        {
            await _workoutLogService.DeleteWorkoutAsync(id);
            return RedirectToAction("Workouts");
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
