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
    public partial class StudentGradesForm : Form
    {
        private Student student;
        private DisciplineService disciplineService;
        private GradeService gradeService;
        private DataGridViewTextBoxColumn disciplineColumn;
        private DataGridViewTextBoxColumn gradeColumn;

        public StudentGradesForm(Student student, DisciplineService disciplineService, GradeService gradeService)
        {
            InitializeComponent();
            this.student = student;
            this.disciplineService = disciplineService;
            this.gradeService = gradeService;

            this.Text = $"Grades for {student.FirstName} {student.LastName}";
            lblStudentName.Text = $"Student: {student.FirstName} {student.LastName}";

            SetupDataGrid();
            LoadGrades();
        }

        private void SetupDataGrid()
        {
            dgvGrades.AutoGenerateColumns = false;
            dgvGrades.Columns.Clear();

            disciplineColumn = new DataGridViewTextBoxColumn();
            disciplineColumn.HeaderText = "Discipline";
            disciplineColumn.Name = "Discipline";
            disciplineColumn.ReadOnly = true;
            disciplineColumn.Width = 200;

            gradeColumn = new DataGridViewTextBoxColumn();
            gradeColumn.HeaderText = "Grade (1-5)";
            gradeColumn.Name = "Grade";
            gradeColumn.Width = 100;

            dgvGrades.Columns.Add(disciplineColumn);
            dgvGrades.Columns.Add(gradeColumn);

            dgvGrades.CellValidating += DgvGrades_CellValidating;
            dgvGrades.CellEndEdit += DgvGrades_CellEndEdit;
        }

        private void LoadGrades()
        {
            dgvGrades.Rows.Clear();

            foreach (var discipline in disciplineService.GetDisciplines())
            {
                var grade = gradeService.GetGrade(student, discipline);
                int gradeValue = grade?.Score ?? 0;

                dgvGrades.Rows.Add(discipline.Name, gradeValue);
                dgvGrades.Rows[dgvGrades.Rows.Count - 1].Tag = discipline;
            }
        }

        private void DgvGrades_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.ColumnIndex != dgvGrades.Columns["Grade"].Index)
                return;

            string input = e.FormattedValue.ToString();

            if (string.IsNullOrEmpty(input))
                return;

            if (!int.TryParse(input, out int score))
            {
                e.Cancel = true;
                dgvGrades.Rows[e.RowIndex].ErrorText = "Only numbers are allowed!";
                MessageBox.Show("Only numeric values are allowed in the Grade field!", "Invalid Input");
            }
            else if (score < 0 || score > 5)
            {
                e.Cancel = true;
                dgvGrades.Rows[e.RowIndex].ErrorText = "Grade must be between 0 and 5!";
                MessageBox.Show("Grade must be between 0 and 5!", "Invalid Input");
            }
            else
            {
                e.Cancel = false;
                dgvGrades.Rows[e.RowIndex].ErrorText = "";
            }
        }

        private void DgvGrades_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex != dgvGrades.Columns["Grade"].Index)
                return;

            dgvGrades.Rows[e.RowIndex].ErrorText = "";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (DataGridViewRow row in dgvGrades.Rows)
                {
                    if (row.IsNewRow) continue;

                    var discipline = (Discipline)row.Tag;
                    string cellValue = row.Cells["Grade"].Value?.ToString();

                    if (string.IsNullOrEmpty(cellValue))
                        continue;

                    if (!int.TryParse(cellValue, out int score))
                    {
                        MessageBox.Show($"Invalid input in row '{discipline.Name}': Only numbers (0-5) are allowed!", "Invalid Input");
                        return;
                    }

                    if (score < 0 || score > 5)
                    {
                        MessageBox.Show($"Invalid grade '{score}' for '{discipline.Name}': Grade must be between 0 and 5!", "Invalid Input");
                        return;
                    }

                    if (score > 0)
                    {
                        var grade = new Grade
                        {
                            Student = student,
                            Discipline = discipline,
                            Score = score
                        };
                        gradeService.UpdateGrade(grade);
                    }
                }

                MessageBox.Show("Grades saved successfully", "Success");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving grades: {ex.Message}", "Error");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
