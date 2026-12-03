using System.ComponentModel.DataAnnotations;

namespace EduTrack.CodeFirst.API.DTOs.Courses
{
    public class CreateCourseDto
    {
        [Required]
        [StringLength(150, MinimumLength = 2)]
        public string CourseName { get; set; } = string.Empty;

        [Required]
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }
    }
}