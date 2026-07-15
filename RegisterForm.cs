using System;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace ePharmaTrack
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
            // Create database and Users table if it doesn't exist
            if (!File.Exists("users.db"))
            {
                SQLiteConnection.CreateFile("users.db");
                using (SQLiteConnection conn = new SQLiteConnection("Data Source=users.db;Version=3;"))
                {
                    conn.Open();
                    string sql = @"CREATE TABLE Users (
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    Username TEXT NOT NULL UNIQUE,
                                    Password TEXT NOT NULL
                                   )";
                    SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            // ✅ Basic validation
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter username and password.");
                return;
            }

            using (SQLiteConnection conn = new SQLiteConnection("Data Source=users.db;Version=3;"))
            {
                conn.Open();

                // ✅ Check if the username already exists
                using (SQLiteCommand checkCmd = new SQLiteCommand("SELECT COUNT(*) FROM Users WHERE Username=@u", conn))
                {
                    checkCmd.Parameters.AddWithValue("@u", username);
                    long exists = (long)checkCmd.ExecuteScalar();

                    if (exists > 0)
                    {
                        MessageBox.Show("Username already exists.");
                        return;
                    }
                }

                // ✅ Insert new user with Role field to satisfy NOT NULL constraint
                using (SQLiteCommand insertCmd = new SQLiteCommand(
                    "INSERT INTO Users (Username, Password, Role) VALUES (@u, @p, @r)", conn))
                {
                    insertCmd.Parameters.AddWithValue("@u", username);
                    insertCmd.Parameters.AddWithValue("@p", password);
                    insertCmd.Parameters.AddWithValue("@r", "User"); // 👈 Default role
                    insertCmd.ExecuteNonQuery();
                }

                conn.Close();
            }

            MessageBox.Show("Registration successful!");
            this.Close(); // Close the register form and return to login
        }



        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Open the Login form
            this.Hide();
            LoginForm loginForm = new LoginForm();
            loginForm.ShowDialog();
            this.Show();
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
