using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__project.Models
{
    public class Student
    {
        public string Name { get; set; } = string.Empty;

        public void OnExamStarted(object? sender, EventArgs e)
        {
                       Console.WriteLine($"Student {Name} has started the exam.");
        }
    }
}
