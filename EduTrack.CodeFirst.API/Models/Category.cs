namespace EduTrack.CodeFirst.API.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = string.Empty;

        public string? Description { get; set; }

        // Navigation property
        public ICollection<Course> Courses { get; set; }
            = new List<Course>();
    }
}