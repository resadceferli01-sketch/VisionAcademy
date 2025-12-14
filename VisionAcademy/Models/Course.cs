using System;
using System.Collections.Generic;
using System.Text;

namespace VisionAcademyproject.Models
{
    public class Course
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Course_content { get; set; }

        public string Advantages { get; set; }  
        public decimal Price {get; set;}


    }
}
