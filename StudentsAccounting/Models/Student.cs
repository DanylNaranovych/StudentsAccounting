using System;
using System.Collections.Generic;
using System.Text;

namespace StudentsAccounting.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public Group Group { get; set; }


        public override string ToString()
        {
            return $"{FirstName} {LastName}";
        }

    }
}
