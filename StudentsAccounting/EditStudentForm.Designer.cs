namespace StudentsAccounting
{
    partial class EditStudentForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labeFirstlName = new Label();
            txtFirstName = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            txtLastName = new TextBox();
            labelLastName = new Label();
            cmbGroup = new ComboBox();
            labelGroup = new Label();
            SuspendLayout();
            // 
            // labeFirstlName
            // 
            labeFirstlName.AutoSize = true;
            labeFirstlName.Location = new Point(12, 21);
            labeFirstlName.Name = "labeFirstlName";
            labeFirstlName.Size = new Size(64, 15);
            labeFirstlName.TabIndex = 0;
            labeFirstlName.Text = "First Name";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(82, 18);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(201, 23);
            txtFirstName.TabIndex = 1;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(106, 139);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 2;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(208, 139);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(82, 57);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(201, 23);
            txtLastName.TabIndex = 5;
            // 
            // labelLastName
            // 
            labelLastName.AutoSize = true;
            labelLastName.Location = new Point(12, 60);
            labelLastName.Name = "labelLastName";
            labelLastName.Size = new Size(63, 15);
            labelLastName.TabIndex = 4;
            labelLastName.Text = "Last Name";
            // 
            // cmbGroup
            // 
            cmbGroup.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGroup.FormattingEnabled = true;
            cmbGroup.Location = new Point(82, 98);
            cmbGroup.Name = "cmbGroup";
            cmbGroup.Size = new Size(201, 23);
            cmbGroup.TabIndex = 6;
            // 
            // labelGroup
            // 
            labelGroup.AutoSize = true;
            labelGroup.Location = new Point(12, 106);
            labelGroup.Name = "labelGroup";
            labelGroup.Size = new Size(40, 15);
            labelGroup.TabIndex = 7;
            labelGroup.Text = "Group";
            // 
            // EditStudentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(311, 190);
            Controls.Add(labelGroup);
            Controls.Add(cmbGroup);
            Controls.Add(txtLastName);
            Controls.Add(labelLastName);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtFirstName);
            Controls.Add(labeFirstlName);
            Name = "EditStudentForm";
            Text = "EditStudentForm";
            Load += EditStudentForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labeFirstlName;
        private TextBox txtFirstName;
        private Button btnSave;
        private Button btnCancel;
        private TextBox txtLastName;
        private Label labelLastName;
        private ComboBox cmbGroup;
        private Label labelGroup;
    }
}