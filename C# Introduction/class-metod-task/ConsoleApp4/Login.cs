using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    public class Login
    {
        public void CheckLogin(string gmail, string password)
        {
            if (gmail == "emil@code.edu.az" && password == "12345")
            {
                Console.WriteLine("Giris olundu");
            }
            else
            {
                Console.WriteLine("Mail yada password sehvdir");
            }
        }
    }
}
