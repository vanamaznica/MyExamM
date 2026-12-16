using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using QuizApp.Models;

namespace QuizApp.Services
{
    static class QuestionService
    {
        public static List<Question> LoadQuestions()
        {
            List<Question> questions = new List<Question>();

            string filePath = Path.Combine(AppContext.BaseDirectory, "questions.txt");

            if (!File.Exists(filePath))
            {
                filePath = Path.Combine(Directory.GetCurrentDirectory(), "questions.txt");
            }

            if (!File.Exists(filePath))
            {
                Console.WriteLine("questions.txt not found");
                return questions;
            }

            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                string[] parts = line.Split('|');

                if (parts.Length < 4)
                {
                    continue;
                }

                Question question = new Question();

                question.Category = parts[0].Trim();
                question.Text = parts[1].Trim();

                question.Answers = new List<string>(
                    parts[2].Split(';')
                );

                question.CorrectAnswers = new List<int>();

                string[] correct = parts[3].Split(',');

                foreach (string number in correct)
                {
                    int answerNumber;

                    if (int.TryParse(number.Trim(), out answerNumber) &&
                        answerNumber >= 1 &&
                        answerNumber <= question.Answers.Count)
                    {
                        question.CorrectAnswers.Add(answerNumber);
                    }
                }

                if (question.CorrectAnswers.Count > 0)
                {
                    questions.Add(question);
                }
            }

            Console.WriteLine("Questions loaded: " + questions.Count);
            return questions;
        }
    }
}
