namespace EduTrack.CodeFirst.API.Models
{
    public class Resource
    {
        public int ResourceId { get; set; }

        public int CourseId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string ResourceUrl { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public Course Course { get; set; } = null!;
    }
}