using System.Collections.Generic;

namespace QuizApp.Models
{
    class Question
    {
        public string Category;
        public string Text;
        public List<string> Answers;
        public List<int> CorrectAnswers;
    }
}
