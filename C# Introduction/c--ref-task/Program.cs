namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int number = 6;
            EdedinKvadrati(ref number);
            Console.WriteLine(number);
        }
        static void EdedinKvadrati(ref int number)
        {
            number = number * number;
        }
    }
}
