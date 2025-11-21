namespace SchoolManagement.Models
{
    public class CourseModel
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public string Description { get; set; }
        public string Duration { get; set; }
        public string ImageUrl { get; set; }
        public string VideoUrl { get; set; }
        public IFormFile? BannerImage { get; set; }
        public IFormFile? VideoFile { get; set; }
        public string? BannerImagePath { get; set; }
        public string? VideoFilePath { get; set; }
    }
}
