using System;
using System.Collections.Generic;
using System.Text;

namespace ObjectOrientationClassExercise.Inheritance
{
    internal class InheritanceSample
    {
        public static void Run()
        // static means that we can call this method without creating an instance of the class
        // void means that this method does not return a value
        {
            List<Person> people = new List<Person>();

            Person person = new Person("Bobby", "Jones", Gender.Other, Race.NonSpecified, 82, false);
            people.Add(person); 

            Student student = new Student("12345",8, "Computer Science", "UWC", 5, "Samantha", "Pieterse", Gender.Female, Race.White, 28, true);
            people.Add(student);

            Employee employee = new Employee(67891, 30000, "Programmer", "BitCoin Inc", 54321, EmploymentType.FullTime, "Elon", "Musnt", Gender.Male, Race.White, 34, false);
            people.Add(employee);

            Pilot pilot = new Pilot(true, 10, FlyingType.Fighter, 987654, 9000, "Military Pilot", "US Spaceforce", 54637, EmploymentType.Contract , "Simone", "Gates", Gender.Female, Race.White, 45, true);
            people.Add(pilot);

            person = new Student("753951", 7, "Law", "UCT", 5, "Cate", "Ramaphozey", Gender.Female, Race.African, 28, true);
            people.Add(person);

            Console.WriteLine("People that are over 30 and deceased");


            foreach (Person singlePerson in people)
            {
                if (singlePerson.Deceased && singlePerson.Age > 30)
                {
                    Console.WriteLine($"FullName: {singlePerson.FullName}");
                }
            }
            Console.WriteLine("People that are full time employed");

            foreach (Person singlePerson in people)
            {
                if (singlePerson is Employee)
                {
                    Employee singleEmployee = singlePerson as Employee;
                
                
                    if (singleEmployee.EmploymentType == EmploymentType.FullTime)
                    {
                        Console.WriteLine($"Full Name: {singlePerson.FullName}");
                    }
                }
            } 
            Console.WriteLine("People that are Students and their student number");

            foreach (Person singlePerson in people)
            {
                if (singlePerson is Student)
                {
                    Student actualStudent = singlePerson as Student;

                    Console.WriteLine($"Full Name: {singlePerson.FullName} and student is {actualStudent.StudentNumber}");
                }
            }
        } 
    }
}
