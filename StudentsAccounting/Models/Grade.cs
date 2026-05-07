using System;
using System.Collections.Generic;
using System.Text;

namespace StudentsAccounting.Models
{
    public class Grade
    {
        public int Id { get; set; }
        public Student Student { get; set; }
        public Discipline Discipline { get; set; }
        public int Score { get; set; } // 1-5 scale

        public override string ToString()
        {
            return $"{Discipline.Name}: {Score}";
        }
    }
}
