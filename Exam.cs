using C__project.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ExamsDemo
{
    public abstract class Exam
    {
        public string Title { get; set; } = string.Empty;
        public List<Question> Questions { get; set; } = new();
        public Dictionary<Question, AnswerList> CorrectAnswers { get; set; } = new();
        public Dictionary<Question, AnswerList> StudentAnswers { get; set; } = new();

        public void StartExam()
        {
            Console.WriteLine($"=== {Title} ===");
            ShowExam();
            int score = GradeExam();
            Console.WriteLine($"Score: {score}/{Questions.Sum(q => q.Marks)}");
        }

        protected AnswerList ReadAnswer(Question q)
        {
            Console.Write("Your Answer: ");
            string input = Console.ReadLine() ?? string.Empty;
            var list = new AnswerList();

            if (q is TrueFalse)
            {
                list.Add(new Answer { Text = input });
            }
            else if (q is ChooseOneQuestion co)
            {
                if (int.TryParse(input, out int n) && n >= 1 && n <= co.Choices.Count)
                    list.Add(new Answer { Text = co.Choices[n - 1] });
                else
                    list.Add(new Answer { Text = input });
            }
            else if (q is ChooseAllQuestion ca)
            {
                var parts = input.Split(',', StringSplitOptions.RemoveEmptyEntries);
                foreach (var p in parts)
                {
                    if (int.TryParse(p.Trim(), out int n) && n >= 1 && n <= ca.Choices.Count)
                        list.Add(new Answer { Text = ca.Choices[n - 1] });
                    else
                        list.Add(new Answer { Text = p.Trim() });
                }
            }
            return list;
        }

        private int GradeExam()
        {
            int score = 0;
            foreach (var q in Questions)
            {
                if (CorrectAnswers.TryGetValue(q, out var correct) &&
                    StudentAnswers.TryGetValue(q, out var student))
                {
                    var correctSet = new HashSet<string>(correct.Select(a => a.Text.ToLower()));
                    var studentSet = new HashSet<string>(student.Select(a => a.Text.ToLower()));

                    if (correctSet.SetEquals(studentSet))
                        score += q.Marks;
                }
            }
            return score;
        }

        public abstract void ShowExam();
    }
}
