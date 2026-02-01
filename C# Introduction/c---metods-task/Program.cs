using System.Runtime.ConstrainedExecution;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Tapsiriq1();
            Tapsiriq2();
            Tapsiriq3();
            Tapsiriq4();
            Tapsiriq5();
            Tapsiriq6();

        }
        static void Tapsiriq1()
        {
            Console.WriteLine("Tapşırıq 1: n ededinin 3 ve 7-ye bolunmesi");
            Console.Write("n daxil edin: ");
            int n = int.Parse(Console.ReadLine());

            if (n % 3 == 0 && n % 7 == 0)
                Console.WriteLine($"{n} hem 3-e, hem de 7-ye bolunur.");
            else
                Console.WriteLine($"{n} hem 3-e, hem de 7-ye bolunmur.");
            Console.WriteLine();


        }

        static void Tapsiriq2()
        {
            Console.WriteLine("Tapsiriq 2 : n ve m ededleri verilir. Eger n ve m ededleri her ikisi cutdurse n ve m ededlerinin cemini hesablayin.");
            Console.Write("n ededini daxil edin:");
            int n = int.Parse(Console.ReadLine());
            Console.Write("m ededini daxil edin:");
            int m = int.Parse(Console.ReadLine());
            if (n % 2 == 0 && m % 2 == 0)
                Console.WriteLine($"Bu ededlerin cemi:{n + m}");
            else
            {
                Console.WriteLine("Bu ededlerin her ikisi de cut deyil");
            }
            Console.WriteLine();
        }
        static void Tapsiriq3()
        {
            Console.WriteLine("Tapsiriq 3 : Verilmis n ve m (n<m) ededleri arasindaki tek ededlerin cemini tapin.");
            Console.Write("n ededini daxil edin(n<m):");
            int n = int.Parse(Console.ReadLine());
            Console.Write("m ededini daxil edin(n<m):");
            int m = int.Parse(Console.ReadLine());
            int S = 0;
            for (int i = n + 1; i < m; i++)
            {
                if (i % 2 != 0)
                    S += i;
            }
            Console.WriteLine($"Tek ededlerin cemi:{S}");
            Console.WriteLine();

        }

        static void Tapsiriq4()
        {
            Console.WriteLine("Tapsiriq 4 : Verilmish arrayin icindeki tek ededlerin cemini tapin.");
            int S = 0;
            int[] arr = { 1, 2, 3, 4, 5, 6, 7 };
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] % 2 != 0)
                    S += arr[i];
            }
            Console.WriteLine($"Arraydaki tek ededlerin cemi:{S}");
            Console.WriteLine();

        }
        static void Tapsiriq5()
        {
            Console.WriteLine("Tapsiriq 5 : Verilmish arrayin icindeki cut ededlerin sayini tapin.");
            int S = 0;
            int[] arr = { 1, 2, 3, 4, 5, 6, 7 };
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] % 2 == 0)
                    S++;
            }
            Console.WriteLine($"Arraydaki cut ededlerin sayi:{S}");
            Console.WriteLine();

        }
        static void Tapsiriq6()
        {
            Console.WriteLine("Tapsiriq 6 : Verilmis n tam ededinin sade ve ya murekkeb oldugunu tapin.");
            Console.Write("n ededini daxil edin:");
            int a = int.Parse(Console.ReadLine());
            int S = 0;
            if (a == 1)
            {
                Console.WriteLine("Eded ne sadedir ne murekkeb");

                return;
            }

            for (int i = 1; i <= a; i++)
            {
                if (a % i == 0)
                    S++;

            }
            if (S == 2)
                Console.WriteLine("Eded sadedir");
            else
            {
                Console.WriteLine("Eded murekkebdir");
            }


        }
    }
}
