using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    internal class TeacherForStudent:BaseEntity
    {
        Student student;
        Teacher teacher;

        public Student Student{ get => Student; set => Student = value; }
        public Teacher Teacher { get => Teacher; set => Teacher = value; }
    }
}
