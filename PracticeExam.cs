using System;

namespace ExamsDemo
{
    public class PracticeExam : Exam
    {
        public override void ShowExam()
        {
            foreach (var q in Questions)
            {
                q.Display();
                StudentAnswers[q] = ReadAnswer(q);
                Console.WriteLine();
            }

            Console.WriteLine("Correct Answers:");
            foreach (var kv in CorrectAnswers)
                Console.WriteLine($"{kv.Key.Header}: {string.Join(", ", kv.Value)}");
        }
    }
}
