using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    public class factorial
    {
        public int FactorialNumber(int x) 
        
        {
            int result = 1;
            for (int i = 1; i <= x; i++) 
            {
                result *= i;
            } 
            return result;
        }
    }
}
