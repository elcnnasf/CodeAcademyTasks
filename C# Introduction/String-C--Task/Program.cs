using System.Globalization;
using System.Text;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.Write("Cumleni daxil et: ");
            //string input = Console.ReadLine();

            //string[] words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            //for (int i = 0; i < words.Length; i++)
            //{
            //    string word = words[i];

            //    if (word.Length > 0)
            //    {
            //        string first = char.ToUpper(word[0]).ToString();
            //        string rest = word.Substring(1).ToLower();
            //        words[i] = first + rest;
            //    }
            //}
            //string result = string.Join(" ", words);
            //Console.WriteLine(result);



            Console.Write("Setri daxil et: ");
            string input = Console.ReadLine();

            StringBuilder result = new StringBuilder();

            foreach (char i in input)
            {
                if (char.IsLetterOrDigit(i)) 
                {
                    result.Append(i);
                }
            }

            Console.WriteLine(result.ToString());






            //Console.Write("Sətiri daxil et: ");
            //string input = Console.ReadLine();
            //if (input.EndsWith(".com"))
            //{
            //    Console.WriteLine("Setir .com ile bitir");
            //}
            //else
            //{
            //    Console.WriteLine("Setir .com ilə bitmir");
            //}
        }
    }
}
