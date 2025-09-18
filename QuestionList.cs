using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__project.Models
{
    public class QuestionList : List<Question>
    {
        public string logfile = "log.txt";
    
    
    public new void Add(Question q) {
            base.Add(q);
            File.AppendAllText(logfile, $"Added question: {q.Header}{Environment.NewLine}");
        }
    }
    }
