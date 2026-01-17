using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ZenFitz.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserProfiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Level = table.Column<int>(type: "int", nullable: false),
                    CurrentExp = table.Column<int>(type: "int", nullable: false),
                    ExpToNextLevel = table.Column<int>(type: "int", nullable: false),
                    TotalWorkoutHours = table.Column<double>(type: "float", nullable: false),
                    TotalWorkouts = table.Column<int>(type: "int", nullable: false),
                    CurrentStreak = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserProfiles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FitnessGoals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GoalName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    TargetValue = table.Column<int>(type: "int", nullable: false),
                    CurrentProgress = table.Column<int>(type: "int", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TargetDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FitnessGoals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FitnessGoals_UserProfiles_UserId",
                        column: x => x.UserId,
                        principalTable: "UserProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WorkoutLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExerciseName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Sets = table.Column<int>(type: "int", nullable: false),
                    Reps = table.Column<int>(type: "int", nullable: false),
                    Weight = table.Column<double>(type: "float", nullable: false),
                    DateCompleted = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DurationMinutes = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkoutLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkoutLogs_UserProfiles_UserId",
                        column: x => x.UserId,
                        principalTable: "UserProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "UserProfiles",
                columns: new[] { "Id", "CreatedDate", "CurrentExp", "CurrentStreak", "ExpToNextLevel", "Level", "Name", "TotalWorkoutHours", "TotalWorkouts" },
                values: new object[] { 1, new DateTime(2025, 11, 17, 16, 5, 53, 426, DateTimeKind.Local).AddTicks(8508), 7500, 12, 10000, 5, "Gian Ramilo", 42.5, 23 });

            migrationBuilder.InsertData(
                table: "FitnessGoals",
                columns: new[] { "Id", "Category", "CurrentProgress", "Description", "GoalName", "IsCompleted", "TargetDate", "TargetValue", "UserId" },
                values: new object[,]
                {
                    { 1, "Strength", 105, "Increase squat strength to 120kg", "Reach 120kg Squat", false, new DateTime(2026, 4, 17, 16, 5, 53, 432, DateTimeKind.Local).AddTicks(7165), 120, 1 },
                    { 2, "Volume", 23, "Complete 100 workout sessions", "100 Total Workouts", false, new DateTime(2026, 7, 17, 16, 5, 53, 432, DateTimeKind.Local).AddTicks(8045), 100, 1 },
                    { 3, "Consistency", 12, "Maintain 30 consecutive days of workouts", "30-Day Streak", false, new DateTime(2026, 2, 17, 16, 5, 53, 432, DateTimeKind.Local).AddTicks(8054), 30, 1 }
                });

            migrationBuilder.InsertData(
                table: "WorkoutLogs",
                columns: new[] { "Id", "DateCompleted", "DurationMinutes", "ExerciseName", "Notes", "Reps", "Sets", "UserId", "Weight" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 16, 16, 5, 53, 432, DateTimeKind.Local).AddTicks(1044), 45, "Bench Press", "New personal record!", 8, 4, 1, 100.0 },
                    { 2, new DateTime(2026, 1, 15, 16, 5, 53, 432, DateTimeKind.Local).AddTicks(2895), 35, "Squats", "Good form today", 10, 3, 1, 120.0 },
                    { 3, new DateTime(2026, 1, 14, 16, 5, 53, 432, DateTimeKind.Local).AddTicks(2915), 40, "Deadlift", "Feel the power", 5, 3, 1, 140.0 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_FitnessGoals_UserId",
                table: "FitnessGoals",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkoutLogs_UserId",
                table: "WorkoutLogs",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FitnessGoals");

            migrationBuilder.DropTable(
                name: "WorkoutLogs");

            migrationBuilder.DropTable(
                name: "UserProfiles");
        }
    }
}
