using System.ComponentModel.DataAnnotations;

namespace EduTrack.CodeFirst.API.DTOs.Resources
{
    public class CreateResourceDto
    {
        [Range(1, int.MaxValue)]
        public int CourseId { get; set; }

        [Required]
        [StringLength(200, MinimumLength = 2)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(2048)]
        [Url]
        public string ResourceUrl { get; set; } = string.Empty;
    }
}