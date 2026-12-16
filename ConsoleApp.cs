using System;
using System.Collections.Generic;
using QuizApp.Models;
using QuizApp.Services;

namespace QuizApp.UI
{
    static class ConsoleApp
    {
        static string currentUser = "";
        static List<Question> questions = new List<Question>();

        public static void Run()
        {
            questions = QuestionService.LoadQuestions();

            bool running = true;

            while (running)
            {
                Console.WriteLine("\nQUIZ APP");
                Console.WriteLine("1. Login");
                Console.WriteLine("2. Register");
                Console.WriteLine("0. Exit");

                Console.Write("Choose an option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Login();
                        break;

                    case "2":
                        UserService.Register();
                        break;

                    case "0":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("error");
                        break;
                }
            }
        }

        static void Login()
        {
            if (UserService.Login(out currentUser))
            {
                UserMenu();
            }
        }

        static void UserMenu()
        {
            bool menu = true;

            while (menu)
            {
                Console.WriteLine("\nMENU");
                Console.WriteLine("1. Start quiz");
                Console.WriteLine("2. Previous results");
                Console.WriteLine("3. Top 20");
                Console.WriteLine("4. Settings");
                Console.WriteLine("0. Logout");

                Console.Write("Choose an option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ChooseCategory();
                        break;

                    case "2":
                        ResultService.ShowResults(currentUser);
                        break;

                    case "3":
                        ResultService.ShowTop20();
                        break;

                    case "4":
                        UserService.Settings(currentUser);
                        break;

                    case "0":
                        menu = false;
                        break;

                    default:
                        Console.WriteLine("error");
                        break;
                }
            }
        }

        static void ChooseCategory()
        {
            Console.WriteLine("\nQUIZ CATEGORIES");
            Console.WriteLine("1. History");
            Console.WriteLine("2. Geography");
            Console.WriteLine("3. Biology");
            Console.WriteLine("4. Mixed quiz");

            Console.Write("Choose category: ");
            string choice = Console.ReadLine();

            string category = "";

            switch (choice)
            {
                case "1":
                    category = "History";
                    break;

                case "2":
                    category = "Geography";
                    break;

                case "3":
                    category = "Biology";
                    break;

                case "4":
                    category = "Mixed";
                    break;

                default:
                    Console.WriteLine("error");
                    return;
            }

            QuizService.StartQuiz(category, questions, currentUser);
        }
    }
}
