using System;
using System.Collections.Generic;
using System.Text;

namespace E_Learning_Platform
{
    internal class Course
    {
        public int CourseId { get; set; }
        public string CourseTitle { get; set; }
        public int Duration { get; set; }
        public double CourseFee { get; set; }

       
        public Course(int courseId, string courseTitle, int duration, double courseFee)
        {
            CourseId = courseId;
            CourseTitle = courseTitle;
            Duration = duration;
            CourseFee = courseFee;
        }

       
        public virtual void DisplayCourseDetails()
        {
            Console.WriteLine($"Course ID : {CourseId}");
            Console.WriteLine($"Course Title : {CourseTitle}");
            Console.WriteLine($"Duration : {Duration} hours");
            Console.WriteLine($"Course Fee : {CourseFee}");
        }
    }
}
