using StudentsAccounting.Models;
using StudentsAccounting.Services;
using System.ComponentModel;

namespace StudentsAccounting
{
    public partial class MainForm : Form
    {
        private StudentService studentService = new StudentService();
        private GroupService groupService = new GroupService();
        private DisciplineService disciplineService = new DisciplineService();
        private GradeService gradeService = new GradeService();

        public MainForm()
        {
            InitializeComponent();
        }

        private void AddStudent()
        {
            var editForm = new EditStudentForm(null, groupService.Groups);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                var student = editForm.Student;
                studentService.AddStudent(student);
                RefreshStudentList();
            }
        }

        private Student GetSelectedStudent()
        {
            if (lstStudents.SelectedIndex == -1)
                return null;
            var student = (Student)lstStudents.Items[lstStudents.SelectedIndex];
            return student;
        }

        private void EditStudent()
        {
            var editForm = new EditStudentForm(GetSelectedStudent(), groupService.Groups);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                var student = editForm.Student;
                RefreshStudentList();
            }
        }

        private void RefreshStudentList()
        {
            lstStudents.Items.Clear();
            var studentList = studentService.students;
            var selectedGroup = GetSelectedGroup();
            if (selectedGroup != null)
            {
                studentList = selectedGroup.Students;
            }
            foreach (var student in studentList)
            {
                lstStudents.Items.Add(student);
            }
            btnRemoveStudent.Enabled = false;
            btnEditStudent.Enabled = false;
            btnManageGrades.Enabled = false;
        }


        private void AddGroup()
        {
            var editForm = new EditGroupForm(null);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                var group = editForm.Group;
                groupService.AddGroup(group);
                RefreshGroupList();
            }
        }

        private void RefreshGroupList()
        {
            lstGroups.Items.Clear();
            foreach (var group in groupService.Groups)
            {
                lstGroups.Items.Add(group);
            }
            btnRemoveGroup.Enabled = false;
            btnEditGroup.Enabled = false;
        }

        private Group GetSelectedGroup()
        {
            if (lstGroups.SelectedIndex == -1)
                return null;
            var group = (Group)lstGroups.Items[lstGroups.SelectedIndex];
            return group;
        }

        private void EditGroup()
        {
            var editForm = new EditGroupForm(GetSelectedGroup());
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                var group = editForm.Group;
                RefreshGroupList();
            }
        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            AddStudent();
        }

        private void miAddStudent_Click(object sender, EventArgs e)
        {
            AddStudent();
        }

        private void btnRemoveStudent_Click(object sender, EventArgs e)
        {
            studentService.RemoveStudent(GetSelectedStudent());
            RefreshStudentList();
        }

        private void btnEditStudent_Click(object sender, EventArgs e)
        {
            EditStudent();
        }

        private void lstStudents_DoubleClick(object sender, EventArgs e)
        {
            EditStudent();
        }

        private void lstStudents_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (GetSelectedStudent() != null)
            {
                btnRemoveStudent.Enabled = true;
                btnEditStudent.Enabled = true;
                btnManageGrades.Enabled = true;
            }
            else
            {
                btnRemoveStudent.Enabled = false;
                btnEditStudent.Enabled = false;
                btnManageGrades.Enabled = false;
            }
        }

        private void miAddGroup_Click(object sender, EventArgs e)
        {
            AddGroup();
        }

        private void btnAddGroup_Click(object sender, EventArgs e)
        {
            AddGroup();
        }

        private void btnEditGroup_Click(object sender, EventArgs e)
        {
            EditGroup();
        }

        private void lstGroups_DoubleClick(object sender, EventArgs e)
        {
            EditGroup();
        }

        private void lstGroups_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (GetSelectedGroup() != null)
            {
                btnRemoveGroup.Enabled = true;
                btnEditGroup.Enabled = true;
            }
            else
            {
                btnRemoveGroup.Enabled = false;
                btnEditGroup.Enabled = false;
            }
        }

        private void btnRemoveGroup_Click(object sender, EventArgs e)
        {
            groupService.RemoveGroup(GetSelectedGroup());
            RefreshGroupList();
            RefreshStudentList();
        }

        private void lstGroups_Click(object sender, EventArgs e)
        {
            RefreshStudentList();
        }

        private void ManageDisciplines()
        {
            var form = new DisciplinesForm(disciplineService);
            form.ShowDialog();
        }

        private void ManageStudentGrades()
        {
            var student = GetSelectedStudent();
            if (student == null)
            {
                MessageBox.Show("Please select a student", "No Student Selected");
                return;
            }

            var form = new StudentGradesForm(student, disciplineService, gradeService);
            form.ShowDialog();
        }

        private void btnManageGrades_Click(object sender, EventArgs e)
        {
            ManageStudentGrades();
        }

        private void btnManageDisciplines_Click(object sender, EventArgs e)
        {
            ManageDisciplines();
        }

        private void miManageDisciplines_Click(object sender, EventArgs e)
        {
            ManageDisciplines();
        }

        private void miManageGrades_Click(object sender, EventArgs e)
        {
            ManageStudentGrades();
        }
    }
}
