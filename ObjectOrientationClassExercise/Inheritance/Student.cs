using System;
using System.Collections.Generic;
using System.Text;

namespace ObjectOrientationClassExercise.Inheritance
{
    internal class Student : Person
    {
        public Student(string studentNumber,int nqfLevel,string course, string institution, int year, string firstName, string surname, Gender gender, Race race, int age, bool deceased) : base(firstName, surname, gender, race, age, deceased)
        {
            StudentNumber = studentNumber;
            NQFLevel = nqfLevel;
            Course = course;
            Institution = institution;
            Year = year;

        }

        public string StudentNumber { get; set; }
        public int NQFLevel { get; set; }
        public string Course { get; set; }
        public string Institution { get; set; }
        public int Year { get; set; }

    }
}
