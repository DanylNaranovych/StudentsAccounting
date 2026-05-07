using StudentsAccounting.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentsAccounting.Services
{
    public class DisciplineService
    {
        private int nextId = 0;
        public List<Discipline> disciplines = new List<Discipline>();

        public void AddDiscipline(Discipline discipline)
        {
            discipline.Id = nextId++;
            disciplines.Add(discipline);
        }

        public void RemoveDiscipline(Discipline discipline)
        {
            disciplines.Remove(discipline);
        }

        public List<Discipline> GetDisciplines()
        {
            return disciplines;
        }
    }
}
