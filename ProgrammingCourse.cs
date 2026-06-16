using System;
using System.Collections.Generic;
using System.Text;

namespace E_Learning_Platform
{
    internal class ProgrammingCourse : Course
    {
        public string ProgrammingLanguage { get; set; }

        
        public ProgrammingCourse(int courseId, string courseTitle,
            int duration, double courseFee, string programmingLanguage)
            : base(courseId, courseTitle, duration, courseFee)
        {
            ProgrammingLanguage = programmingLanguage;
        }

        public override void DisplayCourseDetails()
        {
            base.DisplayCourseDetails();
            Console.WriteLine($"Programming Language : {ProgrammingLanguage}");
        }
    }
}
