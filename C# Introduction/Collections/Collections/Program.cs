using System;
using static Program;
internal class Program
{
    static void Main(string[] args)
    {
        Student student1 = new Student();
        student1.Id = 1;
        student1.Name = "Elcan";
        student1.Surname = "Atasov";
        student1.GPA = 85;
        student1.Email = "elcan@gmail.com";
        Console.WriteLine("student1 : ");
        Console.WriteLine("name : {0}, surname : {1}, GPA : {2}, Email : {3}, ID : {4}",
            student1.Name, student1.Surname, student1.GPA, student1.Email, student1.Id);


        List<Student> student3 = new List<Student>();

        student3.Add(new Student
        {
            Id = 3,
            Name = "Elca",
            Surname = "Atasov",
            GPA = 85,
            Email = "Elcan@gmail.com"
        });
        foreach (var item in student3)
        {
            Console.WriteLine("student3");
            Console.WriteLine("ID {0}", item.Id);
            Console.WriteLine("Name {0}", item.Name);
            Console.WriteLine("Surname {0}", item.Surname);
            Console.WriteLine("GPA {0}", item.GPA);
            Console.WriteLine("Email {0}", item.Email);
        }

        Student student2 = new()
        {
            Id = 2,
            Name = "salam",
            Surname = "sagol",
            GPA = 85,
            Email = "salam@gmail.com"
        };
        Console.WriteLine("student2 : ");
        Console.WriteLine("name : {0}, surname : {1}, GPA : {2}, Email : {3}, ID : {4}",
        student2.Name, student2.Surname, student2.GPA, student2.Email, student2.Id);
    }

    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public double GPA { get; set; }
        public string Email { get; set; }
    }
}