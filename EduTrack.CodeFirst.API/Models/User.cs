namespace EduTrack.CodeFirst.API.Models
{
    public class User
    {
        public int UserId { get; set; }

        public string Name { get; set; } = string.Empty;

        public DateOnly DateOfBirth { get; set; }

        public string Designation { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public ICollection<Course> Courses { get; set; }
            = new List<Course>();
    }
}