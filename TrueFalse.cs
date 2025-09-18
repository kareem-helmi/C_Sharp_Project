using System;

namespace C__project.Models
{
    public class TrueFalse : Question
    {
        public override void Display()
        {
            Console.WriteLine($"Question: {Header}");
            Console.WriteLine($"{Body}");
            Console.WriteLine($"Marks: {Marks}");
            Console.WriteLine("Please answer with 'True' or 'False'.");
        }
    }
}
