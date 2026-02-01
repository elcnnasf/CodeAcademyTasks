using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class calculation : ICalculation
    {
            
        public void Number(double a, double b)
        {
            Console.WriteLine($"daxil etdiyiniz ededler {a} ve {b}-dir");
        }
        
        public void Sum(double a, double b) 
        {
            a += b;
            Console.WriteLine(a);
             
        }
        public void Subtraction(double a, double b) 
        {
            a -= b;
            Console.WriteLine(a);
        }

        public void Multiplication(double a, double b)
        {
            a *= b;
            Console.WriteLine(a);
        }

        public void Divide(double a, double b)
        {
            a /= b;
            Console.WriteLine(a);
        }
    }
}
