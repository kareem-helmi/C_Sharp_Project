using C__project.Models;
using System;
using System.Collections.Generic;

namespace ExamsDemo
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Choose Exam Type:\n1) Practice\n2) Final");
            string choice = Console.ReadLine() ?? "1";

            Exam exam = choice == "2"
                ? new FinalExam { Title = "OOP Final" }
                : new PracticeExam { Title = "OOP Practice" };

            // أسئلة
            var q1 = new TrueFalse
            {
                Header = "Q1",
                Body = "C# is Object-Oriented?",
                Marks = 2
            };

            var q2 = new ChooseAllQuestion
            {
                Header = "Q2",
                Body = "Which are OOP principles?",
                Marks = 3,
                Choices = new List<string> { "Encapsulation", "Abstraction", "Polymorphism", "Compilation" }
            };

            var q3 = new ChooseOneQuestion
            {
                Header = "Q3",
                Body = "Which keyword defines a class?",
                Marks = 2,
                Choices = new List<string> { "struct", "class", "int", "enum" }
            };

            exam.Questions.AddRange(new Question[] { q1, q2, q3 });

            // الإجابات النموذجية
            exam.CorrectAnswers[q1] = new AnswerList { new Answer { Text = "True" } };
            exam.CorrectAnswers[q2] = new AnswerList {
                new Answer { Text = "Encapsulation" },
                new Answer { Text = "Abstraction" },
                new Answer { Text = "Polymorphism" }
            };
            exam.CorrectAnswers[q3] = new AnswerList { new Answer { Text = "class" } };

            // تشغيل الامتحان
            exam.StartExam();
        }
    }
}
