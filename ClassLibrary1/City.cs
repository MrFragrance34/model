using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    internal class City:BaseEntity
    {
        string cityname;

        public string Cityname { get => cityname; set => cityname = value; }
    }
}
