using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NBC_Hardwareshop
{
    public partial class frmPurchase : Form
    {
        public frmPurchase()
        {
            InitializeComponent();
        }

        private int callValue = 0;
        private DataTable purchaseTable;

        private void frmPurchase_Load(object sender, EventArgs e)
        {
            string category = cmbCategoriesp.SelectedItem?.ToString() ?? "All Categories";
            loadPurchaseItems("", category);
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string category = cmbCategoriesp.SelectedItem?.ToString() ?? "All Categories";
            loadPurchaseItems(txtSearch.Text, category);
        }

        private void cmbCategoriesp_SelectedIndexChanged(object sender, EventArgs e)
        {
            string category = cmbCategoriesp.SelectedItem?.ToString() ?? "All Categories";
            loadPurchaseItems(txtSearch.Text, category);
        }

        private void loadPurchaseItems(string searchText, string selectedCategory)
        {
            Connection cn = new Connection();
            cn.conn.ConnectionString = cn.getDs();

            string query = @"SELECT
                                itemId            AS ID,
                                itemName          AS Item,
                                itemCategory      AS Category,
                                quantityInStock   AS [In Stock],
                                unitPrice         AS [Unit Price]
                            FROM Items
                            WHERE itemName LIKE @search
                              AND (@category = '' OR @category = 'All Categories' OR itemCategory = @category)
                            ORDER BY itemName ASC;";

            cn.cmd.CommandText = query;
            cn.cmd.Connection = cn.conn;

            cn.cmd.Parameters.Clear();
            cn.cmd.Parameters.AddWithValue("@search", "%" + searchText.Trim() + "%");
            cn.cmd.Parameters.AddWithValue("@category", selectedCategory ?? "");

            cn.sqlda = new SqlDataAdapter();
            cn.sqlda.SelectCommand = cn.cmd;

            cn.sqlda.Fill(cn.Dset, "itemgrid");
            dgvItemList.DataSource = cn.Dset.Tables["itemgrid"];
        }


        private void dgvItemList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvItemList.Columns.Contains("Item"))
            {
                string cellText = dgvItemList.Rows[e.RowIndex].Cells["Item"].Value?.ToString() ?? "";
                callValue = Convert.ToInt32(dgvItemList.Rows[e.RowIndex].Cells["ID"].Value ?? 0);
                lblItemName.Text = cellText;
            }
        }

        // quant textbox only takes int values
        private void txtQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        //===========

        private void btnAddtoBill_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Please enter the customers name");
                return;
            }
            if (callValue <= 0 || lblItemName.Text == "Item Name" || string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                MessageBox.Show("Please select an item from the list and enter a quantity.");
                return;
            }

            if (!int.TryParse(txtQuantity.Text.Trim(), out int qty) || qty <= 0)
            {
                MessageBox.Show("Please enter a valid quantity greater than 0.");
                txtQuantity.Focus();
                return;
            }

            Connection cn = new Connection();
            cn.conn.ConnectionString = cn.getDs();

            string stockQuery = @"SELECT quantityInStock
                                  FROM Items
                                  WHERE itemId = @itemId;";

            string query = @"SELECT
                                itemId              AS ItemId,
                                itemName            AS Item,
                                unitPrice           AS [Unit Price],
                                @qty                AS Quantity,
                                unitPrice * @qty    AS [Sub Total]
                            FROM Items
                            WHERE itemId = @itemId;";

            try
            {
                cn.cmd.CommandText = stockQuery;
                cn.cmd.Connection = cn.conn;

                cn.cmd.Parameters.Clear();
                cn.cmd.Parameters.AddWithValue("@itemId", callValue);

                cn.sqlda = new SqlDataAdapter();
                cn.sqlda.SelectCommand = cn.cmd;

                DataTable stockTable = new DataTable();
                cn.sqlda.Fill(stockTable);

                if (stockTable.Rows.Count == 0)
                {
                    MessageBox.Show("Selected item was not found.");
                    return;
                }

                int stockQty = Convert.ToInt32(stockTable.Rows[0]["quantityInStock"]);
                if (qty > stockQty)
                {
                    MessageBox.Show("Not enough stock available. Available stock: " + stockQty);
                    txtQuantity.Focus();
                    return;
                }

                cn.cmd.CommandText = query;
                cn.cmd.Connection = cn.conn;

                cn.cmd.Parameters.Clear();
                cn.cmd.Parameters.AddWithValue("@qty", qty);
                cn.cmd.Parameters.AddWithValue("@itemId", callValue);

                cn.sqlda = new SqlDataAdapter();
                cn.sqlda.SelectCommand = cn.cmd;

                DataTable tempTable = new DataTable();
                cn.sqlda.Fill(tempTable);

                if (tempTable.Rows.Count > 0)
                {
                    if (purchaseTable == null)
                    {
                        purchaseTable = tempTable.Clone();
                        dgvPurchaseList.DataSource = purchaseTable;
                    }

                    purchaseTable.ImportRow(tempTable.Rows[0]);
                    txtQuantity.Clear();
                }

                updateGrandTotal();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database Connection Error: " + ex);
            }

            updatePaindAmount();
        }

        private void updateGrandTotal()
        {
            decimal total = 0m;

            if (purchaseTable != null) // only runs if the table has values
            {
                try
                {
                    foreach (DataRow row in purchaseTable.Rows)
                    {
                        if (row.RowState == DataRowState.Deleted) continue;

                        if (decimal.TryParse(row["Sub Total"].ToString(), out decimal subTotal))
                        {
                            total += subTotal;
                        }
                    }
                }
                catch (FormatException)
                {
                    MessageBox.Show("Could not calculate the grand total because an item subtotal is not a valid number.", "Invalid Number Format", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occured:" + ex.Message, "Calculation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            lblPrice.Text = total.ToString("N2");
        }

        public void updatePaindAmount()
        {
            string method = cmbMethod.SelectedItem?.ToString() ?? cmbMethod.Text;

            if (method == "Card")
            {
                txtAmountPaid.Text = lblPrice.Text;
                txtAmountPaid.Enabled = false;
                lblChange.Text = "0.00";
            }
            else if (method == "Cash")
            {
                txtAmountPaid.Enabled = true;
                if (!string.IsNullOrWhiteSpace(txtAmountPaid.Text))
                {
                    calculateChange();
                }
            }
        }

        private void calculateChange()
        {
            if (!decimal.TryParse(txtAmountPaid.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal paid) ||
                !decimal.TryParse(lblPrice.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal price))
            {
                lblChange.Text = "0.00";
                return;
            }

            decimal change = paid - price;
            lblChange.Text = change.ToString("N2");
        }

        private void saveSaleDetails(int saleId, SqlConnection conn)
        {
            if (purchaseTable == null || purchaseTable.Rows.Count == 0)
            {
                return;
            }

            string updateStockSql = @"UPDATE Items
                                    SET quantityInStock = quantityInStock - @Quantity
                                    WHERE ItemId = @ItemId AND quantityInStock >= @Quantity;";

            string insertDetailSql = @"INSERT INTO SaleDetails
                                    (SaleId, ItemId, Quantity, UnitPrice)
                                    VALUES
                                    (@SaleId, @ItemId, @Quantity, @UnitPrice);";

            foreach (DataRow row in purchaseTable.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;

                int itemId = Convert.ToInt32(row["ItemId"]);
                int quantity = Convert.ToInt32(row["Quantity"]);
                decimal unitPrice = Convert.ToDecimal(row["Unit Price"]);

                using (SqlCommand detailCmd = new SqlCommand(insertDetailSql, conn))
                {
                    detailCmd.Parameters.AddWithValue("@SaleId", saleId);
                    detailCmd.Parameters.AddWithValue("@ItemId", itemId);
                    detailCmd.Parameters.AddWithValue("@Quantity", quantity);
                    detailCmd.Parameters.Add("@UnitPrice", SqlDbType.Decimal).Value = unitPrice;
                    detailCmd.ExecuteNonQuery();
                }
                using (SqlCommand reduceItem = new SqlCommand(updateStockSql, conn))
                {
                    reduceItem.Parameters.AddWithValue("@ItemId", itemId);
                    reduceItem.Parameters.AddWithValue("@Quantity", quantity);
                    reduceItem.ExecuteNonQuery();

                    reduceItem.ExecuteNonQuery();
                    
                }
                
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (purchaseTable == null || dgvPurchaseList.CurrentRow == null || dgvPurchaseList.CurrentRow.Index < 0 || dgvPurchaseList.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Please select an item row in the bill to remove.");
                return;
            }

            int rowIndex = dgvPurchaseList.CurrentRow.Index;
            purchaseTable.Rows.RemoveAt(rowIndex);
            updateGrandTotal();
            updatePaindAmount();
        }

        private void btnClear_Click(object sender, EventArgs e) 
        {
            if (purchaseTable != null)
            {
                purchaseTable.Clear();
            }

            updateGrandTotal();

            lblItemName.Text = "Item Name";
            txtQuantity.Clear();
            callValue = 0;

            updatePaindAmount();
        }

        private void btnConfirmPurchase_Click(object sender, EventArgs e)
        {
            if (purchaseTable == null || purchaseTable.Rows.Count == 0)
            {
                MessageBox.Show("There are no items in the purchase list to print.", "Empty Purchase List", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAmountPaid.Text))
            {
                MessageBox.Show("Please enter the amount paid.", "Missing Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAmountPaid.Focus();
                return;
            }

            if (!decimal.TryParse(lblPrice.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal totalPrice) ||
                !decimal.TryParse(txtAmountPaid.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal amountPaid))
            {
                MessageBox.Show("Please enter valid numeric amounts.", "Invalid Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (totalPrice > amountPaid)
            {
                MessageBox.Show("Insufficient funds", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int savedSaleId = savePurchase();
            if (savedSaleId > 0)
            {
                openPurchaseReport(savedSaleId);
            }
        }

        private int savePurchase()
        {
            if (!decimal.TryParse(lblPrice.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal totalAmount) ||
                !decimal.TryParse(txtAmountPaid.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal amountPaid) ||
                !decimal.TryParse(lblChange.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal changeAmount))
            {
                MessageBox.Show("Please check the total, amount paid, and change values.", "Invalid Number", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return 0;
            }

            Connection cn = new Connection();
            cn.conn.ConnectionString = cn.getDs();

            string query = @"INSERT INTO Sales
                                (CustomerName, SaleDate, TotalAmount, AmountPaid, ChangeAmount, PaymentMethod)
                             VALUES
                                (@CustomerName, @SaleDate, @TotalAmount, @AmountPaid, @ChangeAmount, @PaymentMethod);
                             SELECT CAST(SCOPE_IDENTITY() AS INT);";

            try
            {
                cn.conn.Open();

                int newSaleId;

                using (SqlCommand cmd = new SqlCommand(query, cn.conn))
                {
                    cmd.Parameters.AddWithValue("@CustomerName", txtCustomerName.Text.Trim());
                    cmd.Parameters.AddWithValue("@SaleDate", DateTime.Now);
                    cmd.Parameters.Add("@TotalAmount", SqlDbType.Decimal).Value = totalAmount;
                    cmd.Parameters.Add("@AmountPaid", SqlDbType.Decimal).Value = amountPaid;
                    cmd.Parameters.Add("@ChangeAmount", SqlDbType.Decimal).Value = changeAmount;
                    cmd.Parameters.AddWithValue("@PaymentMethod", cmbMethod.Text.Trim());

                    object scalarResult = cmd.ExecuteScalar();
                    newSaleId = (scalarResult != null && scalarResult != DBNull.Value) ? Convert.ToInt32(scalarResult) : 0;
                }

                if (newSaleId > 0)
                {
                    saveSaleDetails(newSaleId, cn.conn);
                }

                MessageBox.Show("Purchase Saved!");
                return newSaleId;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database Error:" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
            finally
            {
                if (cn.conn.State == ConnectionState.Open)
                {
                    cn.conn.Close();
                }
            }
        }

        private void openPurchaseReport(int saleId)
        {
            Connection cn = new Connection();
            cn.conn.ConnectionString = cn.getDs();

            string reportQuery = @"SELECT
                                        s.SaleId,
                                        s.CustomerName,
                                        s.SaleDate,
                                        s.TotalAmount,
                                        s.AmountPaid,
                                        s.ChangeAmount,
                                        s.PaymentMethod,
                                        i.ItemName,
                                        d.UnitPrice,
                                        d.Quantity,
                                        d.Subtotal AS SubTotal
                                    FROM dbo.Sales s
                                    INNER JOIN dbo.SaleDetails d ON s.SaleId = d.SaleId
                                    INNER JOIN dbo.Items i ON d.ItemId = i.ItemId
                                    WHERE s.SaleId = @SaleId";

            DataTable reportTable = new DataTable("PurchaseReportData");

            try
            {
                cn.conn.Open();
                using (SqlCommand cmd = new SqlCommand(reportQuery, cn.conn))
                {
                    cmd.Parameters.AddWithValue("@SaleId", saleId);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(reportTable);
                    }
                }

                string reportPath = Path.Combine(Application.StartupPath, "Reports", "PurchaseInvoiceReport.rpt");
                if (!File.Exists(reportPath))
                {
                    MessageBox.Show("Report file not found at:\n" + reportPath,
                        "Missing Report", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ReportDocument report = new ReportDocument();
                report.Load(reportPath);
                report.SetDataSource(reportTable);

                frmPurchaseReport viewerForm = new frmPurchaseReport(report);
                viewerForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to open Crystal Report:\n" + ex.Message,
                    "Report Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (cn.conn.State == ConnectionState.Open)
                {
                    cn.conn.Close();
                }
            }
        }

        private void cmbMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            updatePaindAmount();
        }

        private void txtAmountPaid_TextChanged(object sender, EventArgs e)
        {
            calculateChange();
        }

        private void txtAmountPaid_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            if (char.IsDigit(e.KeyChar))
            {
                return;
            }

            if (e.KeyChar == '.' && !txtAmountPaid.Text.Contains('.'))
            {
                return;
            }

            e.Handled = true;
        }
    }
}