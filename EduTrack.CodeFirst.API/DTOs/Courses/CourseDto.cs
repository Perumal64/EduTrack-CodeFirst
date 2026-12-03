namespace EduTrack.CodeFirst.API.DTOs.Courses
{
    public class CourseDto
    {
        public int CourseId { get; set; }

        public string CourseName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = string.Empty;

        public int CreatedBy { get; set; }

        public string CreatorName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int ResourceCount { get; set; }
    }
}