namespace EduTrack.CodeFirst.API.Models
{
    public class Course
    {
        public int CourseId { get; set; }

        public string CourseName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        // Foreign keys
        public int CategoryId { get; set; }

        public int CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public Category Category { get; set; } = null!;

        public User Creator { get; set; } = null!;

        public ICollection<Resource> Resources { get; set; }
            = new List<Resource>();
    }
}