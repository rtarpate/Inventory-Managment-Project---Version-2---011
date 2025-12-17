using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Inventory_Managment_Project___Version_2___001
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            string username = UsernameTextBox.Text.Trim();
            string password = PasswordTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Please enter username and password.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            using SqlConnection conn = DataBase.GetConnection();
            conn.Open();

            string sql = @"
                SELECT PasswordHash
                FROM dbo.Users
                WHERE Username = @username";

            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@username", SqlDbType.NVarChar).Value = username;

            object result = cmd.ExecuteScalar();

            if (result == null)
            {
                ShowLoginError();
                return;
            }

            string storedHash = result.ToString();

            if (SecurityHelper.VerifyPassword(password, storedHash))
            {
               
                this.Hide();

              
                using (var menu = new MainMenuForm())
                {
                    menu.ShowDialog(); 
                }

               
                UsernameTextBox.Clear();
                PasswordTextBox.Clear();
                this.Show();
                UsernameTextBox.Focus();
            }
            else
            {
                ShowLoginError();
            }
        }

        private void ShowLoginError()
        {
            MessageBox.Show(
                "Invalid username or password.",
                "Login Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }

        private void ExitQuitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
