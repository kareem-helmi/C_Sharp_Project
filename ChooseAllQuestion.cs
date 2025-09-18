using C__project.Models;
using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;

namespace ExamsDemo
{
    public class ChooseAllQuestion : Question
    {
        public List<string> Choices { get; set; } = new();

        public override void Display()
        {
            Console.WriteLine($"{Header}: {Body} ({Marks} marks)");
            for (int i = 0; i < Choices.Count; i++)
                Console.WriteLine($"{i + 1}. {Choices[i]}");
            Console.WriteLine("Choose ALL that apply (comma separated)");
        }
    }
}
