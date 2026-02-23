using System.Collections.Generic;

namespace OnlineCV.Models
{
    public class CVViewModel
    {
        public string FullName { get; set; }
        public string Title { get; set; }
        public string AboutMe { get; set; }
        public List<string> Languages { get; set; }
        public List<string> Frameworks { get; set; }
        public List<string> Tools { get; set; }
        public List<Project> Projects { get; set; }
        public string Degree { get; set; }
        public string Institution { get; set; }
        public string GraduationYear { get; set; }
        public string Email { get; set; }
        public string LinkedIn { get; set; }
        public string GitHub { get; set; }
    }

    public class Project
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string TechStack { get; set; }
        public string GitHubLink { get; set; }
    }
}