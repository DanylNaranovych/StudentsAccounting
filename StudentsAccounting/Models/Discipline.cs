using System;
using System.Collections.Generic;
using System.Text;

namespace StudentsAccounting.Models
{
    public class Discipline
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public override string ToString()
        {
            return Name;
        }
    }
}
