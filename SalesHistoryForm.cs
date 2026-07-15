using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace ePharmaTrack
{
    public partial class SalesHistoryForm : Form
    {
        public SalesHistoryForm()
        {
            InitializeComponent();
            LoadSalesHistory();
        }

        /// <summary>
        /// Load sales history from sales.db into the DataGridView.
        /// </summary>
        private void LoadSalesHistory()
        {
            string salesDbPath = "sales.db";
            if (!File.Exists(salesDbPath))
            {
                MessageBox.Show("No sales database found.");
                return;
            }

            using (var conn = new SQLiteConnection($"Data Source={salesDbPath};Version=3;"))
            {
                conn.Open();
                string sql = @"SELECT 
                                MedicineName AS 'Medicine', 
                                Quantity AS 'Quantity', 
                                UnitPrice AS 'Unit Price',
                                TotalAmount AS 'Total',
                                DateSold AS 'Date'
                               FROM SalesTransactions 
                               ORDER BY DateSold DESC";

                using (var adapter = new SQLiteDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvSalesHistory.DataSource = dt;
                }
            }
        }

        /// <summary>
        /// Export current inventory from pharmacy.db to CSV.
        /// </summary>
        private void btnExportInventory_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog()
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = "Inventory.csv"
            })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (var conn = new SQLiteConnection("Data Source=pharmacy.db;Version=3;"))
                    {
                        conn.Open();
                        string sql = "SELECT Name, Quantity, Expiry, Price FROM Medicines";
                        using (var cmd = new SQLiteCommand(sql, conn))
                        using (var reader = cmd.ExecuteReader())
                        using (var writer = new StreamWriter(sfd.FileName))
                        {
                            writer.WriteLine("Name,Quantity,Expiry,Price");
                            while (reader.Read())
                            {
                                writer.WriteLine($"{reader["Name"]},{reader["Quantity"]},{reader["Expiry"]},{reader["Price"]}");
                            }
                        }
                    }
                    MessageBox.Show("Inventory exported successfully!");
                }
            }
        }

        /// <summary>
        /// Export sales transactions from sales.db to CSV.
        /// </summary>
        private void btnExportSales_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog()
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = "Sales.csv"
            })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string salesDbPath = "sales.db";
                    if (!File.Exists(salesDbPath))
                    {
                        MessageBox.Show("No sales database found.");
                        return;
                    }

                    using (var conn = new SQLiteConnection($"Data Source={salesDbPath};Version=3;"))
                    {
                        conn.Open();
                        string sql = "SELECT MedicineName, Quantity, UnitPrice, TotalAmount, DateSold FROM SalesTransactions";
                        using (var cmd = new SQLiteCommand(sql, conn))
                        using (var reader = cmd.ExecuteReader())
                        using (var writer = new StreamWriter(sfd.FileName))
                        {
                            writer.WriteLine("Medicine,Quantity,UnitPrice,Total,Date");
                            while (reader.Read())
                            {
                                writer.WriteLine($"{reader["MedicineName"]},{reader["Quantity"]},{reader["UnitPrice"]},{reader["TotalAmount"]},{reader["DateSold"]}");
                            }
                        }
                    }
                    MessageBox.Show("Sales exported successfully!");
                }
            }
        }
    }
}
