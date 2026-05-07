using StudentsAccounting.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace StudentsAccounting
{
    public partial class EditStudentForm : Form
    {
        public Student Student { get; private set; }

        private List<Group> Groups;

        public EditStudentForm(Student exsting, List<Group> groups)
        {
            InitializeComponent();
            if (exsting == null)
            {
                this.Text = "Create New Student";
                Student = new Student();
            }
            else
            {
                Student = exsting;
                this.Text = $"Edit Student: {Student}";
            }

            Groups = groups;
        }

        private bool Validate()
        {
            if (String.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Please enter First Name");
                return false;
            }
            if (String.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Please enter Last Name");
                return false;
            }
            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!Validate())
            {
                return;
            }
            Student.FirstName = txtFirstName.Text;
            Student.LastName = txtLastName.Text;
            var group = (Group)cmbGroup.SelectedValue;
            
            if (group != null && !group.Students.Contains(Student))
            {
                if (Student.Group != null && Student.Group != group)
                {
                    //Remove from old group
                    Student.Group.Students.Remove(Student);
                }
                //Set new group
                Student.Group = group;
                //Add to new group
                group.Students.Add(Student);
            }
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void EditStudentForm_Load(object sender, EventArgs e)
        {
            txtFirstName.Text = Student.FirstName;
            txtLastName.Text = Student.LastName;
            cmbGroup.DataSource = Groups;
            if (Student.Group != null)
            {
                cmbGroup.SelectedItem = Student.Group;
            }
        }
    }
}
