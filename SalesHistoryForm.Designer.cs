namespace ePharmaTrack
{
    partial class SalesHistoryForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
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
            this.dgvSalesHistory = new System.Windows.Forms.DataGridView();
            this.btnExportInventory = new System.Windows.Forms.Button();
            this.btnExportSales = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalesHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvSalesHistory
            // 
            this.dgvSalesHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSalesHistory.Dock = System.Windows.Forms.DockStyle.Left;
            this.dgvSalesHistory.Location = new System.Drawing.Point(0, 0);
            this.dgvSalesHistory.Name = "dgvSalesHistory";
            this.dgvSalesHistory.Size = new System.Drawing.Size(576, 415);
            this.dgvSalesHistory.TabIndex = 0;
            // 
            // btnExportInventory
            // 
            this.btnExportInventory.Location = new System.Drawing.Point(764, 177);
            this.btnExportInventory.Name = "btnExportInventory";
            this.btnExportInventory.Size = new System.Drawing.Size(150, 50);
            this.btnExportInventory.TabIndex = 1;
            this.btnExportInventory.Text = "Export Inventory";
            this.btnExportInventory.UseVisualStyleBackColor = true;
            this.btnExportInventory.Click += new System.EventHandler(this.btnExportInventory_Click);
            // 
            // btnExportSales
            // 
            this.btnExportSales.Location = new System.Drawing.Point(582, 177);
            this.btnExportSales.Name = "btnExportSales";
            this.btnExportSales.Size = new System.Drawing.Size(150, 50);
            this.btnExportSales.TabIndex = 2;
            this.btnExportSales.Text = "Export Sales";
            this.btnExportSales.UseVisualStyleBackColor = true;
            this.btnExportSales.Click += new System.EventHandler(this.btnExportSales_Click);
            // 
            // SalesHistoryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(956, 415);
            this.Controls.Add(this.btnExportSales);
            this.Controls.Add(this.btnExportInventory);
            this.Controls.Add(this.dgvSalesHistory);
            this.Name = "SalesHistoryForm";
            this.Text = "SalesHistoryForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalesHistory)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvSalesHistory;
        private System.Windows.Forms.Button btnExportInventory;
        private System.Windows.Forms.Button btnExportSales;
    }
}