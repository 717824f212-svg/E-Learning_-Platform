using System;
using System.Collections.Generic;
using System.Text;

namespace E_Learning_Platform
{
    internal class LanguageCourse : Course
    {
        public string LanguageName { get; set; }

        
        public LanguageCourse(int courseId, string courseTitle,
            int duration, double courseFee, string languageName)
            : base(courseId, courseTitle, duration, courseFee)
        {
            LanguageName = languageName;
        }

        public override void DisplayCourseDetails()
        {
            base.DisplayCourseDetails();
            Console.WriteLine($"Language Name : {LanguageName}");
        }
    }
}
