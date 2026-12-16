using System;
using System.Collections.Generic;
using QuizApp.Models;

namespace QuizApp.Services
{
    static class QuizService
    {
        public static void StartQuiz(string category, List<Question> questions, string currentUser)
        {
            List<Question> selectedQuestions = new List<Question>();

            foreach (Question question in questions)
            {
                if (category == "Mixed" || question.Category == category)
                {
                    selectedQuestions.Add(question);
                }
            }

            if (selectedQuestions.Count < 20)
            {
                Console.WriteLine("Not enough questions! You need at least 20.");
                return;
            }

            Random random = new Random();

            for (int i = 0; i < selectedQuestions.Count; i++)
            {
                int randomIndex = random.Next(i, selectedQuestions.Count);

                Question temp = selectedQuestions[i];
                selectedQuestions[i] = selectedQuestions[randomIndex];
                selectedQuestions[randomIndex] = temp;
            }

            int score = 0;

            for (int i = 0; i < 20; i++)
            {
                Question question = selectedQuestions[i];

                Console.WriteLine("\nQuestion " + (i + 1) + "/20");
                Console.WriteLine(question.Text);

                for (int j = 0; j < question.Answers.Count; j++)
                {
                    Console.WriteLine((j + 1) + ". " + question.Answers[j]);
                }

                Console.WriteLine("Enter answer numbers separated by commas:");
                Console.Write("Your answer  ");

                string answer = Console.ReadLine();

                string[] parts = answer.Split(',');

                List<int> userAnswers = new List<int>();

                foreach (string part in parts)
                {
                    int number;

                    if (int.TryParse(part.Trim(), out number))
                    {
                        userAnswers.Add(number);
                    }
                }

                userAnswers.Sort();

                List<int> correctAnswers = new List<int>(question.CorrectAnswers);
                correctAnswers.Sort();

                if (userAnswers.Count == correctAnswers.Count)
                {
                    bool correct = true;

                    for (int j = 0; j < userAnswers.Count; j++)
                    {
                        if (userAnswers[j] != correctAnswers[j])
                        {
                            correct = false;
                        }
                    }

                    if (correct)
                    {
                        score++;
                    }
                }
            }

            Console.WriteLine("\nQUIZ RESULT");
            Console.WriteLine("Correct answers: " + score + "/20");

            ResultService.SaveResult(currentUser, category, score);
        }
    }
}
