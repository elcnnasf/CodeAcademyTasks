namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Gmaili daxil edin:");
            string gmail=Console.ReadLine();
            Console.WriteLine("Passwordu daxil edin");
            string password=Console.ReadLine();

            Login login=new Login();
            login.CheckLogin(gmail, password);
        }
    }
}
