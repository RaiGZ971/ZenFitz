using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using ZenFitz.Models;

namespace ZenFitz.Data
{
    public class ZenFitzDbContext : DbContext
    {
        public ZenFitzDbContext(DbContextOptions<ZenFitzDbContext> options)
            : base(options)
        {
        }

        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<WorkoutLog> WorkoutLogs { get; set; }
        public DbSet<FitnessGoal> FitnessGoals { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.ConfigureWarnings(w => 
                w.Ignore(RelationalEventId.PendingModelChangesWarning));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure UserProfile
            modelBuilder.Entity<UserProfile>()
                .HasKey(u => u.Id);
            
            modelBuilder.Entity<UserProfile>()
                .Property(u => u.Name)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<UserProfile>()
                .HasMany(u => u.WorkoutLogs)
                .WithOne(w => w.User)
                .HasForeignKey(w => w.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserProfile>()
                .HasMany(u => u.FitnessGoals)
                .WithOne(g => g.User)
                .HasForeignKey(g => g.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure WorkoutLog
            modelBuilder.Entity<WorkoutLog>()
                .HasKey(w => w.Id);
            
            modelBuilder.Entity<WorkoutLog>()
                .Property(w => w.ExerciseName)
                .IsRequired()
                .HasMaxLength(100);
            
            modelBuilder.Entity<WorkoutLog>()
                .Property(w => w.Notes)
                .HasMaxLength(500);

            modelBuilder.Entity<WorkoutLog>()
                .HasOne(w => w.User)
                .WithMany(u => u.WorkoutLogs)
                .HasForeignKey(w => w.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure FitnessGoal
            modelBuilder.Entity<FitnessGoal>()
                .HasKey(g => g.Id);
            
            modelBuilder.Entity<FitnessGoal>()
                .Property(g => g.GoalName)
                .IsRequired()
                .HasMaxLength(200);
            
            modelBuilder.Entity<FitnessGoal>()
                .Property(g => g.Description)
                .HasMaxLength(500);
            
            modelBuilder.Entity<FitnessGoal>()
                .Property(g => g.Category)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<FitnessGoal>()
                .HasOne(g => g.User)
                .WithMany(u => u.FitnessGoals)
                .HasForeignKey(g => g.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
