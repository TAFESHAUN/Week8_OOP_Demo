namespace Week8_OOP_Demo
{
    public abstract class Person
    {

        //Properties
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }

        //Feild 
        public string FullName => $"{FirstName}{LastName}";

        //Constructor
        public Person(string firstName, string lastName, int age)
        {
            FirstName = firstName;
            LastName = lastName;
            Age = age;
        }

        //Methods are here?
        //GetDetails
        public virtual string GetDetails() //Overridable method
        {
            return $"Name: {FullName}, Age: {Age}";
        }

        public string GetDistracted() => $"{FullName} is distracted";
        public string GetDistracted(string whatAnnoysYou) => $"{FullName} is distracted by {whatAnnoysYou}";
    }
}