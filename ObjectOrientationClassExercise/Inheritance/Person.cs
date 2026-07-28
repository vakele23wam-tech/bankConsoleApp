using System;
using System.Collections.Generic;
using System.Text;

namespace ObjectOrientationClassExercise.Inheritance
{
    internal class Person
    { // a propert is a member of a class that provides a flexible mechanism to read, write, or compute the value of a private field.
      // Properties can be used as if they are public data members, but they are actually special methods called accessors.
      // This enables data to be accessed easily and still helps promote the safety and flexibility of methods.
        public string FirstName { get; set; }
        public string Surname { get; set; }
        // public string FullName { get; set; }

        public Gender Gender { get; set; }

        public int Age { get; set; }

        public Race Race { get; set; }

        public bool Deceased { get; set; }

        public string FullName
        {
            get { return $" {FirstName} {Surname}"; }
        }

        // constructor must be the same name as class? remove the void and it becomes a constructor
        public Person (string firstName, string surname, Gender gender, Race race, int  age, bool deceased)
        {
            FirstName = firstName ;
            Surname = surname ;
            Gender = Gender;
            Race = race;
            Age = age;
            Deceased = deceased ;


        }
    }
}
