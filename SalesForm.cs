using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Windows.Forms;


namespace ePharmaTrack
{
    public partial class printDocumentReceipt : Form
    {
        public printDocumentReceipt()
        {
            InitializeComponent();
            EnsureSalesDbExists();
            LoadMedicines();
        }
        private void UpdateTotalAmount()
        {
            if (cart == null || cart.Count == 0)
            {
                lblTotal.Text = "Total: ₦0.00";
                return;
            }

            double total = cart.Sum(item => item.UnitPrice * item.Quantity);
            lblTotal.Text = $"Total: ₦{total:N2}";
        }
        private string receiptText = "";

        // ✅ Ensure sales.db exists and SalesTransactions table is ready
        private void EnsureSalesDbExists()
        {
            string salesDbPath = "sales.db";
            if (!File.Exists(salesDbPath))
            {
                SQLiteConnection.CreateFile(salesDbPath);
            }

            using (var conn = new SQLiteConnection($"Data Source={salesDbPath};Version=3;"))
            {
                conn.Open();
                string createTable = @"
                    CREATE TABLE IF NOT EXISTS SalesTransactions (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        MedicineName TEXT,
                        Quantity INTEGER,
                        UnitPrice REAL,
                        TotalAmount REAL,
                        DateSold TEXT
                    );";
                using (var cmd = new SQLiteCommand(createTable, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ✅ Load medicines from pharmacy.db
        private void LoadMedicines()
        {
            cbMedicines.Items.Clear();
            using (var conn = new SQLiteConnection("Data Source=pharmacy.db;Version=3;"))
            {
                conn.Open();
                string sql = "SELECT Name FROM Medicines";
                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cbMedicines.Items.Add(reader["Name"].ToString());
                    }
                }
            }
        }

        // ✅ Record a single sale
        private void btnRecordSale_Click(object sender, EventArgs e)
        {
            if (cbMedicines.SelectedItem == null || numQuantity.Value <= 0)
            {
                MessageBox.Show("Select a medicine and enter a quantity.");
                return;
            }

            string medicineName = cbMedicines.SelectedItem.ToString();
            int quantity = (int)numQuantity.Value;

            // Check stock and deduct from pharmacy.db
            double unitPrice = 0.0;
            using (var conn = new SQLiteConnection("Data Source=pharmacy.db;Version=3;"))
            {
                conn.Open();

                // Check stock
                string checkSql = "SELECT Quantity, Price FROM Medicines WHERE Name=@name";
                using (var cmd = new SQLiteCommand(checkSql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", medicineName);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            MessageBox.Show("Medicine not found.");
                            return;
                        }

                        int currentQty = Convert.ToInt32(reader["Quantity"]);
                        unitPrice = Convert.ToDouble(reader["Price"]);

                        if (quantity > currentQty)
                        {
                            MessageBox.Show("Not enough stock.");
                            return;
                        }
                    }
                }

                // Deduct stock
                string updateSql = "UPDATE Medicines SET Quantity = Quantity - @qty WHERE Name=@name";
                using (var updateCmd = new SQLiteCommand(updateSql, conn))
                {
                    updateCmd.Parameters.AddWithValue("@qty", quantity);
                    updateCmd.Parameters.AddWithValue("@name", medicineName);
                    updateCmd.ExecuteNonQuery();
                }
            }

            // Insert sale into sales.db
            double totalAmount = unitPrice * quantity;
            using (var conn = new SQLiteConnection("Data Source=sales.db;Version=3;"))
            {
                conn.Open();
                string insertSql = @"
                    INSERT INTO SalesTransactions 
                    (MedicineName, Quantity, UnitPrice, TotalAmount, DateSold)
                    VALUES (@m, @q, @p, @t, @d)";
                using (var cmd = new SQLiteCommand(insertSql, conn))
                {
                    cmd.Parameters.AddWithValue("@m", medicineName);
                    cmd.Parameters.AddWithValue("@q", quantity);
                    cmd.Parameters.AddWithValue("@p", unitPrice);
                    cmd.Parameters.AddWithValue("@t", totalAmount);
                    cmd.Parameters.AddWithValue("@d", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show(
                $"Sale recorded!\n\nMedicine: {medicineName}\nQty: {quantity}\nTotal: {totalAmount:C}",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            this.Close();
        }
        public class CartItem
        {
            public string Medicine { get; set; }
            public int Quantity { get; set; }
            public double UnitPrice { get; set; }
        }

        private List<CartItem> cart = new List<CartItem>();


        // ✅ View Sales History
        private void btnViewSales_Click(object sender, EventArgs e)
        {
            var historyForm = new SalesHistoryForm();
            historyForm.ShowDialog();
        }

        // 🔜 Placeholder for Add-to-Cart (future feature)
        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (cbMedicines.SelectedItem == null || numQuantity.Value <= 0)
            {
                MessageBox.Show("Select a medicine and enter a quantity.");
                return;
            }

            string medicineName = cbMedicines.SelectedItem.ToString();
            int quantity = (int)numQuantity.Value;
            double unitPrice = 0.0;

            // Get price
            using (var conn = new SQLiteConnection("Data Source=pharmacy.db;Version=3;"))
            {
                conn.Open();
                string priceSql = "SELECT Price FROM Medicines WHERE Name=@name";
                using (var priceCmd = new SQLiteCommand(priceSql, conn))
                {
                    priceCmd.Parameters.AddWithValue("@name", medicineName);
                    object priceResult = priceCmd.ExecuteScalar();
                    if (priceResult != null)
                        unitPrice = Convert.ToDouble(priceResult);
                }
            }

            cart.Add(new CartItem
            {
                Medicine = medicineName,
                Quantity = quantity,
                UnitPrice = unitPrice
            });

            // ✅ Refresh DataGridView
            dgvCart.DataSource = null;
            dgvCart.DataSource = cart;
            UpdateTotalAmount();
        }



        // 🔜 Placeholder for Checkout (future feature)
        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0)
            {
                MessageBox.Show("Cart is empty!");
                return;
            }

            using (var conn = new SQLiteConnection("Data Source=sales.db;Version=3;"))
            {
                conn.Open();

                foreach (var item in cart)
                {
                    double total = item.UnitPrice * item.Quantity;
                    var sb = new System.Text.StringBuilder();
                    sb.AppendLine("     ePharmaTrack Pharmacy");
                    sb.AppendLine("       Sales Receipt");
                    sb.AppendLine("---------------------------------");
                    sb.AppendLine($"Date: {DateTime.Now}");
                    sb.AppendLine("---------------------------------");
                    foreach (var Cartitem in cart)
                    {
                        sb.AppendLine($"{Cartitem.Medicine} x{Cartitem.Quantity} @ {Cartitem.UnitPrice:C}");
                    }
                    sb.AppendLine("---------------------------------");
                    sb.AppendLine($"TOTAL: {total:C}");
                    sb.AppendLine("Thank you for your purchase!");
                    sb.AppendLine("---------------------------------");

                    receiptText = sb.ToString();

                    // Show preview and print
                    printPreviewDialogReceipt.Document = printDocument;
                    printPreviewDialogReceipt.ShowDialog();
                    string insertSql = @"INSERT INTO SalesTransactions 
                                (MedicineName, Quantity, UnitPrice, TotalAmount, DateSold)
                                VALUES (@m, @q, @p, @t, @d)";
                    using (var insertCmd = new SQLiteCommand(insertSql, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@m", item.Medicine);
                        insertCmd.Parameters.AddWithValue("@q", item.Quantity);
                        insertCmd.Parameters.AddWithValue("@p", item.UnitPrice);
                        insertCmd.Parameters.AddWithValue("@t", total);
                        insertCmd.Parameters.AddWithValue("@d", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        insertCmd.ExecuteNonQuery();
                    }

                    // Deduct stock from pharmacy.db
                    using (var stockConn = new SQLiteConnection("Data Source=pharmacy.db;Version=3;"))
                    {
                        stockConn.Open();
                        string updateSql = "UPDATE Medicines SET Quantity = Quantity - @qty WHERE Name = @name";
                        using (var updateCmd = new SQLiteCommand(updateSql, stockConn))
                        {
                            updateCmd.Parameters.AddWithValue("@qty", item.Quantity);
                            updateCmd.Parameters.AddWithValue("@name", item.Medicine);
                            updateCmd.ExecuteNonQuery();
                        }
                    }
                }
            }

            cart.Clear();
            dgvCart.DataSource = null;
            UpdateTotalAmount();
            MessageBox.Show("Checkout complete!");
        }


        private void SalesForm_Load(object sender, EventArgs e)
        {
            EnsureSalesDbExists();
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            e.Graphics.DrawString(receiptText, new Font("Consolas", 10), Brushes.Black, new PointF(10, 10));
        }

        private void btnPrintReceipt_Click(object sender, EventArgs e)
        {

        }

        private void dgvCart_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
