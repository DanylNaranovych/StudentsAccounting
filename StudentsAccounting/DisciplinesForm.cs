using StudentsAccounting.Models;
using StudentsAccounting.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentsAccounting
{
    public partial class DisciplinesForm : Form
    {
        private DisciplineService disciplineService;

        public DisciplinesForm(DisciplineService disciplineService)
        {
            InitializeComponent();
            this.disciplineService = disciplineService;
            RefreshDisciplinesList();
        }

        private void RefreshDisciplinesList()
        {
            lstDisciplines.Items.Clear();
            foreach (var discipline in disciplineService.GetDisciplines())
            {
                lstDisciplines.Items.Add(discipline);
            }
            btnRemove.Enabled = false;
        }

        private Discipline GetSelectedDiscipline()
        {
            if (lstDisciplines.SelectedIndex == -1)
                return null;
            return (Discipline)lstDisciplines.Items[lstDisciplines.SelectedIndex];
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtDisciplineName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Please enter a discipline name", "Input Required");
                return;
            }

            var discipline = new Discipline { Name = name };
            disciplineService.AddDiscipline(discipline);
            txtDisciplineName.Clear();
            RefreshDisciplinesList();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedDiscipline();
            if (selected != null)
            {
                disciplineService.RemoveDiscipline(selected);
                RefreshDisciplinesList();
            }
        }

        private void lstDisciplines_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnRemove.Enabled = GetSelectedDiscipline() != null;
        }

        private void txtDisciplineName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                btnAdd_Click(null, null);
                e.Handled = true;
            }
        }
    }
}
