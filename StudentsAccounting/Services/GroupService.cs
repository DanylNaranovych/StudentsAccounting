using StudentsAccounting.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentsAccounting.Services
{
    public class GroupService
    {
        private int nextId = 0;
        public List<Group> Groups = new List<Group>();

        public void AddGroup(Group Group)
        {
            Group.Id = nextId++;
            Groups.Add(Group);
        }

        public void RemoveGroup(Group Group)
        {
            Groups.Remove(Group);
        }
    }
}
