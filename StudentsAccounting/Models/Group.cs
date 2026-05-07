using System;
using System.Collections.Generic;
using System.Text;

namespace StudentsAccounting.Models
{
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public List<Student> Students { get; private set; } = new List<Student>();


        public override string ToString()
        {
            return Name;
        }
    }
}
