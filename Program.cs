using System.Collections.Generic;

namespace E_Learning_Platform
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Course> courses = new List<Course>()
            {
                new ProgrammingCourse(101, "C# Programming", 40, 5000, "C#"),
                new ProgrammingCourse(102, "Python Programming", 45, 6000, "Python"),

                new LanguageCourse(201, "English Speaking", 30, 3000, "English"),
                new LanguageCourse(202, "French Language", 35, 3500, "French"),

                new DesignCourse(301, "UI Design", 25, 4000, "Figma"),
                new DesignCourse(302, "Graphic Design", 30, 4500, "Photoshop")
            };

            foreach (Course course in courses)
            {
                Console.WriteLine();
                course.DisplayCourseDetails();
            }
        }
    }
}