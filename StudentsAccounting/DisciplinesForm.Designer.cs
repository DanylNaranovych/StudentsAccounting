namespace StudentsAccounting
{
    partial class DisciplinesForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lstDisciplines = new System.Windows.Forms.ListBox();
            this.txtDisciplineName = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // lstDisciplines
            this.lstDisciplines.FormattingEnabled = true;
            this.lstDisciplines.ItemHeight = 15;
            this.lstDisciplines.Location = new System.Drawing.Point(12, 60);
            this.lstDisciplines.Name = "lstDisciplines";
            this.lstDisciplines.Size = new System.Drawing.Size(360, 244);
            this.lstDisciplines.TabIndex = 0;
            this.lstDisciplines.SelectedIndexChanged += new System.EventHandler(this.lstDisciplines_SelectedIndexChanged);

            // txtDisciplineName
            this.txtDisciplineName.Location = new System.Drawing.Point(12, 30);
            this.txtDisciplineName.Name = "txtDisciplineName";
            this.txtDisciplineName.Size = new System.Drawing.Size(260, 23);
            this.txtDisciplineName.TabIndex = 1;
            this.txtDisciplineName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDisciplineName_KeyPress);

            // btnAdd
            this.btnAdd.Location = new System.Drawing.Point(278, 30);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(94, 23);
            this.btnAdd.TabIndex = 2;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // btnRemove
            this.btnRemove.Location = new System.Drawing.Point(298, 310);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(74, 23);
            this.btnRemove.TabIndex = 3;
            this.btnRemove.Text = "Remove";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);

            // label1
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(107, 15);
            this.label1.TabIndex = 4;
            this.label1.Text = "Discipline Name:";

            // DisciplinesForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(384, 345);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtDisciplineName);
            this.Controls.Add(this.lstDisciplines);
            this.Name = "DisciplinesForm";
            this.Text = "Manage Disciplines";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.ListBox lstDisciplines;
        private System.Windows.Forms.TextBox txtDisciplineName;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Label label1;
    }
}
