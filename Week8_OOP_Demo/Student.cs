using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Week8_OOP_Demo
{
    public class Student : Person
    {
        public int StudentId { get; set; }
        public List<string> Subjects { get; } = new();

        public Student(string firstName, string lastName, int age, int studentId)
            : base(firstName, lastName, age)
        {
            StudentId = studentId;
        }

        //EnrollInSubject
        public void EnrollInSubject(string subject)
        {
            if (!Subjects.Contains(subject))
            {
                Subjects.Add(subject);
            }
        }

        //Override GetDetails
        public override string GetDetails()
        {
            return base.GetDetails() + $", Student ID: {StudentId}, Subjects: {string.Join(", ", Subjects)}";
           //return "THIS IS NOT THE RIGHT WAY TO DO IT. BUT LOOK AT THIS HARD CODED STRING";
        }
    }
}