
using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Week3_Prototype
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                Db.EnsureReady();

                using var login = new LoginForm();

                if (login.ShowDialog() == DialogResult.OK)
                {
                    Application.Run(
                        new Form1(login.SignedInUser));
                }
            }
            catch (SqlException ex)
            {
                AppLogger.Log(
                    "ERROR",
                    "Database startup failed: " + ex.Message);

                MessageBox.Show(
                    "Unable to connect to the database.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
