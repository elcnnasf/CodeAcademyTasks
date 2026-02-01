using System;

namespace LoginExample
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("İstifadəçi adını daxil et: ");
                string username = Console.ReadLine();

                Console.Write("Parolu daxil et: ");
                string password = Console.ReadLine();

                Login(username, password);

                Console.WriteLine("✅ Login uğurludur!");
            }
            catch (UserNotFoundException ex)
            {
                Console.WriteLine("❌ Xəta: " + ex.Message);
            }
            catch (WrongPasswordException ex)
            {
                Console.WriteLine("❌ Xəta: " + ex.Message);
            }
            catch (LoginException ex)
            {
                Console.WriteLine("⚠️ Digər login xətası: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("⚠️ Naməlum xəta baş verdi: " + ex.Message);
            }
        }



        public class LoginException : Exception
    {
        public LoginException(string message) : base(message) { }
    }

    public class UserNotFoundException : LoginException
    {
        public UserNotFoundException(string message) : base(message) { }
    }

    public class WrongPasswordException : LoginException
    {
        public WrongPasswordException(string message) : base(message) { }
    }



        static void Login(string username, string password)
        {
            var users = new System.Collections.Generic.Dictionary<string, string>()
            {
                { "elcan", "12345" },
                { "araz", "qwerty" }
            };

            if (!users.ContainsKey(username))
                throw new UserNotFoundException("İstifadəçi tapılmadı!");

            if (users[username] != password)
                throw new WrongPasswordException("Parol səhvdir!");
        }
    }
}
