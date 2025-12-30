using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class Teacher:Person
    {
        
        private DateTime StartWork;
        private bool IsEducator;

        public DateTime StartWork1 { get => StartWork; set => StartWork = value; }
        public bool IsEducator1 { get => IsEducator; set => IsEducator = value; }
    }
}
