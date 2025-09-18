using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__project.Models
{
    public class Subject
    {
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"{Code} - {Name}";
        }
    }
}
