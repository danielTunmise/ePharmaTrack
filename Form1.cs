using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;
using System.IO;

namespace ePharmaTrack
{
    public partial class Form1 : Form
    {
        int selectedMedicineId = -1;

        public Form1()
        {
            InitializeComponent();
        }
        private void CreateSalesTableIfNotExists()
        {
            using (var conn = new SQLiteConnection("Data Source=pharmacy.db;Version=3;"))
            {
                conn.Open();
                string sql = @"CREATE TABLE IF NOT EXISTS Sales (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        MedicineName TEXT NOT NULL,
                        QuantitySold INTEGER NOT NULL,
                        SaleDate TEXT NOT NULL
                       )";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void InitializeSalesDatabase()
        {
            // 1️⃣ Create the database file if it doesn't exist
            if (!File.Exists("sales.db"))
            {
                SQLiteConnection.CreateFile("sales.db");
            }

            // 2️⃣ Create the SalesTransactions table if it doesn't exist
            using (var conn = new SQLiteConnection("Data Source=sales.db;Version=3;"))
            {
                conn.Open();
                string sql = @"
            CREATE TABLE IF NOT EXISTS SalesTransactions (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                MedicineName TEXT NOT NULL,
                Quantity INTEGER NOT NULL,
                UnitPrice REAL NOT NULL,
                TotalAmount REAL NOT NULL,
                DateSold TEXT NOT NULL
            );
        ";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                conn.Close();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CreateSalesTableIfNotExists();
            CreateTableIfNotExists();
            LoadInventory();
            CheckForAlerts();
        }

        private string ConnString => "Data Source=pharmacy.db;Version=3;";

        private void CreateTableIfNotExists()
        {
            using (var conn = new SQLiteConnection(ConnString))
            {
                conn.Open();
                string sql = @"CREATE TABLE IF NOT EXISTS Medicines(
                                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                Name TEXT,
                                Quantity INTEGER,
                                Expiry TEXT,
                                Price REAL)";
                new SQLiteCommand(sql, conn).ExecuteNonQuery();
            }
        }

        private void LoadInventory()
        {
            dgvInventory.Rows.Clear();
            using (var conn = new SQLiteConnection(ConnString))
            {
                conn.Open();
                string sql = "SELECT * FROM Medicines";
                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    Console.WriteLine("Loading inventory...");
                    while (reader.Read())
                    {
                        Console.WriteLine($"{reader["Id"]}, {reader["Name"]}, {reader["Quantity"]}, {reader["Expiry"]}, {reader["Price"]}");
                        dgvInventory.Rows.Add(
                            reader["Id"],
                            reader["Name"],
                            reader["Quantity"],
                            reader["Expiry"],
                            reader["Price"]
                        );
                    }
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtQuantity.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity))
            {
                MessageBox.Show("Quantity must be a number.");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Price must be a number.");
                return;
            }

            using (var conn = new SQLiteConnection(ConnString))
            {
                conn.Open();
                string sql = "INSERT INTO Medicines(Name,Quantity,Expiry,Price) VALUES(@n,@q,@e,@p)";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@n", txtName.Text);
                    cmd.Parameters.AddWithValue("@q", quantity);
                    cmd.Parameters.AddWithValue("@e", dtpExpiry.Value.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@p", price);
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Medicine added!");
            LoadInventory();
        }


        private void dgvInventory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvInventory.Rows[e.RowIndex];
                selectedMedicineId = Convert.ToInt32(row.Cells["Id"].Value);

                txtName.Text = row.Cells[1].Value.ToString();
                txtQuantity.Text = row.Cells[2].Value.ToString();
                dtpExpiry.Value = DateTime.Parse(row.Cells[3].Value.ToString());
                txtPrice.Text = row.Cells[4].Value.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedMedicineId == -1)
            {
                MessageBox.Show("Please select a medicine to update.");
                return;
            }

            string name = txtName.Text;
            int quantity = int.Parse(txtQuantity.Text);
            string expiry = dtpExpiry.Value.ToString("yyyy-MM-dd");
            decimal price = decimal.Parse(txtPrice.Text);

            using (SQLiteConnection conn = new SQLiteConnection("Data Source=pharmacy.db;Version=3;"))
            {
                conn.Open();
                string sql = "UPDATE Medicines SET Name=@name, Quantity=@quantity, Expiry=@expiry, Price=@price WHERE Id=@id";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@quantity", quantity);
                cmd.Parameters.AddWithValue("@expiry", expiry);
                cmd.Parameters.AddWithValue("@price", price);
                cmd.Parameters.AddWithValue("@id", selectedMedicineId);

                cmd.ExecuteNonQuery();
                conn.Close();
            }

            MessageBox.Show("Medicine updated successfully!");
            LoadInventory();
            selectedMedicineId = -1;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedMedicineId == -1)
            {
                MessageBox.Show("Please select a medicine to delete.");
                return;
            }

            var confirm = MessageBox.Show("Are you sure you want to delete this medicine?",
                                          "Confirm Delete",
                                          MessageBoxButtons.YesNo,
                                          MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                using (SQLiteConnection conn = new SQLiteConnection("Data Source=pharmacy.db;Version=3;"))
                {
                    conn.Open();
                    string sql = "DELETE FROM Medicines WHERE Id=@id";
                    SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", selectedMedicineId);
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                MessageBox.Show("Medicine deleted successfully!");
                LoadInventory();
                selectedMedicineId = -1;
            }
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearch.Text.ToLower();

            foreach (DataGridViewRow row in dgvInventory.Rows)
            {
                if (row.IsNewRow) continue;

                // Column 1 is Name
                string name = row.Cells[1].Value.ToString().ToLower();
                row.Visible = name.Contains(search);
            }
        }
        private void btnShowExpired_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvInventory.Rows)
            {
                if (row.IsNewRow) continue;
                DateTime expiry = DateTime.Parse(row.Cells[3].Value.ToString());
                row.Visible = expiry < DateTime.Now;
            }
        }

        private void btnShowLowStock_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvInventory.Rows)
            {
                if (row.IsNewRow) continue;
                int qty = Convert.ToInt32(row.Cells[2].Value);
                row.Visible = qty <= 2;
            }
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvInventory.Rows)
            {
                if (row.IsNewRow) continue;
                row.Visible = true;
            }
        }

        private void txtSearch_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void btnShowExpired_Click_1(object sender, EventArgs e)
        {

        }

        private void btnShowLowStock_Click_1(object sender, EventArgs e)
        {

        }

        private void btnShowAll_Click_1(object sender, EventArgs e)
        {

        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            printDocumentReceipt sf = new printDocumentReceipt();
            sf.ShowDialog();
            LoadInventory();
        }

        private void btnSalesHistory_Click(object sender, EventArgs e)
        {
            SalesHistoryForm historyForm = new SalesHistoryForm();
            historyForm.ShowDialog();
        }

        private void CheckForAlerts()
        {
            using (var conn = new SQLiteConnection("Data Source=pharmacy.db;Version=3;"))
            {
                conn.Open();
                // Check expired medicines
                string expiredSql = "SELECT Name FROM Medicines WHERE date(Expiry) < date('now')";
                using (var expiredCmd = new SQLiteCommand(expiredSql, conn))
                using (var expiredReader = expiredCmd.ExecuteReader())
                {
                    if (expiredReader.HasRows)
                    {
                        string expiredList = "";
                        while (expiredReader.Read())
                        {
                            expiredList += $"{expiredReader["Name"]}\n";
                        }
                        MessageBox.Show($"⚠ The following medicines are expired:\n\n{expiredList}",
                            "Expired Medicines", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }

                // Check low stock
                string lowStockSql = "SELECT Name FROM Medicines WHERE Quantity <= 2";
                using (var lowCmd = new SQLiteCommand(lowStockSql, conn))
                using (var lowReader = lowCmd.ExecuteReader())
                {
                    if (lowReader.HasRows)
                    {
                        string lowStockList = "";
                        while (lowReader.Read())
                        {
                            lowStockList += $"{lowReader["Name"]}\n";
                        }
                        MessageBox.Show($"⚠ The following medicines are low on stock:\n\n{lowStockList}",
                            "Low Stock Alert", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

    }
}

