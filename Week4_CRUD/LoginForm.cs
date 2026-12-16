
using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Week3_Prototype
{
    public partial class LoginForm : Form
    {
        private readonly AuthRepository auth = new();

        private bool setupMode;

        public string SignedInUser { get; private set; } = "";

        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object? sender, EventArgs e)
        {
            try
            {
                // Checked after the form is created so the designer can open
                // the form even when SQL Server is not available.
                setupMode = !auth.HasUsers();

                if (setupMode)
                {
                    lblTitle.Text = "Create Account";
                    btnLogin.Text = "Create Account";
                }
            }
            catch (SqlException ex)
            {
                AppLogger.Log(
                    "ERROR",
                    "Authentication database error: " + ex.Message);

                MessageBox.Show(
                    "Unable to access the database. Please check your connection.\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoginClick(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrEmpty(password))
            {
                MessageBox.Show(
                    "Please enter your username and password.");
                return;
            }

            try
            {
                if (setupMode)
                {
                    if (password.Length < 12)
                    {
                        MessageBox.Show(
                            "Password must contain at least 12 characters.");
                        return;
                    }

                    if (auth.HasUsers())
                    {
                        MessageBox.Show(
                            "An account already exists. Restart the application.");
                        Close();
                        return;
                    }

                    if (auth.CreateUser(username, password))
                    {
                        AppLogger.Log("INFO", "Initial account created.");

                        MessageBox.Show(
                            "Account created successfully. Please restart and sign in.");

                        Close();
                    }

                    return;
                }

                if (auth.Authenticate(username, password))
                {
                    SignedInUser = username;

                    AppLogger.Log("INFO",
                        $"Successful login: {username}");

                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    AppLogger.Log("WARNING",
                        $"Failed login: {username}");

                    MessageBox.Show(
                        "Invalid username or password.",
                        "Login Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (SqlException)
            {
                AppLogger.Log("ERROR", "Authentication database error.");

                MessageBox.Show(
                    "Unable to access the database. Please check your connection.");
            }
        }
    }
}
