namespace EduTrack.CodeFirst.API.DTOs.Resources
{
    public class ResourceDto
    {
        public int ResourceId { get; set; }

        public int CourseId { get; set; }

        public string CourseName { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string ResourceUrl { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}