
using EduTrack.CodeFirst.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EduTrack.CodeFirst.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        // =====================================
        // 1. CONSTRUCTOR
        // =====================================

        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // =====================================
        // 2. DBSET - DATABASE ENTITIES
        // =====================================

        public DbSet<User> Users => Set<User>();

        public DbSet<Category> Categories => Set<Category>();

        public DbSet<Course> Courses => Set<Course>();

        public DbSet<Resource> Resources => Set<Resource>();

        // =====================================
        // 3. FLUENT API CONFIGURATION
        // =====================================

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =================================
            // 4. USERS TABLE
            // =================================

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users", table =>
                {
                    table.HasCheckConstraint(
                        "CK_Users_Designation",
                        "[Designation] IN ('Student', 'Teacher')");
                });

                entity.HasKey(u => u.UserId);

                entity.Property(u => u.UserId)
                    .ValueGeneratedOnAdd();

                entity.Property(u => u.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(u => u.DateOfBirth)
                    .HasColumnType("date")
                    .IsRequired();

                entity.Property(u => u.Designation)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(u => u.Email)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.HasIndex(u => u.Email)
                    .IsUnique();

                entity.Property(u => u.PasswordHash)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(u => u.CreatedAt)
                    .HasDefaultValueSql("SYSUTCDATETIME()");
            });

            // =================================
            // 5. CATEGORIES TABLE
            // =================================

            modelBuilder.Entity<Category>(entity =>
            {
                entity.ToTable("Categories");

                entity.HasKey(c => c.CategoryId);

                entity.Property(c => c.CategoryId)
                    .ValueGeneratedOnAdd();

                entity.Property(c => c.CategoryName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasIndex(c => c.CategoryName)
                    .IsUnique();

                entity.Property(c => c.Description)
                    .HasMaxLength(500);
            });

            // =================================
            // 6. COURSES TABLE
            // =================================

            modelBuilder.Entity<Course>(entity =>
            {
                entity.ToTable("Courses");

                entity.HasKey(c => c.CourseId);

                entity.Property(c => c.CourseId)
                    .ValueGeneratedOnAdd();

                entity.Property(c => c.CourseName)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(c => c.Description)
                    .IsRequired()
                    .HasMaxLength(1000);

                entity.Property(c => c.CreatedAt)
                    .HasDefaultValueSql("SYSUTCDATETIME()");

                // Category to Courses relationship

                entity.HasOne(c => c.Category)
                    .WithMany(cat => cat.Courses)
                    .HasForeignKey(c => c.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);

                // User to Courses relationship

                entity.HasOne(c => c.Creator)
                    .WithMany(u => u.Courses)
                    .HasForeignKey(c => c.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // =================================
            // 7. RESOURCES TABLE
            // =================================

            modelBuilder.Entity<Resource>(entity =>
            {
                entity.ToTable("Resources");

                entity.HasKey(r => r.ResourceId);

                entity.Property(r => r.ResourceId)
                    .ValueGeneratedOnAdd();

                entity.Property(r => r.Title)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(r => r.ResourceUrl)
                    .IsRequired()
                    .HasMaxLength(2048);

                entity.Property(r => r.CreatedAt)
                    .HasDefaultValueSql("SYSUTCDATETIME()");

                // Course to Resources relationship

                entity.HasOne(r => r.Course)
                    .WithMany(c => c.Resources)
                    .HasForeignKey(r => r.CourseId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // =================================
            // 8. CATEGORY SEED DATA
            // =================================

            modelBuilder.Entity<Category>().HasData(

                new Category
                {
                    CategoryId = 1,
                    CategoryName = "Programming",
                    Description =
                        "Programming languages and concepts"
                },

                new Category
                {
                    CategoryId = 2,
                    CategoryName = "Database",
                    Description =
                        "Database design and SQL concepts"
                },

                new Category
                {
                    CategoryId = 3,
                    CategoryName = "Web Development",
                    Description =
                        "Frontend and backend development"
                },

                new Category
                {
                    CategoryId = 4,
                    CategoryName = "Data Structures",
                    Description =
                        "Data structures and algorithms"
                },

                new Category
                {
                    CategoryId = 5,
                    CategoryName = "Software Testing",
                    Description =
                        "Unit testing and automation testing"
                }
            );
        }
    }
}
