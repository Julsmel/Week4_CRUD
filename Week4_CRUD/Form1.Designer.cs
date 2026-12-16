#nullable disable

namespace Week3_Prototype
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel header;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblCourse;
        private System.Windows.Forms.ComboBox cboCourse;
        private System.Windows.Forms.Label lblYearLevel;
        private System.Windows.Forms.TextBox txtYear;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblRecords;
        private System.Windows.Forms.DataGridView dgvStudents;
        private System.Windows.Forms.Label lblStatus;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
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
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            header = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblCourse = new Label();
            cboCourse = new ComboBox();
            lblYearLevel = new Label();
            txtYear = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            lblRecords = new Label();
            dgvStudents = new DataGridView();
            lblStatus = new Label();
            header.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // header
            // 
            header.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            header.BackColor = Color.Navy;
            header.Controls.Add(lblTitle);
            header.Controls.Add(lblSubtitle);
            header.Location = new Point(2, -2);
            header.Name = "header";
            header.Size = new Size(681, 112);
            header.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(146, 11);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(336, 42);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Student Management";
            // 
            // lblSubtitle
            // 
            lblSubtitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSubtitle.AutoSize = true;
            lblSubtitle.ForeColor = Color.White;
            lblSubtitle.Location = new Point(191, 67);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(245, 19);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Manage and organize student records.";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.ForeColor = Color.FromArgb(73, 54, 95);
            lblFullName.Location = new Point(43, 130);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(70, 19);
            lblFullName.TabIndex = 1;
            lblFullName.Text = "Full Name";
            // 
            // txtFullName
            // 
            txtFullName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtFullName.Location = new Point(43, 152);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(592, 25);
            txtFullName.TabIndex = 0;
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.ForeColor = Color.FromArgb(73, 54, 95);
            lblCourse.Location = new Point(43, 199);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(52, 19);
            lblCourse.TabIndex = 2;
            lblCourse.Text = "Course";
            lblCourse.Click += lblCourse_Click;
            // 
            // cboCourse
            // 
            cboCourse.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCourse.Items.AddRange(new object[] { "BSIT", "BSCS", "BSIS", "BSBA", "BSED", "BEED" });
            cboCourse.Location = new Point(43, 221);
            cboCourse.Name = "cboCourse";
            cboCourse.Size = new Size(280, 25);
            cboCourse.TabIndex = 1;
            // 
            // lblYearLevel
            // 
            lblYearLevel.AutoSize = true;
            lblYearLevel.ForeColor = Color.FromArgb(73, 54, 95);
            lblYearLevel.Location = new Point(364, 199);
            lblYearLevel.Name = "lblYearLevel";
            lblYearLevel.Size = new Size(70, 19);
            lblYearLevel.TabIndex = 3;
            lblYearLevel.Text = "Year Level";
            // 
            // txtYear
            // 
            txtYear.Location = new Point(364, 221);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(271, 25);
            txtYear.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Blue;
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(43, 279);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(126, 31);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Add Student";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.Green;
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(193, 279);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(126, 31);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(255, 128, 128);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(509, 279);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(126, 31);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Gray;
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(346, 279);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(126, 31);
            btnClear.TabIndex = 6;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // lblRecords
            // 
            lblRecords.AutoSize = true;
            lblRecords.ForeColor = Color.FromArgb(64, 64, 64);
            lblRecords.Location = new Point(43, 329);
            lblRecords.Name = "lblRecords";
            lblRecords.Size = new Size(109, 19);
            lblRecords.TabIndex = 7;
            lblRecords.Text = "Student Records";
            // 
            // dgvStudents
            // 
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AllowUserToDeleteRows = false;
            dgvStudents.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.BackgroundColor = Color.White;
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = Color.FromArgb(232, 223, 242);
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle9.ForeColor = Color.FromArgb(73, 54, 95);
            dataGridViewCellStyle9.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.True;
            dgvStudents.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
            dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = SystemColors.Window;
            dataGridViewCellStyle10.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle10.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle10.SelectionBackColor = Color.FromArgb(120, 99, 156);
            dataGridViewCellStyle10.SelectionForeColor = Color.White;
            dataGridViewCellStyle10.WrapMode = DataGridViewTriState.False;
            dgvStudents.DefaultCellStyle = dataGridViewCellStyle10;
            dgvStudents.EnableHeadersVisualStyles = false;
            dgvStudents.Location = new Point(43, 360);
            dgvStudents.MultiSelect = false;
            dgvStudents.Name = "dgvStudents";
            dgvStudents.ReadOnly = true;
            dgvStudents.RowHeadersVisible = false;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.Size = new Size(592, 205);
            dgvStudents.TabIndex = 7;
            dgvStudents.CellClick += SelectStudent;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.ForeColor = Color.Green;
            lblStatus.Location = new Point(266, 586);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(266, 25);
            lblStatus.TabIndex = 10;
            lblStatus.Text = "Status: Ready";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(684, 620);
            Controls.Add(header);
            Controls.Add(lblFullName);
            Controls.Add(txtFullName);
            Controls.Add(lblCourse);
            Controls.Add(cboCourse);
            Controls.Add(lblYearLevel);
            Controls.Add(txtYear);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnClear);
            Controls.Add(lblRecords);
            Controls.Add(dgvStudents);
            Controls.Add(lblStatus);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(700, 500);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student Management System";
            Load += Form1_Load;
            header.ResumeLayout(false);
            header.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
