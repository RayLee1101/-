using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace datagridview
{
    internal class Student
    {
        public string name = "";
        public int height = 0;
        public int weight = 0;
        public Student(string n, int v1, int v2) 
        {
            this.name = n;
            this.height = v1;
            this.weight = v2;
        }
    }
}
