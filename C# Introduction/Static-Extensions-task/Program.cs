using ConsoleApp3.Helpers;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Quvvete yukseltmek istediyiniz ededi daxil edin:");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Ededi hansi quvvete yukseltmek istediyinizi yazin");
            int b = Convert.ToInt32(Console.ReadLine());
            int result=a.Power(b);
            Console.WriteLine($"{a}^{b}={result}");


        }
    }
}
