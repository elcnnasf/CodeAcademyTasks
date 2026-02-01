namespace Async_Await
{
    class Program
    {
        static void Main()
        {
            Thread t = new Thread(DoWork);
            t.Start();
            Console.WriteLine("Main thread continues...");
            t.Join();
            Console.WriteLine("All done!");
        }
        static void DoWork()
        {
            Console.WriteLine("Work started...");
            Thread.Sleep(2000);
            Console.WriteLine("Work finished!");
        }       
    }
}
