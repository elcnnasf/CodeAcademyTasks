using System;
class Program
{
    static void Main()
    {
        List<string> words = new List<string>
        {
            "apple", "banana", "avocado", "grape", "apricot"
        };

        
        var result = FilterStrings(words, s => s.StartsWith("a"));

        Console.WriteLine(string.Join(",", result));       
    }
    static List<string> FilterStrings(List<string> list, Predicate<string> predicate)
        => list.Where(s => predicate(s)).ToList();
}
