using StudentsAccounting.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentsAccounting.Services
{
    public class StudentService
    {
        private int nextId = 0;
        public List<Student> students = new List<Student>();

        public void AddStudent(Student student)
        {
            student.Id = nextId++;
            students.Add(student);
        }

        public void RemoveStudent(Student student)
        {
            students.Remove(student);
            student.Group.Students.Remove(student);
            student.Group = null;
        }
    }
}
