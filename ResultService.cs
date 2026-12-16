using System;
using System.Collections.Generic;
using System.IO;

namespace QuizApp.Services
{
    static class ResultService
    {
        public static void SaveResult(string currentUser, string category, int score)
        {
            using (StreamWriter writer = new StreamWriter("results.txt", true))
            {
                writer.WriteLine(currentUser + "|" + category + "|" + score);
            }

            Console.WriteLine("Result saved!");
        }

        public static void ShowResults(string currentUser)
        {
            Console.WriteLine("\nYOUR RESULTS");

            if (!File.Exists("results.txt"))
            {
                Console.WriteLine("error");
                return;
            }

            string[] results = File.ReadAllLines("results.txt");

            foreach (string result in results)
            {
                string[] parts = result.Split('|');

                if (parts.Length >= 3 && parts[0] == currentUser)
                {
                    Console.WriteLine(
                        "Category: " + parts[1] +
                        " | Score: " + parts[2] + "/20"
                    );
                }
            }
        }

        public static void ShowTop20()
        {
            Console.WriteLine("\nTOP 20");

            if (!File.Exists("results.txt"))
            {
                Console.WriteLine("error");
                return;
            }

            List<string> results = new List<string>(
                File.ReadAllLines("results.txt")
            );

            results.Sort((a, b) =>
            {
                int scoreA = Convert.ToInt32(a.Split('|')[2]);
                int scoreB = Convert.ToInt32(b.Split('|')[2]);

                return scoreB.CompareTo(scoreA);
            });

            int count = 0;

            foreach (string result in results)
            {
                string[] parts = result.Split('|');

                if (parts.Length >= 3)
                {
                    count++;

                    Console.WriteLine(
                        count + ". " + parts[0] +
                        " - " + parts[2] + "/20"
                    );

                    if (count == 20)
                    {
                        break;
                    }
                }
            }
        }
    }
}
