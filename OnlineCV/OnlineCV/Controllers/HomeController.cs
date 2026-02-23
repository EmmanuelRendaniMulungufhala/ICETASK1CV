using Microsoft.AspNetCore.Mvc;
using OnlineCV.Models;
using System.Collections.Generic;

namespace OnlineCV.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var model = new CVViewModel
            {
                FullName = "Emmanuel Rendani Mulungufhala ",
                Title = "3rd-Year Computer Science Student · Aspiring Software Developer ",
                AboutMe = "I am a final-year computer science student passionate about software development, problem-solving and comin up with solutions,  I enjoy building practical applications and continuously improving my technical skills.",

                Languages = new List<string> { "C#", "Java", "Kotline", "JavaScript" },
                Frameworks = new List<string> { "ASP.NET Core MVC", "React" },
                Tools = new List<string> { "Git", "Android Studio", "VS Code" },

                Projects = new List<Project>
                {
                    new Project
                    {
                        Name = "ABC Retail",
                        Description = "A web-based system for managing retail and online shoppin.",
                        TechStack = "ASP.NET Core MVC, SQL Server",
                        GitHubLink = "https://github.com/EmmanuelRendaniMulungufhala/CLDV6212POEPART3final.git"
                    }
                },

                Degree = "BSc Computer Science in Application development",
                Institution = "Emeris Ruimsig",
                GraduationYear = "2025",

                Email = "st10377210@myemeris.edu.za",
                LinkedIn = "https://www.linkedin.com/in/rendani-mulungufhala-a8ba50317?utm_source=share&utm_campaign=share_via&utm_content=profile&utm_medium=ios_app",
                GitHub = "https://github.com/EmmanuelRendaniMulungufhala"
            };

            return View(model);
        }
    }
}