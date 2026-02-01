using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3.Helpers
{
    public static class Extension
    {
        public static int Power(this int a,int b) 
        {
            int s = 1;
            for (int i = 0; i < b; i++) 
            {
                s *= a;
            }

            return s;
        } 
    }
}
