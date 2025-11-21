using System;
using System.Collections.Generic;

namespace StudentsCoursesApp
{
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FacultyNumber { get; set; }

        public string FullName => $"{FirstName} {LastName}";
    }

    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Credits { get; set; }
    }

    public class Enrollment
    {
        public Student Student { get; set; }
        public Course Course { get; set; }

        public string StudentName => Student?.FullName;
        public string CourseName => Course?.Name;
    }
}
