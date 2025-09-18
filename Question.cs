using System;

namespace C__project.Models
{
    public abstract class Question
    {
        public string Header { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public int Marks { get; set; }

        public abstract void Display();
    }
}
