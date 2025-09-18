using System;

namespace ExamsDemo
{
    public class FinalExam : Exam
    {
        public override void ShowExam()
        {
            foreach (var q in Questions)
            {
                q.Display();
                StudentAnswers[q] = ReadAnswer(q);
                Console.WriteLine();
            }

            Console.WriteLine("Answers will be graded but NOT shown now.");
        }
    }
}
