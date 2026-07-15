using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;


namespace ePharmaTrack
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            using (SQLiteConnection con = new SQLiteConnection("Data Source=users.db;Version=3;"))
            {
                con.Open();
                string sql = "SELECT Role FROM Users WHERE Username=@u AND Password=@p";
                using (SQLiteCommand cmd = new SQLiteCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);

                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        string role = result.ToString();
                        MessageBox.Show($"Login successful! Role: {role}");
                        this.Hide();
                        new Form1().Show();
                    }
                    else
                    {
                        MessageBox.Show("Invalid username or password.");
                    }
                }
            }
        }

        private void EnsureDatabase()
        {
            // If users.db doesn't exist, create it
            if (!File.Exists("users.db"))
            {
                SQLiteConnection.CreateFile("users.db");
            }

            using (var conn = new SQLiteConnection("Data Source=users.db;Version=3;"))
            {
                conn.Open();

                // Create the Users table if missing
                string createTable = @"
            CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Username TEXT NOT NULL UNIQUE,
                Password TEXT NOT NULL
            );";
                new SQLiteCommand(createTable, conn).ExecuteNonQuery();

                // Check if any users exist
                string countQuery = "SELECT COUNT(*) FROM Users";
                long userCount = (long)new SQLiteCommand(countQuery, conn).ExecuteScalar();

                // Seed an admin account if none exist
                if (userCount == 0)
                {
                    string insertAdmin = "INSERT INTO Users (Username, Password) VALUES ('admin', '1234')";
                    new SQLiteCommand(insertAdmin, conn).ExecuteNonQuery();
                }

                conn.Close();
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            EnsureDatabase();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Open the Register form
            this.Hide();
            RegisterForm registerForm = new RegisterForm();
            registerForm.ShowDialog();
            this.Show();
        }
    }
}
