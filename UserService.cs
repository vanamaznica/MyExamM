using System;
using System.IO;

namespace QuizApp.Services
{
    static class UserService
    {
        public static void Register()
        {
            Console.Write("enter login: ");
            string login = Console.ReadLine();

            if (File.Exists("users.txt"))
            {
                string[] users = File.ReadAllLines("users.txt");

                foreach (string user in users)
                {
                    string[] parts = user.Split('|');

                    if (parts.Length >= 1 && parts[0] == login)
                    {
                        Console.WriteLine("login already exists");
                        return;
                    }
                }
            }

            Console.Write("Enter password: ");
            string password = Console.ReadLine();

            Console.Write("Enter date of birth DD.MM.YYYY ");
            string birthDate = Console.ReadLine();

            using (StreamWriter writer = new StreamWriter("users.txt", true))
            {
                writer.WriteLine(login + "|" + password + "|" + birthDate);
            }

            Console.WriteLine("successful");
        }

        public static bool Login(out string currentUser)
        {
            currentUser = "";

            Console.Write("Enter login: ");
            string login = Console.ReadLine();

            Console.Write("Enter password: ");
            string password = Console.ReadLine();

            if (!File.Exists("users.txt"))
            {
                Console.WriteLine("error");
                return false;
            }

            string[] users = File.ReadAllLines("users.txt");

            foreach (string user in users)
            {
                string[] parts = user.Split('|');

                if (parts.Length >= 3 &&
                    parts[0] == login &&
                    parts[1] == password)
                {
                    currentUser = login;
                    Console.WriteLine("Login successful!");
                    return true;
                }
            }

            Console.WriteLine("error");
            return false;
        }

        public static void Settings(string currentUser)
        {
            Console.WriteLine("\nSETTINGS");
            Console.WriteLine("1. Change password");
            Console.WriteLine("2. Change date of birth");

            Console.Write("Choose an option: ");
            string choice = Console.ReadLine();

            if (!File.Exists("users.txt"))
            {
                return;
            }

            string[] users = File.ReadAllLines("users.txt");

            for (int i = 0; i < users.Length; i++)
            {
                string[] parts = users[i].Split('|');

                if (parts.Length >= 3 && parts[0] == currentUser)
                {
                    if (choice == "1")
                    {
                        Console.Write("Enter new password: ");
                        parts[1] = Console.ReadLine();
                    }
                    else if (choice == "2")
                    {
                        Console.Write("Enter new date of birth: ");
                        parts[2] = Console.ReadLine();
                    }
                    else
                    {
                        Console.WriteLine("error");
                        return;
                    }

                    users[i] = parts[0] + "|" + parts[1] + "|" + parts[2];

                    File.WriteAllLines("users.txt", users);

                    Console.WriteLine("Settings update");
                    return;
                }
            }
        }
    }
}
