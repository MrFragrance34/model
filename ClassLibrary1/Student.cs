using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class Student:Person
    {
        private int telephone;

        public int Telephone { get => telephone; set => telephone = value; }
    }
}
