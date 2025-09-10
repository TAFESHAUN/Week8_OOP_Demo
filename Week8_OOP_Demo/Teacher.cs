using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Week8_OOP_Demo
{
    public class Teacher : Person
    {
        public string EmployeeId { get; set; }
        public List<string> Courses { get; } = new();
        public Teacher(string firstName, string lastName, int age, string employeeId)
            : base(firstName, lastName, age)
        {
            EmployeeId = employeeId;
        }
        //Override GetDetails
        public override string GetDetails()
        {
            return base.GetDetails() + $", Employee ID: {EmployeeId}, Courses: {string.Join(", ", Courses)}";
        }
    }
}