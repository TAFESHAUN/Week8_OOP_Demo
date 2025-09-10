using System.ComponentModel.DataAnnotations;

namespace Week8_OOP_Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Idea of person as a people list
            List<Person> peopleList = new List<Person>();

            //Data in memory for that run of a specific student
            Student bobJobs = new Student("Bob", "Jobs", 22, 12345);
            bobJobs.EnrollInSubject("Math");
            bobJobs.EnrollInSubject("Science");
            bobJobs.EnrollInSubject("History");

            Student aliceWonders = new Student("Alice", "Wonders", 21, 67890);
            aliceWonders.EnrollInSubject("Art");
            aliceWonders.EnrollInSubject("Biology");

            //Add any TYPE of PERSON object TO the peopleList
            peopleList.Add(bobJobs);
            peopleList.Add(aliceWonders);

            Console.WriteLine(bobJobs.GetDistracted());
            Console.WriteLine(bobJobs.GetDistracted("Cute Cat"));
            //Console.WriteLine(bobJobs.GetDetails());

            foreach (Person personFound in peopleList)
            {
                Console.WriteLine($"-.{personFound.GetDetails()}");
            }

            Car Ford = new Car();
            Ford.carName = "AU Falcon";
            Console.WriteLine(Ford.carName);

            Console.ReadKey();
        }
    }
}
