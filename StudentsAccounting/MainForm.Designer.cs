namespace StudentsAccounting
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            studentsToolStripMenuItem = new ToolStripMenuItem();
            miAddStudent = new ToolStripMenuItem();
            miAddGroup = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            miManageDisciplines = new ToolStripMenuItem();
            miManageGrades = new ToolStripMenuItem();
            btnAddStudent = new Button();
            lstStudents = new ListBox();
            labelStudents = new Label();
            btnRemoveStudent = new Button();
            btnEditStudent = new Button();
            btnManageGrades = new Button();
            btnEditGroup = new Button();
            btnRemoveGroup = new Button();
            labelGroups = new Label();
            lstGroups = new ListBox();
            btnAddGroup = new Button();
            btnManageDisciplines = new Button();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { studentsToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(515, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // studentsToolStripMenuItem
            // 
            studentsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { miAddStudent, miAddGroup, toolStripSeparator1, miManageDisciplines, miManageGrades });
            studentsToolStripMenuItem.Name = "studentsToolStripMenuItem";
            studentsToolStripMenuItem.Size = new Size(37, 20);
            studentsToolStripMenuItem.Text = "File";
            // 
            // miAddStudent
            // 
            miAddStudent.Name = "miAddStudent";
            miAddStudent.Size = new Size(140, 22);
            miAddStudent.Text = "Add Student";
            miAddStudent.Click += miAddStudent_Click;
            // 
            // miAddGroup
            // 
            miAddGroup.Name = "miAddGroup";
            miAddGroup.Size = new Size(140, 22);
            miAddGroup.Text = "Add Group";
            miAddGroup.Click += miAddGroup_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(137, 6);
            // 
            // miManageDisciplines
            // 
            miManageDisciplines.Name = "miManageDisciplines";
            miManageDisciplines.Size = new Size(140, 22);
            miManageDisciplines.Text = "Manage Disciplines";
            miManageDisciplines.Click += miManageDisciplines_Click;
            // 
            // miManageGrades
            // 
            miManageGrades.Name = "miManageGrades";
            miManageGrades.Size = new Size(140, 22);
            miManageGrades.Text = "Manage Grades";
            miManageGrades.Click += miManageGrades_Click;
            // 
            // btnAddStudent
            // 
            btnAddStudent.Location = new Point(190, 228);
            btnAddStudent.Name = "btnAddStudent";
            btnAddStudent.Size = new Size(100, 23);
            btnAddStudent.TabIndex = 1;
            btnAddStudent.Text = "Add Student";
            btnAddStudent.UseVisualStyleBackColor = true;
            btnAddStudent.Click += btnAddStudent_Click;
            // 
            // lstStudents
            // 
            lstStudents.FormattingEnabled = true;
            lstStudents.Location = new Point(12, 261);
            lstStudents.Name = "lstStudents";
            lstStudents.Size = new Size(491, 124);
            lstStudents.TabIndex = 2;
            lstStudents.SelectedIndexChanged += lstStudents_SelectedIndexChanged;
            lstStudents.DoubleClick += lstStudents_DoubleClick;
            // 
            // labelStudents
            // 
            labelStudents.AutoSize = true;
            labelStudents.Location = new Point(12, 236);
            labelStudents.Name = "labelStudents";
            labelStudents.Size = new Size(56, 15);
            labelStudents.TabIndex = 3;
            labelStudents.Text = "Students:";
            // 
            // btnRemoveStudent
            // 
            btnRemoveStudent.Enabled = false;
            btnRemoveStudent.Location = new Point(391, 228);
            btnRemoveStudent.Name = "btnRemoveStudent";
            btnRemoveStudent.Size = new Size(112, 23);
            btnRemoveStudent.TabIndex = 4;
            btnRemoveStudent.Text = "Remove Student";
            btnRemoveStudent.UseVisualStyleBackColor = true;
            btnRemoveStudent.Click += btnRemoveStudent_Click;
            // 
            // btnEditStudent
            // 
            btnEditStudent.Enabled = false;
            btnEditStudent.Location = new Point(296, 228);
            btnEditStudent.Name = "btnEditStudent";
            btnEditStudent.Size = new Size(89, 23);
            btnEditStudent.TabIndex = 5;
            btnEditStudent.Text = "Edit Student";
            btnEditStudent.UseVisualStyleBackColor = true;
            btnEditStudent.Click += btnEditStudent_Click;
            // 
            // btnManageGrades
            // 
            btnManageGrades.Enabled = false;
            btnManageGrades.Location = new Point(12, 391);
            btnManageGrades.Name = "btnManageGrades";
            btnManageGrades.Size = new Size(110, 23);
            btnManageGrades.TabIndex = 11;
            btnManageGrades.Text = "Manage Grades";
            btnManageGrades.UseVisualStyleBackColor = true;
            btnManageGrades.Click += btnManageGrades_Click;
            // 
            // btnEditGroup
            // 
            btnEditGroup.Enabled = false;
            btnEditGroup.Location = new Point(296, 33);
            btnEditGroup.Name = "btnEditGroup";
            btnEditGroup.Size = new Size(89, 23);
            btnEditGroup.TabIndex = 10;
            btnEditGroup.Text = "Edit Group";
            btnEditGroup.UseVisualStyleBackColor = true;
            btnEditGroup.Click += btnEditGroup_Click;
            // 
            // btnRemoveGroup
            // 
            btnRemoveGroup.Enabled = false;
            btnRemoveGroup.Location = new Point(391, 33);
            btnRemoveGroup.Name = "btnRemoveGroup";
            btnRemoveGroup.Size = new Size(112, 23);
            btnRemoveGroup.TabIndex = 9;
            btnRemoveGroup.Text = "Remove Group";
            btnRemoveGroup.UseVisualStyleBackColor = true;
            btnRemoveGroup.Click += btnRemoveGroup_Click;
            // 
            // labelGroups
            // 
            labelGroups.AutoSize = true;
            labelGroups.Location = new Point(12, 41);
            labelGroups.Name = "labelGroups";
            labelGroups.Size = new Size(48, 15);
            labelGroups.TabIndex = 8;
            labelGroups.Text = "Groups:";
            // 
            // lstGroups
            // 
            lstGroups.FormattingEnabled = true;
            lstGroups.Location = new Point(12, 66);
            lstGroups.Name = "lstGroups";
            lstGroups.Size = new Size(491, 124);
            lstGroups.TabIndex = 7;
            lstGroups.Click += lstGroups_Click;
            lstGroups.SelectedIndexChanged += lstGroups_SelectedIndexChanged;
            lstGroups.DoubleClick += lstGroups_DoubleClick;
            // 
            // btnAddGroup
            // 
            btnAddGroup.Location = new Point(190, 33);
            btnAddGroup.Name = "btnAddGroup";
            btnAddGroup.Size = new Size(100, 23);
            btnAddGroup.TabIndex = 6;
            btnAddGroup.Text = "Add Group";
            btnAddGroup.UseVisualStyleBackColor = true;
            btnAddGroup.Click += btnAddGroup_Click;
            // 
            // btnManageDisciplines
            // 
            btnManageDisciplines.Location = new Point(353, 391);
            btnManageDisciplines.Name = "btnManageDisciplines";
            btnManageDisciplines.Size = new Size(150, 23);
            btnManageDisciplines.TabIndex = 12;
            btnManageDisciplines.Text = "Manage Disciplines";
            btnManageDisciplines.UseVisualStyleBackColor = true;
            btnManageDisciplines.Click += btnManageDisciplines_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(515, 425);
            Controls.Add(btnManageDisciplines);
            Controls.Add(btnManageGrades);
            Controls.Add(btnEditGroup);
            Controls.Add(btnRemoveGroup);
            Controls.Add(labelGroups);
            Controls.Add(lstGroups);
            Controls.Add(btnAddGroup);
            Controls.Add(btnEditStudent);
            Controls.Add(btnRemoveStudent);
            Controls.Add(labelStudents);
            Controls.Add(lstStudents);
            Controls.Add(btnAddStudent);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "MainForm";
            Text = "Students";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem studentsToolStripMenuItem;
        private ToolStripMenuItem miAddStudent;
        private Button btnAddStudent;
        private ListBox lstStudents;
        private Label labelStudents;
        private Button btnRemoveStudent;
        private Button btnEditStudent;
        private Button btnManageGrades;
        private Button btnEditGroup;
        private Button btnRemoveGroup;
        private Label labelGroups;
        private ListBox lstGroups;
        private Button btnAddGroup;
        private Button btnManageDisciplines;
        private ToolStripMenuItem miAddGroup;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem miManageDisciplines;
        private ToolStripMenuItem miManageGrades;
    }
}
