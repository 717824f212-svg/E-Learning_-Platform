using System;
using System.Collections.Generic;
using System.Text;

namespace E_Learning_Platform
{
    internal class DesignCourse : Course
    {
        public string DesignTool { get; set; }

        
        public DesignCourse(int courseId, string courseTitle,
            int duration, double courseFee, string designTool)
            : base(courseId, courseTitle, duration, courseFee)
        {
            DesignTool = designTool;
        }

        public override void DisplayCourseDetails()
        {
            base.DisplayCourseDetails();
            Console.WriteLine($"Design Tool : {DesignTool}");
        }
    }
}