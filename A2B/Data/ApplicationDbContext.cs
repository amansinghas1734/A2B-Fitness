using Microsoft.EntityFrameworkCore;
using A2B.Models;
namespace A2B.Data
{
    public class A2BDbContext : DbContext
    {
        public A2BDbContext(DbContextOptions<A2BDbContext> options) : base(options) { }

        public virtual DbSet<Exercise> Exercises { get; set; }

        public virtual DbSet<Ideal> Ideals { get; set; }

        public virtual DbSet<Item> Items { get; set; }

        public virtual DbSet<Meal> Meals { get; set; }

        public virtual DbSet<Reciepe> Reciepes { get; set; }

        public virtual DbSet<TodaysDiet> TodaysDiets { get; set; }

        public virtual DbSet<TodaysWorkout> TodaysWorkouts { get; set; }

        public virtual DbSet<User> Users { get; set; }

        public virtual DbSet<WorkoutEntry> WorkoutEntries { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Exercise>(entity =>
            {
                entity.HasKey(e => new { e.Eid, e.Reps }).HasName("exercise_pkey");

                entity.ToTable("exercises");

                entity.Property(e => e.Eid)
                    .HasDefaultValueSql("nextval('exercise_eid_seq'::regclass)")
                    .HasColumnName("eid");
                entity.Property(e => e.Reps).HasColumnName("reps");
                entity.Property(e => e.CaloriesBurned).HasColumnName("calories_burned");
                entity.Property(e => e.Ename)
                    .HasMaxLength(50)
                    .HasColumnName("ename");
                entity.Property(e => e.Uid).HasColumnName("uid");
                entity.Property(e => e.MuscleGroup)
                    .HasMaxLength(50)
                    .HasColumnName("muscle_group");
            });

            modelBuilder.Entity<Ideal>(entity =>
            {
                entity.HasKey(e => e.Uid);

                entity.ToTable("ideals");

                entity.Property(e => e.Calories).HasColumnName("calories");
                entity.Property(e => e.Carbs).HasColumnName("carbs");
                entity.Property(e => e.Fiber).HasColumnName("fiber");
                entity.Property(e => e.Protein).HasColumnName("protein");
                entity.Property(e => e.SatFat).HasColumnName("sat_fat");
                entity.Property(e => e.Sugar).HasColumnName("sugar");
                entity.Property(e => e.Uid)
                    .ValueGeneratedNever()
                    .HasColumnName("uid");
                entity.Property(e => e.UnsatFat).HasColumnName("unsat_fat");
                entity.Property(e => e.Water).HasColumnName("water");

                entity.HasOne(d => d.UidNavigation).WithMany()
                    .HasForeignKey(d => d.Uid)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("ideals_uid_fkey");
            });

            modelBuilder.Entity<Item>(entity =>
            {
                entity.HasKey(e => e.Iid).HasName("items_pkey");

                entity.ToTable("items");

                entity.Property(e => e.Iid).HasColumnName("iid");
                entity.Property(e => e.Amount).HasColumnName("amount");
                entity.Property(e => e.Calories).HasColumnName("calories");
                entity.Property(e => e.Carbs).HasColumnName("carbs");
                entity.Property(e => e.Fiber).HasColumnName("fiber");
                entity.Property(e => e.Name)
                    .HasMaxLength(25)
                    .HasColumnName("name");
                entity.Property(e => e.Protein).HasColumnName("protein");
                entity.Property(e => e.SatFat).HasColumnName("sat_fat");
                entity.Property(e => e.Sugar).HasColumnName("sugar");
                entity.Property(e => e.Uid).HasColumnName("uid");
                entity.Property(e => e.UnsatFat).HasColumnName("unsat_fat");

                entity.HasOne(d => d.UidNavigation).WithMany(p => p.Items)
                    .HasForeignKey(d => d.Uid)
                    .HasConstraintName("items_uid_fkey");
            });

            modelBuilder.Entity<Meal>(entity =>
            {
                entity.HasKey(e => e.Mid).HasName("meals_pkey");

                entity.ToTable("meals");

                entity.Property(e => e.Mid).HasColumnName("mid");
                entity.Property(e => e.Amount).HasColumnName("amount");
                entity.Property(e => e.Calories).HasColumnName("calories");
                entity.Property(e => e.Carbs).HasColumnName("carbs");
                entity.Property(e => e.Fiber).HasColumnName("fiber");
                entity.Property(e => e.Mname)
                    .HasMaxLength(50)
                    .HasColumnName("mname");
                entity.Property(e => e.Protein).HasColumnName("protein");
                entity.Property(e => e.SatFat).HasColumnName("sat_fat");
                entity.Property(e => e.Sugar).HasColumnName("sugar");
                entity.Property(e => e.TDate).HasColumnName("tdate");
                entity.Property(e => e.Uid).HasColumnName("uid");
                entity.Property(e => e.UnsatFat).HasColumnName("unsat_fat");

                entity.HasOne(d => d.UidNavigation).WithMany(p => p.Meals)
                    .HasForeignKey(d => d.Uid)
                    .HasConstraintName("meals_uid_fkey");
            });

            modelBuilder.Entity<Reciepe>(entity =>
            {
                entity.HasKey(e => e.Rid).HasName("reciepes_pkey");

                entity.ToTable("reciepes");

                entity.Property(e => e.Rid).HasColumnName("rid");
                entity.Property(e => e.Amount).HasColumnName("amount");
                entity.Property(e => e.Calories).HasColumnName("calories");
                entity.Property(e => e.Carbs).HasColumnName("carbs");
                entity.Property(e => e.Fiber).HasColumnName("fiber");
                entity.Property(e => e.Name)
                    .HasMaxLength(25)
                    .HasColumnName("name");
                entity.Property(e => e.Protein).HasColumnName("protein");
                entity.Property(e => e.SatFat).HasColumnName("sat_fat");
                entity.Property(e => e.Sugar).HasColumnName("sugar");
                entity.Property(e => e.Uid).HasColumnName("uid");
                entity.Property(e => e.UnsatFat).HasColumnName("unsat_fat");

                entity.HasOne(d => d.UidNavigation).WithMany(p => p.Reciepes)
                    .HasForeignKey(d => d.Uid)
                    .HasConstraintName("reciepes_uid_fkey");
            });

            modelBuilder.Entity<TodaysDiet>(entity =>
            {
                entity.HasKey(e => e.TDate).HasName("todays_diet_pkey");

                entity.ToTable("todays_diet");

                entity.Property(e => e.TDate).HasColumnName("t_date");
                entity.Property(e => e.Calories).HasColumnName("calories");
                entity.Property(e => e.Carbs).HasColumnName("carbs");
                entity.Property(e => e.Fiber).HasColumnName("fiber");
                entity.Property(e => e.Protein).HasColumnName("protein");
                entity.Property(e => e.SatFat).HasColumnName("sat_fat");
                entity.Property(e => e.Sugar).HasColumnName("sugar");
                entity.Property(e => e.Uid).HasColumnName("uid");
                entity.Property(e => e.UnsatFat).HasColumnName("unsat_fat");
                entity.Property(e => e.Water).HasColumnName("water");

                entity.HasOne(d => d.UidNavigation).WithMany(p => p.TodaysDiets)
                    .HasForeignKey(d => d.Uid)
                    .HasConstraintName("todays_diet_uid_fkey");
            });

            modelBuilder.Entity<TodaysWorkout>(entity =>
            {
                entity.HasKey(e => e.TDate).HasName("todays_workout_pkey");

                entity.ToTable("todays_workout");

                entity.Property(e => e.TDate).HasColumnName("t_date");
                entity.Property(e => e.CaloriesBurned).HasColumnName("calories_burned");
                entity.Property(e => e.Steps).HasColumnName("steps");
                entity.Property(e => e.Uid).HasColumnName("uid");
                entity.Property(e => e.WorkoutDuration).HasColumnName("workout_duration");
                entity.Property(e => e.DayType)
                    .HasMaxLength(40)
                    .HasColumnName("day_type");

                entity.HasOne(d => d.UidNavigation).WithMany(p => p.TodaysWorkouts)
                    .HasForeignKey(d => d.Uid)
                    .HasConstraintName("todays_workout_uid_fkey");
            });

            modelBuilder.Entity<WorkoutEntry>(entity =>
            {
                entity.HasKey(e => e.Wid).HasName("workout_entries_pkey");

                entity.ToTable("workout_entries");

                entity.Property(e => e.Wid).HasColumnName("wid");
                entity.Property(e => e.Uid).HasColumnName("uid");
                entity.Property(e => e.TDate).HasColumnName("t_date");
                entity.Property(e => e.Eid).HasColumnName("eid");
                entity.Property(e => e.Sets).HasColumnName("sets");
                entity.Property(e => e.Reps).HasColumnName("reps");
                entity.Property(e => e.Weight)
                    .HasPrecision(7, 2)
                    .HasColumnName("weight");
                entity.Property(e => e.CaloriesBurned).HasColumnName("calories_burned");

                entity.HasIndex(e => new { e.Uid, e.TDate })
                    .HasDatabaseName("IX_WorkoutEntries_User_Date");

                entity.HasOne(d => d.UidNavigation).WithMany(p => p.WorkoutEntries)
                    .HasForeignKey(d => d.Uid)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("workout_entries_uid_fkey");
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Uid).HasName("users_pkey");

                entity.ToTable("users");

                entity.Property(e => e.Uid).HasColumnName("uid");
                entity.Property(e => e.Age).HasColumnName("age");
                entity.Property(e => e.CurrWeight).HasColumnName("curr_weight");
                entity.Property(e => e.Email)
                    .HasMaxLength(50)
                    .HasColumnName("email");
                entity.Property(e => e.FatPerc).HasColumnName("fat_perc");
                entity.Property(e => e.Height).HasColumnName("height");
                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("name");
                entity.Property(e => e.Password).HasColumnName("password");
                entity.Property(e => e.TarWeight).HasColumnName("tar_weight");
                entity.Property(e => e.Username)
                    .HasMaxLength(25)
                    .HasColumnName("username");
            });

            //OnModelCreatingPartial(modelBuilder);
        }

        //partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}