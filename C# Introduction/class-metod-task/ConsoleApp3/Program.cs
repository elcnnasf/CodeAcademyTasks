namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ededi daxil edin:");
           int num=int.Parse(Console.ReadLine());
            if (num > 0)
            {
                factorial math = new factorial();
                int factorial = math.FactorialNumber(num);
                Console.WriteLine($"Ededin factoriali:{factorial}");
            }
            else
            {
                Console.WriteLine("Daxil etdiyiniz eded menfi olmamalidir!");
            }
        

        }
    }
}
