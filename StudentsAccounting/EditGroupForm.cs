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
    public partial class EditGroupForm : Form
    {
        public Group Group { get; private set; }
        public EditGroupForm(Group exsting)
        {
            InitializeComponent();
            if (exsting == null)
            {
                this.Text = "Create New Group";
                Group = new Group();
            }
            else
            {
                Group = exsting;
                this.Text = $"Edit Group: {Group}";
            }
        }

        private bool Validate()
        {
            if (String.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter Group Name");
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
            Group.Name = txtName.Text;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void EditStudentForm_Load(object sender, EventArgs e)
        {
            txtName.Text = Group.Name;
        }
    }
}
