using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace ConsoleApp3._2_ci_usul
{
    internal class calculation_1 : ICalculate_1
    {
        public double Result(double a, double b, string op)
        {
            switch (op) 
            {
                case "+":
                    return a+ b;
                case "-":
                    return a- b;
                case "*":
                    return a* b;
                case "/":
                    if (b != 0)
                        return a / b;
                    else
                        Console.WriteLine("0-a bolmek yoxdur");
                    return 0;
                default:
                    Console.WriteLine("Duzgun deyer daxil edin");
                    return 0;  
            }
        }

        void ICalculate_1.Result(double a, double b, string op)
        {
            Console.WriteLine($"1-ci eded {a},2-ci eded {b}, operation{op}");
        }
    }
}
