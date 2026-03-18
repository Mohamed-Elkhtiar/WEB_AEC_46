using Microsoft.EntityFrameworkCore;

namespace CourseManager_Task2.Models
{
    public class Context : DbContext
    {
        public DbSet<Department> Department { get; set; }
        public DbSet<Course> Course { get; set; }
        public DbSet<Instructor> Instructor { get; set; }
        public DbSet<Trainee> Trainee { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
    "Server=.;Database=ITIWebAEC;Trusted_Connection=True;TrustServerCertificate=True;"
);
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Instructor → Department (disable cascade)
            modelBuilder.Entity<Instructor>()
                .HasOne(i => i.Department)
                .WithMany(d => d.Instructors)
                .HasForeignKey(i => i.dept_Id)
                .OnDelete(DeleteBehavior.NoAction);

            // Instructor → Course (disable cascade)
            modelBuilder.Entity<Instructor>()
                .HasOne(i => i.Course)
                .WithMany(c => c.Instructors)
                .HasForeignKey(i => i.crs_Id)
                .OnDelete(DeleteBehavior.NoAction);

            // Course → Department (disable cascade)
            modelBuilder.Entity<Course>()
                .HasOne(c => c.Department)
                .WithMany(d => d.Courses)
                .HasForeignKey(c => c.dept_Id)
                .OnDelete(DeleteBehavior.NoAction);

            // CrsResult العلاقات (good to keep safe too)
            modelBuilder.Entity<CrsResult>()
                .HasOne(r => r.Course)
                .WithMany(c => c.Results)
                .HasForeignKey(r => r.Crs_Id)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<CrsResult>()
                .HasOne(r => r.Trainee)
                .WithMany(t => t.Results)
                .HasForeignKey(r => r.Trainee_Id)
                .OnDelete(DeleteBehavior.NoAction);
        }

    }
}
