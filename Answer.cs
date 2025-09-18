using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__project.Models
{
    public class Answer
    {
        public string Text { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }

        public override string ToString()
        {
            return Text;
        }
    }
}
