using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__project.Models
{
    public class AnswerList : List<Answer>
    {
        public Dictionary<Question, AnswerList> StudentAnswers { get; set; } = new();

        public String GetCorrectAnswers()
        {   
            var correctAnswers = this.Where(a => a.IsCorrect).Select(a => a.Text);
            return string.Join(", ", correctAnswers);
        }
    }
}
