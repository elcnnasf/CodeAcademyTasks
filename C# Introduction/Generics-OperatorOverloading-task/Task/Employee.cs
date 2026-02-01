using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class Employee
    {
        public int ExperienceYear { get; set; }

        public Employee(int experienceYear)
        {
            ExperienceYear = experienceYear;
        }

        public static bool operator >(Employee e, Student s)
        {
            return e.ExperienceYear > s.Age;
        }

        public static bool operator <(Employee e, Student s)
        {
            return e.ExperienceYear < s.Age;
        }
    }
}
