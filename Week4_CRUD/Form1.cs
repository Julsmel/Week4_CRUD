
using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.IO;
using System.Text;

namespace Week3_Prototype
{
    public partial class Form1 : Form
    {
        private readonly StudentRepository repository = new();

        private int selectedId = 0;
        private readonly string settingsPath =
    Path.Combine(
        Environment.GetFolderPath(
            Environment.SpecialFolder.ApplicationData),
        "LunaStudentManagement",
        "settings.txt");

        public Form1()
        {
            InitializeComponent();

            Shown += (s, e) =>
            {
                LoadStudents();
                LoadSettings();
            };
        }

        public Form1(string username) : this()
        {
            Text = "Student Management System - Updated | " +
                   username + " | v" +
                   Application.ProductVersion;
        }

        // Event handlers wired by the designer.
        private void btnAdd_Click(object? sender, EventArgs e) => AddStudent();

        private void btnUpdate_Click(object? sender, EventArgs e) => UpdateStudent();

        private void btnDelete_Click(object? sender, EventArgs e) => DeleteStudent();

        private void btnClear_Click(object? sender, EventArgs e) => ClearFields();

        private void btnSaveCourse_Click(object? sender, EventArgs e) => SaveSettings();

        private void btnExportCsv_Click(object? sender, EventArgs e) => ExportReport();

        // ============================
        // INPUT VALIDATION
        // ============================

        private bool ValidateInput(out int year)
        {
            year = 0;

            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                ShowWarning("Please enter the full name.");
                txtFullName.Focus();
                return false;
            }

            if (txtFullName.Text.Trim().Length > 100)
            {
                ShowWarning(
                    "Full name must not exceed 100 characters.");
                txtFullName.Focus();
                return false;
            }

            if (cboCourse.SelectedIndex == -1)
            {
                ShowWarning("Please select a course.");
                cboCourse.Focus();
                return false;
            }

            if (cboCourse.Text.Length > 20)
            {
                ShowWarning(
                    "Course must not exceed 20 characters.");
                return false;
            }

            if (!int.TryParse(txtYear.Text.Trim(), out year))
            {
                ShowWarning(
                    "Please enter a numeric year level.");
                txtYear.Focus();
                return false;
            }

            if (year < 1 || year > 4)
            {
                ShowWarning(
                    "Year level must be between 1 and 4.");
                txtYear.Focus();
                return false;
            }

            return true;
        }

        private Student GetStudent(int year)
        {
            return new Student
            {
                StudentId = selectedId,
                FullName = txtFullName.Text.Trim(),
                Course = cboCourse.Text,
                YearLevel = year
            };
        }

        // ============================
        // READ
        // ============================

        private void LoadStudents()
        {
            try
            {
                dgvStudents.DataSource = repository.GetAll();

                dgvStudents.Columns["StudentId"]?.HeaderText = "ID";
                dgvStudents.Columns["FullName"]?.HeaderText =
                    "Full Name";
                dgvStudents.Columns["YearLevel"]?.HeaderText =
                    "Year Level";

                dgvStudents.Columns["StudentId"]?.FillWeight = 40;
                dgvStudents.Columns["FullName"]?.FillWeight = 160;

                ClearFields();

                lblStatus.Text =
                    $"Status: {dgvStudents.Rows.Count} records loaded.";
            }
            catch (SqlException)
            {
                ShowDatabaseError();
            }
        }

        // ============================
        // CREATE
        // ============================

        private void AddStudent()
        {
            if (!ValidateInput(out int year))
                return;

            try
            {
                if (repository.Add(GetStudent(year)))
                {
                    LoadStudents();
                    MessageBox.Show(
                        "Student added successfully.",
                        "Success");

                    lblStatus.Text =
                        "Status: Student added successfully.";
                }
                else
                {
                    ShowWarning("Unable to add the student.");
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError();
            }
        }

        // ============================
        // UPDATE
        // ============================

        private void UpdateStudent()
        {
            if (selectedId == 0)
            {
                ShowWarning("Please select a student to update.");
                return;
            }

            if (!ValidateInput(out int year))
                return;

            try
            {
                if (repository.Update(GetStudent(year)))
                {
                    LoadStudents();
                    MessageBox.Show(
                        "Student updated successfully.",
                        "Success");

                    lblStatus.Text =
                        "Status: Student updated successfully.";
                }
                else
                {
                    ShowWarning(
                        "Student record was not found.");
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError();
            }
        }

        // ============================
        // DELETE
        // ============================

        private void DeleteStudent()
        {
            if (selectedId == 0)
            {
                ShowWarning("Please select a student to delete.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete this student?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (answer != DialogResult.Yes)
            {
                lblStatus.Text = "Status: Deletion canceled.";
                return;
            }

            try
            {
                if (repository.Delete(selectedId))
                {
                    LoadStudents();

                    MessageBox.Show(
                        "Student deleted successfully.",
                        "Success");

                    lblStatus.Text =
                        "Status: Student deleted successfully.";
                }
                else
                {
                    ShowWarning(
                        "Student record was not found.");
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError();
            }
        }

        // ============================
        // SELECT AND CLEAR
        // ============================

        private void SelectStudent(
            object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvStudents.Rows[e.RowIndex].DataBoundItem
                is Student student)
            {
                selectedId = student.StudentId;

                txtFullName.Text = student.FullName;
                cboCourse.SelectedItem = student.Course;
                txtYear.Text = student.YearLevel.ToString();

                lblStatus.Text =
                    $"Status: Selected Student ID {selectedId}";
            }
        }

        private void ClearFields()
        {
            selectedId = 0;
            txtFullName.Clear();
            cboCourse.SelectedIndex = -1;
            txtYear.Clear();
            dgvStudents.ClearSelection();
            txtFullName.Focus();

            lblStatus.Text = "Status: Ready";
        }

        // ============================
        // ERROR HANDLING
        // ============================

        private void SaveSettings()
        {
            if (cboCourse.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a course first.");
                return;
            }

            try
            {
                Directory.CreateDirectory(
                    Path.GetDirectoryName(settingsPath)!);

                File.WriteAllText(settingsPath, cboCourse.Text);

                lblStatus.Text = "Status: Course setting saved.";

                AppLogger.Log("INFO", "Course setting saved.");

                MessageBox.Show(
                    "Course setting saved successfully.");
            }
            catch (UnauthorizedAccessException)
            {
                AppLogger.Log("ERROR", "Settings access denied.");

                MessageBox.Show("Unable to access the settings folder.");
            }
            catch (IOException)
            {
                AppLogger.Log("ERROR", "Failed to save settings.");

                MessageBox.Show("Unable to save the settings file.");
            }
        }

        private void LoadSettings()
        {
            try
            {
                if (File.Exists(settingsPath))
                {
                    string savedCourse =
                        File.ReadAllText(settingsPath).Trim();

                    if (cboCourse.Items.Contains(savedCourse))
                    {
                        cboCourse.SelectedItem = savedCourse;

                        lblStatus.Text =
                            "Status: Saved course restored.";
                    }
                }
            }
            catch (UnauthorizedAccessException)
            {
                AppLogger.Log("ERROR", "Settings access denied.");

                MessageBox.Show("Unable to access saved settings.");
            }
            catch (IOException)
            {
                AppLogger.Log("ERROR", "Failed to load settings.");

                MessageBox.Show("Unable to load saved settings.");
            }
        }

        private string EscapeCsv(string value)
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        private void ExportReport()
        {
            using SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv",
                FileName = "Student_Report.csv",
                Title = "Export Student Report"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                var students = repository.GetAll();

                StringBuilder csv = new StringBuilder();

                csv.AppendLine(
                    "Student ID,Full Name,Course,Year Level");

                foreach (var student in students)
                {
                    csv.AppendLine(
                        $"{student.StudentId}," +
                        $"{EscapeCsv(student.FullName)}," +
                        $"{EscapeCsv(student.Course)}," +
                        $"{student.YearLevel}");
                }

                File.WriteAllText(
                    dialog.FileName,
                    csv.ToString(),
                    new UTF8Encoding(true));

                lblStatus.Text = "Status: Report exported successfully.";

                AppLogger.Log("INFO", "Student report exported.");

                MessageBox.Show(
                    "Student report exported successfully.",
                    "Export Report",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (UnauthorizedAccessException)
            {
                AppLogger.Log("ERROR", "Report access denied.");

                MessageBox.Show("Unable to access the selected folder.");
            }
            catch (IOException)
            {
                AppLogger.Log("ERROR", "Report export failed.");

                MessageBox.Show("Unable to save the report.");
            }
            catch (SqlException)
            {
                AppLogger.Log("ERROR", "Report database error.");

                MessageBox.Show("Unable to retrieve student records.");
            }
        }

        private void ShowWarning(string message)
        {
            MessageBox.Show(
                message,
                "Validation",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private void ShowDatabaseError()
        {
            MessageBox.Show(
                "Unable to access the database. " +
                "Please check the connection and try again.",
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

            lblStatus.Text = "Status: Database connection error.";
        }

        private void Form1_Load(object? sender, EventArgs e)
        {

        }

        private void lblCourse_Click(object sender, EventArgs e)
        {

        }
    }
}
