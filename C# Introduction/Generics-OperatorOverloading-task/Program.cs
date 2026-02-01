using ConsoleApp2;
using System;
class Program
{
    static void Main()
    {
        #region Task1
        DataList<string> list = new DataList<string>();
        list.Add("salam");
        list.Add("sagol");
        list.Add("necesen");

        list.PrintAll();
        #endregion

        #region Task2
        //Student student = new Student(22);
        //Employee employee = new Employee(5);

        //if (employee > student)
        //    Console.WriteLine("Employee-nin tecrubesi studentin yasindan coxdur");
        //else if (employee < student)
        //    Console.WriteLine("Student daha yaslidi");
        //else
        //    Console.WriteLine("Beraberdiler");
        #endregion
    }
}


