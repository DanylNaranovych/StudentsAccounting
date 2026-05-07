using StudentsAccounting.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace StudentsAccounting.Services
{
    public class GradeService
    {
        private int nextId = 0;
        public List<Grade> grades = new List<Grade>();

        public void AddGrade(Grade grade)
        {
            grade.Id = nextId++;
            grades.Add(grade);
        }

        public void RemoveGrade(Grade grade)
        {
            grades.Remove(grade);
        }

        public List<Grade> GetGradesByStudent(Student student)
        {
            return grades.Where(g => g.Student.Id == student.Id).ToList();
        }

        public Grade GetGrade(Student student, Discipline discipline)
        {
            return grades.FirstOrDefault(g => g.Student.Id == student.Id && g.Discipline.Id == discipline.Id);
        }

        public void UpdateGrade(Grade grade)
        {
            var existingGrade = GetGrade(grade.Student, grade.Discipline);
            if (existingGrade != null)
            {
                existingGrade.Score = grade.Score;
            }
            else
            {
                AddGrade(grade);
            }
        }
    }
}
