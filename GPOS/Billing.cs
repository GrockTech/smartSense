using MySql.Data.MySqlClient;
using System.Data;

namespace GPOS
{
    public partial class Billing : Form
    {
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
        public Billing()
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.


        {


            InitializeComponent();
            DisplayProducts();
            CheckDailySales();




            CheckMonthlySales();
            ProductsDVG.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ProductsDVG.AlternatingRowsDefaultCellStyle.BackColor = Color.LightCyan;
            ProductsDVG.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;
        }


        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            this.FormBorderStyle = FormBorderStyle.None; // remove title bar & borders
            this.WindowState = FormWindowState.Maximized; // cover whole screen
        }



        public void CheckDailySales()
        {
            decimal totalSales = 0m;
#pragma warning disable CS0219 // Variable is assigned but its value is never used
            int totalQuantity = 0;
#pragma warning restore CS0219 // Variable is assigned but its value is never used


            ////
            ///



            using (MySqlConnection con = new MySqlConnection("server=localhost; database=posdb; username=root; password=;"))
            {
                string query = "SELECT SUM(Amt) AS TotalSales FROM BillT WHERE DATE(BDate) =  CURDATE()";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {

                    //con.Open();
                    con.Open();

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {

                            totalSales = reader["TotalSales"] != DBNull.Value ? Convert.ToDecimal(reader["TotalSales"]) : 0m;
                            //   textBox1.Text = totalSales.ToString("N2");
                            textBox2.Text = "GH₵" + " " + totalSales.ToString("N2");
                            //   totalQuantity = reader["TotalQuantity"] != DBNull.Value ? Convert.ToInt32(reader["TotalQuantity"]) : 0;
                        }
                    }
                }
            }


        }


        private void label14_Click(object sender, EventArgs e)
        {

        }
        //string CustomerName;
        private void SupName_TextChanged(object sender, EventArgs e)
        {
            getCustomer();
        }
        string productName;

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void SupAdd_TextChanged(object sender, EventArgs e)
        {
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
        //search production btn

        private void button3_Click(object sender, EventArgs e)
        {
            string searchTerm = Search.Text.Trim();
            SearchProducts(searchTerm);
        }

        private void SearchProducts(string searchTerm)
        {
            using (MySqlConnection localCon = new MySqlConnection("server=localhost; database=posdb; username=root; password=;"))
            {
                try
                {
                    localCon.Open();
                    string Query = "SELECT * FROM ProductTbl WHERE PName LIKE @SearchTerm";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(Query, localCon);
                    adapter.SelectCommand.Parameters.AddWithValue("@SearchTerm", "%" + searchTerm + "%");
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    ProductsDVG.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        // Example event handler for a search button or search box text change




        private void label11_Click(object sender, EventArgs e)
        {

        }



        //}
        private void DisplayProducts()
{
    using (MySqlConnection localCon = new MySqlConnection("server=localhost; database=posdb; username=root; password=;"))
    {
        try
        {
            localCon.Open();
            string Query = "select * from ProductTbl";
            MySqlDataAdapter adapter = new MySqlDataAdapter(Query, localCon);
            MySqlCommandBuilder builder = new MySqlCommandBuilder(adapter);
            var ds = new DataSet();
            adapter.Fill(ds);
            // we fill data grid with the actual data in db
            ProductsDVG.DataSource = ds.Tables[0];
            ProductsDVG.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error displaying products: " + ex.Message);
        }
        // No need for Close() - using statement handles disposal
    }
}
        int keyMain = 0;
        string PnameTb;
        //PStock is tracking the remaining stock
        float Pprice;
        float PStock;
        float total;
        int n = 0;

        private void Reset()
        {
            PnameTb = "";
            Quantity.Text = "";
            keyMain = 0;


        }

        private void UpdateSalesLabel(object sender, EventArgs e)
        {

        }

        
        public void CheckMonthlySales()
        {
            decimal totalSales = 0m;
            int totalQuantity = 0;

            string connectionString = "server=localhost; database=posdb; username=root; password=;";
            string query = @"
        SELECT 
            SUM(Amt) AS TotalSales, 
            COUNT(*) AS TotalQuantity 
        FROM 
            BillT 
        WHERE 
            MONTH(BDate) = MONTH(CURDATE()) 
            AND YEAR(BDate) = YEAR(CURDATE());
    ";

            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();

                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                totalSales = reader["TotalSales"] != DBNull.Value ? Convert.ToDecimal(reader["TotalSales"]) : 0m;
                                totalQuantity = reader["TotalQuantity"] != DBNull.Value ? Convert.ToInt32(reader["TotalQuantity"]) : 0;
                            }
                            con.Close();
                        }
                    }
                }

            }
            
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {

            }
            
        }

        private void getCustomer()
        {
            using (MySqlConnection localCon = new MySqlConnection("server=localhost; database=posdb; username=root; password=;"))
            {
                try
                {
                    localCon.Open();
                    MySqlCommand cmd = new MySqlCommand("Select CusId from CustomerTbl", localCon);
                    MySqlDataReader rdr;
                    rdr = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Columns.Add("CusId", typeof(int));
                    dt.Load(rdr);
                    CusIDCB.ValueMember = "CusId";
                    CusIDCB.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading customers: " + ex.Message);
                }
                // No need for Close() - using statement handles disposal
            }
        }


        private void AddBtn_Click(object sender, EventArgs e)
        {
            // 1️⃣ Validate input fields
            if (string.IsNullOrEmpty(PnameTb))
            {
                MBox1.Show("Select a Product");
                return;
            }
            else if (string.IsNullOrEmpty(Quantity.Text))
            {
                MBox1.Show("Enter the quantity");
                return;
            }
            else if (float.Parse(Quantity.Text) > PStock)
            {
                MBox1.Show("Not enough stock available");
                return;
            }

            // 2️⃣ Calculate subtotal
            float qty = float.Parse(Quantity.Text);
            float Subtotal = qty * Pprice;
            total += Subtotal;

            // 3️⃣ Add product to DataGridView
            DataGridViewRow newRow = new DataGridViewRow();
            newRow.CreateCells(BillDGV);
            newRow.Cells[0].Value = n;
            newRow.Cells[1].Value = PnameTb;
            newRow.Cells[2].Value = qty;
            newRow.Cells[3].Value = Pprice;
            newRow.Cells[4].Value = Subtotal;

            BillDGV.Rows.Add(newRow);
            string connectionString = "server=localhost; database=posdb; username=root; password=;";
            using (MySqlConnection localCon = new MySqlConnection(connectionString)) 
            try
            {
                //   Con.Open();


                localCon.Open();
                // 4️⃣ Get the cost price (H_Price) from ProductTbl
                double hPrice = 0;
                using (MySqlCommand getCostCmd = new MySqlCommand("SELECT H_Price FROM producttbl WHERE PName = @PN", localCon))
                {
                    getCostCmd.Parameters.AddWithValue("@PN", PnameTb);
                    object result = getCostCmd.ExecuteScalar();
                    if (result != null)
                    {
                        hPrice = Convert.ToDouble(result);
                    }
                    else
                    {
                        MBox1.Show($"Cost price not found for product: {PnameTb}");
                        return;
                    }
                }

                // 5️⃣ Calculate profit
                double sellingPrice = Convert.ToDouble(Pprice);
                double profit = (sellingPrice - hPrice) * qty;

                // 6️⃣ Insert into billdetails (with profit)
                using (MySqlCommand cmd = new MySqlCommand(
                    "INSERT INTO billdetails(Date, ProductName, Quantity, Price, Subtotal, HPrice, Profit) " +
                    "VALUES(@DT, @PN, @QT, @PP, @ST, @HP, @PF)", localCon))
                {
                    cmd.Parameters.AddWithValue("@DT", DateTime.Now);
                    cmd.Parameters.AddWithValue("@PN", PnameTb);
                    cmd.Parameters.AddWithValue("@QT", qty);
                    cmd.Parameters.AddWithValue("@PP", sellingPrice);
                    cmd.Parameters.AddWithValue("@ST", Subtotal);
                    cmd.Parameters.AddWithValue("@HP", hPrice);
                    cmd.Parameters.AddWithValue("@PF", profit);
                    cmd.ExecuteNonQuery();
                }

                // 7️⃣ Update product stock
                int productId = keyMain;
                UpdateQuantity(qty, productId);

                // 8️⃣ Update UI
                SubTotal.Text = total.ToString("0.00");
                UpdateGrandTotal();

                n++;
                Reset();

                //MBox1.Show("Item added successfully and profit recorded.");
            }
            catch (Exception ex)
            {
                MBox1.Show("Error: " + ex.Message);
            }

        }






        private void BillDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow selectedRow = BillDGV.Rows[e.RowIndex];

                string productName = selectedRow.Cells[1].Value.ToString(); // Product name
                int deletedQty = Convert.ToInt32(selectedRow.Cells[2].Value); // Quantity

                DialogResult confirm = MessageBox.Show(
                    $"Are you sure you want to remove '{productName}' and add back {deletedQty} to stock?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    try
                    {
                        string connectionString = "server=localhost; database=posdb; username=root; password=;";
                        using (MySqlConnection con = new MySqlConnection(connectionString))
                        {
                            con.Open();

                            // Step 1️⃣: Get current quantity from producttbl using PName
                            string selectQuery = "SELECT PQty FROM producttbl WHERE PName = @PName";
                            int currentQty = 0;

                            using (MySqlCommand selectCmd = new MySqlCommand(selectQuery, con))
                            {
                                selectCmd.Parameters.AddWithValue("@PName", productName);
                                object result = selectCmd.ExecuteScalar();

                                if (result != null && result != DBNull.Value)
                                {
                                    currentQty = Convert.ToInt32(result);
                                }
                                else
                                {
                                    MessageBox.Show($"Product '{productName}' not found in the database.",
                                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }
                            }

                            // Step 2️⃣: Add back the deleted quantity
                            int newQty = currentQty + deletedQty;

                            // Step 3️⃣: Update product quantity in producttbl
                            string updateQuery = "UPDATE producttbl SET PQty = @NewQty WHERE PName = @PName";
                            using (MySqlCommand updateCmd = new MySqlCommand(updateQuery, con))
                            {
                                updateCmd.Parameters.AddWithValue("@NewQty", newQty);
                                updateCmd.Parameters.AddWithValue("@PName", productName);
                                updateCmd.ExecuteNonQuery();
                            }

                            // Step 4️⃣: Remove the selected row from BillDGV
                            BillDGV.Rows.RemoveAt(e.RowIndex);

                            MessageBox.Show($"'{productName}' removed and stock updated successfully!",
                                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message, "Database Error",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }




        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (ProductsDVG.Rows[e.RowIndex].Cells[e.ColumnIndex].Value != null)
            {
#pragma warning disable CS8601 // Possible null reference assignment.
                PnameTb = ProductsDVG.SelectedRows[0].Cells[1].Value.ToString();
#pragma warning restore CS8601 // Possible null reference assignment.
            }
            else
            {
                // Handle the case where no row is selected or the cell value is null
                MessageBox.Show("Please select a valid row with a valid product name.");
                PnameTb = string.Empty; // or some other default value
            }





            //PnameTb = ProductsDVG.SelectedRows[0].Cells[1].Value.ToString();
            //PcatCB.SelectedItem = ProductDGV.SelectedRows[0].Cells[2].Value.ToString();
            Pprice = Convert.ToSingle(ProductsDVG.SelectedRows[0].Cells[3].Value.ToString());
            PStock = Convert.ToSingle(ProductsDVG.SelectedRows[0].Cells[4].Value.ToString());


            if (PnameTb == "")
            {

                keyMain = 0;
            }
            else
            {

                keyMain = Convert.ToInt32(ProductsDVG.SelectedRows[0].Cells[0].Value.ToString());
                AddBtn.BackColor = Color.ForestGreen;
            }


        }


        //UPDATE QUANTITY

        private void UpdateQuantity(float quantitySold, int productId)
        {
            try
            {
                // Get current PQty from DB (safer than trusting PStock variable)
                float currentQty = 0f;
                string connectionString = "server=localhost; database=posdb; username=root; password=;";
                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();
                    using (MySqlCommand sel = new MySqlCommand("SELECT PQty FROM ProductTbl WHERE PId = @id", con))
                    {
                        sel.Parameters.AddWithValue("@id", productId);
                        var obj = sel.ExecuteScalar();



                        currentQty = obj != DBNull.Value && obj != null ? Convert.ToSingle(obj) : 0f;
                    }

                    float newQty = currentQty - quantitySold;
                    if (newQty < 0) newQty = 0; // prevent negative

                    using (MySqlCommand cmd = new MySqlCommand("UPDATE ProductTbl SET PQty = @PQ WHERE PId = @Pkey", con))
                    {
                        cmd.Parameters.AddWithValue("@PQ", newQty);
                        cmd.Parameters.AddWithValue("@Pkey", productId);
                        cmd.ExecuteNonQuery();
                    }
                }

                DisplayProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"UpdateQuantity error: {ex.Message}");
            }
        }




        //private void button1_Click(object sender, EventArgs e)
        //{
        //    InsertBill();
        //    CheckDailySales();
        //    CheckMonthlySales();
        //    Search.Focus();

        //    // Check if BillDGV has any non-empty rows
        //    bool hasItems = false;
        //    foreach (DataGridViewRow row in BillDGV.Rows)
        //    {
        //        if (!row.IsNewRow && row.Cells[0].Value != null)
        //        {
        //            hasItems = true;
        //            break;
        //        }
        //    }

        //    if (hasItems)
        //    {
        //        printDocument1.DefaultPageSettings.PaperSize = new System.Drawing.Printing.PaperSize("pprnm", 285, 600);

        //        if (printPreviewDialog1.ShowDialog() == DialogResult.OK)
        //        {
        //            // Print logic here if needed
        //        }

        //        // Clear after printing
        //        BillDGV.Rows.Clear();
        //        SubTotal.Text = "";
        //        GrdTotal.Text = "";
        //        discountTb.Text = "";
        //        VATtb.Text = "";
        //        total = 0;
        //    }
        //    else
        //    {
        //        MBox1.Show("No items in bill to print. Please add items first.");
        //        // Clear anyway since there's nothing to print
        //        BillDGV.Rows.Clear();
        //        SubTotal.Text = "";
        //        GrdTotal.Text = "";
        //        discountTb.Text = "";
        //        VATtb.Text = "";
        //        total = 0;
        //    }
        //}
        private void button1_Click(object sender, EventArgs e)
        {
            // Check if BillDGV has any non-empty rows
            bool hasItems = false;
            foreach (DataGridViewRow row in BillDGV.Rows)
            {
                if (!row.IsNewRow && row.Cells[0].Value != null)
                {
                    hasItems = true;
                    break;
                }
            }

            if (!hasItems)
            {
                MBox1.Show("No items in bill to print. Please add items first.");
                return;
            }

            // Insert bill into database
            InsertBill();

            // Set up print document
            printDocument1.DefaultPageSettings.PaperSize = new System.Drawing.Printing.PaperSize("pprnm", 285, 600);

            // Show print preview
            if (printPreviewDialog1.ShowDialog() == DialogResult.OK)
            {
                // Actual printing happens here if user clicks print
                printDocument1.Print();
            }

            // NOW clear after printing is complete
            BillDGV.Rows.Clear();
            SubTotal.Text = "";
            GrdTotal.Text = "";
            discountTb.Text = "";
            VATtb.Text = "";
            total = 0;

            // Update sales displays
            CheckDailySales();
            CheckMonthlySales();
            Search.Focus();
        }
        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {
            Login Obj = new Login();
            Obj.Show();
            this.Hide();

        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            DisplayProducts();
            Search.Text = "";
        }



        private void SupplierDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {



        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void CusIDCB_SelectedValueChanged(object sender, EventArgs e)
        {

        }

        private void CusIDCB_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //  GetCusName();
        }

        private void VATtb_TextChanged(object sender, EventArgs e)
        {

        }

        private void VATtb_MouseLeave(object sender, EventArgs e)
        {

        }

        private void VATtb_KeyDown(object sender, KeyEventArgs e)
        {

        }
        int bflag = 0;
        string getName;



        private void InsertBill()
        {

            if (string.IsNullOrWhiteSpace(PaymentCB.Text))
            {
                PaymentCB.Text = "Cash";
            }

            else
            {
                string connectionString = "server=localhost; database=posdb; username=root; password=;";
                using (MySqlConnection localCon = new MySqlConnection(connectionString))
                    try
                {
                    // we open db connection 
                    foreach (DataGridViewRow row in BillDGV.Rows)
                    {

                        if (row.Cells["Column2"].Value != null)
                        {
                            getName = row.Cells["Column2"].Value.ToString(); // This will take the last value
                                                                             //    Console.WriteLine($"getName: {getName}");
                        }
                    }


                    localCon.Open();
                    MySqlCommand cmd = new MySqlCommand(" insert into BillT(BDate, CustId, CustName, PMethod, Amt, ProductName) values(@BD, @CI, @CN, @PM, @AM, @PN)", localCon);
                    cmd.Parameters.AddWithValue("@BD", BDateCB.Value.Date);
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                    cmd.Parameters.AddWithValue("@CI", CusIDCB.SelectedValue.ToString());
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                    //cmd.Parameters.AddWithValue("@CN", PriceTb.Text);
                    cmd.Parameters.AddWithValue("@CN", CusNameCB.Text);
                    cmd.Parameters.AddWithValue("@PN", getName);
                    //  cmd.Parameters.AddWithValue("@PN", productName);
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                    cmd.Parameters.AddWithValue("@PM", PaymentCB.Text.ToString());
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                    cmd.Parameters.AddWithValue("@AM", Convert.ToDouble(GrdTotal.Text));

                    cmd.ExecuteNonQuery();
                    // MBox1.Show("Bill saved");



                    bflag = 1;
                    localCon.Close();
                    //Reset();
                }
                catch (Exception Ex)
                {
                    MBox1.Show(Ex.Message);
                }
            }
        }

        private void UpdateGrandTotal()
        {
            // Subtotal is the grand total in your case
            GrdTotal.Text = SubTotal.Text;
        }




        private void discountTb_KeyUp(object sender, KeyEventArgs e)
        {
            if (string.IsNullOrEmpty(SubTotal.Text))
            {
                MessageBox.Show("Add Products to Cart");
                discountTb.Text = "0";   // set discount to zero
                TotalDiscount.Text = "0";
                GrdTotal.Text = (Convert.ToSingle(SubTotal.Text) + Convert.ToSingle(TotTaxTb.Text)).ToString();
                return;
            }

            // Discount not needed, set to zero
            float Disc = 0;

            TotalDiscount.Text = Disc.ToString(); // show 0
            GrdTotal.Text = (Convert.ToSingle(SubTotal.Text) + Convert.ToSingle(TotTaxTb.Text) - Disc).ToString();
        }


        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            int pos = 40;
            int gap = 40;

            // ===== HEADER SECTION =====
            string title = "AHAVA ODO ENTERPRISE.";
            string contact = "Tel:+233 557 569668";
            string location = "Location: JEMA - KINTAMPO SOUTH";

            // Center header text
            int titleX = e.MarginBounds.Left + (e.MarginBounds.Width / 2) -
                         (int)e.Graphics.MeasureString(title, new Font("Century Gothic", 10, FontStyle.Bold)).Width / 2;
            titleX += 20;
            int contactX = e.MarginBounds.Left + (e.MarginBounds.Width / 8) -
                           (int)e.Graphics.MeasureString(contact, new Font("Century Gothic", 6, FontStyle.Bold)).Width / 2;

            e.Graphics.DrawString(title, new Font("Century Gothic", 10, FontStyle.Bold), Brushes.Black, new Point(titleX - 55, pos));
            pos += 20;
            e.Graphics.DrawString(contact, new Font("Century Gothic", 6, FontStyle.Bold), Brushes.Black, new Point(contactX - 55, pos));
            pos += 20;
            e.Graphics.DrawString(location, new Font("Century Gothic", 6, FontStyle.Bold), Brushes.Black, new Point(e.MarginBounds.Left - 80, pos));
            pos += 20;

            e.Graphics.DrawString("___________________________________________________", new Font("Century Gothic", 6, FontStyle.Bold), Brushes.Black, new Point(e.MarginBounds.Left - 80, pos));
            pos += 20;

            // ===== RECEIPT INFO SECTION =====
            string receiptNo = $"Receipt #: {DateTime.Now:yyyyMMddHHmmss}";
            string dateTime = $"Date: {DateTime.Now:yyyy-MM-dd HH:mm:ss}";
            string customer = $"Customer: {CusNameCB.Text}";
            string payment = $"Payment: {PaymentCB.Text}";

            e.Graphics.DrawString(receiptNo, new Font("Century Gothic", 6, FontStyle.Bold), Brushes.Black, new Point(10, pos));
            pos += 15;
            e.Graphics.DrawString(dateTime, new Font("Century Gothic", 6, FontStyle.Bold), Brushes.Black, new Point(10, pos));
            pos += 15;
            e.Graphics.DrawString(customer, new Font("Century Gothic", 6, FontStyle.Bold), Brushes.Black, new Point(10, pos));
            pos += 15;
            e.Graphics.DrawString(payment, new Font("Century Gothic", 6, FontStyle.Bold), Brushes.Black, new Point(10, pos));
            pos += 20;

            e.Graphics.DrawString("___________________________________________________", new Font("Century Gothic", 6, FontStyle.Bold), Brushes.Black, new Point(e.MarginBounds.Left - 80, pos));
            pos += 20;

            // ===== TABLE HEADER =====
            e.Graphics.DrawString("ITEM", new Font("Century Gothic", 8, FontStyle.Bold), Brushes.Black, new Point(10, pos));
            e.Graphics.DrawString("QTY", new Font("Century Gothic", 8, FontStyle.Bold), Brushes.Black, new Point(120, pos));
            e.Graphics.DrawString("PRICE", new Font("Century Gothic", 8, FontStyle.Bold), Brushes.Black, new Point(160, pos));
            e.Graphics.DrawString("TOTAL", new Font("Century Gothic", 8, FontStyle.Bold), Brushes.Black, new Point(200, pos));
            pos += 20;

            e.Graphics.DrawString("___________________________________________________", new Font("Century Gothic", 6, FontStyle.Bold), Brushes.Black, new Point(e.MarginBounds.Left - 80, pos));
            pos += 20;

            // ===== TABLE ROWS (FROM DATABASE) =====
            float grandTotal = 0;
            string connectionString = "server=localhost; database=posdb; username=root; password=;";

            using (MySqlConnection localCon = new MySqlConnection(connectionString))
            {
                try
                {
                    localCon.Open();

                    // Get the MOST RECENT bill details (last 1 minute)
                    string query = @"
                SELECT ProductName, Quantity, Price, Subtotal 
                FROM billdetails 
                WHERE Date >= @CurrentTime
                ORDER BY Date DESC";

                    using (MySqlCommand cmd = new MySqlCommand(query, localCon))
                    {
                        cmd.Parameters.AddWithValue("@CurrentTime", DateTime.Now.AddMinutes(-1));

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            int itemNumber = 1;
                            while (reader.Read())
                            {
                                string prodname = reader["ProductName"].ToString();
                                float prodqty = Convert.ToSingle(reader["Quantity"]);
                                float prodprice = Convert.ToSingle(reader["Price"]);
                                float subtotal = Convert.ToSingle(reader["Subtotal"]);

                                grandTotal += subtotal;

                                // Draw table row - truncate long product names
                                string displayName = prodname.Length > 20 ? prodname.Substring(0, 20) + "..." : prodname;

                                e.Graphics.DrawString(displayName, new Font("Century Gothic", 6), Brushes.Black, new Point(10, pos));
                                e.Graphics.DrawString(prodqty.ToString("F1"), new Font("Century Gothic", 6), Brushes.Black, new Point(120, pos));
                                e.Graphics.DrawString("₵" + prodprice.ToString("F2"), new Font("Century Gothic", 6), Brushes.Black, new Point(160, pos));
                                e.Graphics.DrawString("₵" + subtotal.ToString("F2"), new Font("Century Gothic", 6), Brushes.Black, new Point(200, pos));

                                pos += 20;
                                itemNumber++;

                                if (pos > e.MarginBounds.Bottom - 100) // Leave space for totals
                                {
                                    e.HasMorePages = true;
                                    return;
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    e.Graphics.DrawString($"Error: {ex.Message}", new Font("Century Gothic", 8), Brushes.Red, new Point(10, pos));
                    pos += 20;
                }
            }

            // ===== GRAND TOTAL SECTION =====
            pos += 10;
            e.Graphics.DrawString("___________________________________________________", new Font("Century Gothic", 6, FontStyle.Bold), Brushes.Black, new Point(e.MarginBounds.Left - 80, pos));
            pos += 20;

            // Subtotal
            e.Graphics.DrawString("Subtotal:", new Font("Century Gothic", 9, FontStyle.Bold), Brushes.Black, new Point(120, pos));
            e.Graphics.DrawString("GH₵" + grandTotal.ToString("F2"), new Font("Century Gothic", 9, FontStyle.Bold), Brushes.Black, new Point(200, pos));
            pos += 20;

            // Discount (if any)
            if (!string.IsNullOrEmpty(discountTb.Text) && decimal.Parse(discountTb.Text) > 0)
            {
                decimal discount = decimal.Parse(discountTb.Text);
                e.Graphics.DrawString("Discount:", new Font("Century Gothic", 9, FontStyle.Bold), Brushes.Black, new Point(120, pos));
                e.Graphics.DrawString("-GH₵" + discount.ToString("F2"), new Font("Century Gothic", 9, FontStyle.Bold), Brushes.Black, new Point(200, pos));
                pos += 20;
                grandTotal -= (float)discount;
            }

            // VAT (if any)
            if (!string.IsNullOrEmpty(VATtb.Text) && decimal.Parse(VATtb.Text) > 0)
            {
                decimal vat = decimal.Parse(VATtb.Text);
                e.Graphics.DrawString("VAT:", new Font("Century Gothic", 9, FontStyle.Bold), Brushes.Black, new Point(120, pos));
                e.Graphics.DrawString("GH₵" + vat.ToString("F2"), new Font("Century Gothic", 9, FontStyle.Bold), Brushes.Black, new Point(200, pos));
                pos += 20;
                grandTotal += (float)vat;
            }

            // Grand Total
            e.Graphics.DrawString("=========================", new Font("Century Gothic", 6, FontStyle.Bold), Brushes.Black, new Point(100, pos));
            pos += 20;

            e.Graphics.DrawString("GRAND TOTAL:", new Font("Century Gothic", 8, FontStyle.Bold), Brushes.Black, new Point(100, pos));
            e.Graphics.DrawString("GH₵" + grandTotal.ToString("F2"), new Font("Century Gothic", 10, FontStyle.Bold), Brushes.Black, new Point(200, pos));
            pos += 30;

            // ===== FOOTER SECTION =====
            string footerText = "Thank you for shopping with us!";
            string footerNote = "Visit Again!";
           // string returnPolicy = "7-Day Return Policy with Receipt";

            e.Graphics.DrawString(footerText, new Font("Century Gothic", 8, FontStyle.Bold), Brushes.Black, new Point(e.MarginBounds.Left - 80, pos));
            pos += 20;
            e.Graphics.DrawString(footerNote, new Font("Century Gothic", 8, FontStyle.Bold), Brushes.Black, new Point(e.MarginBounds.Left - 80, pos));
            pos += 20;
          //  e.Graphics.DrawString(returnPolicy, new Font("Century Gothic", 7, FontStyle.Italic), Brushes.Black, new Point(e.MarginBounds.Left - 80, pos));

            e.HasMorePages = false;
        }





        //private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        //{
        //    int pos = 40;

        //    // ... your header code (keep this the same) ...

        //    // Get ONLY the current bill from database
        //    float grandTotal = 0;
        //    string connectionString = "server=localhost; database=posdb; username=root; password=;";

        //    using (MySqlConnection localCon = new MySqlConnection(connectionString))
        //    {
        //        try
        //        {
        //            localCon.Open();

        //            // Get the MOST RECENT bill details (current session)
        //            string query = @"
        //        SELECT ProductName, Quantity, Price, Subtotal 
        //        FROM billdetails 
        //        WHERE Date >= @CurrentTime
        //        ORDER BY Date DESC";

        //            using (MySqlCommand cmd = new MySqlCommand(query, localCon))
        //            {
        //                // Use a timestamp from just before we inserted the bill
        //                cmd.Parameters.AddWithValue("@CurrentTime", DateTime.Now.AddMinutes(-1));

        //                using (MySqlDataReader reader = cmd.ExecuteReader())
        //                {
        //                    int itemNumber = 1;
        //                    while (reader.Read())
        //                    {
        //                        string prodname = reader["ProductName"].ToString();
        //                        float prodqty = Convert.ToSingle(reader["Quantity"]);
        //                        float prodprice = Convert.ToSingle(reader["Price"]);
        //                        float subtotal = Convert.ToSingle(reader["Subtotal"]);

        //                        grandTotal += subtotal;

        //                        // Draw table row
        //                        e.Graphics.DrawString(itemNumber.ToString(), new Font("Century Gothic", 8), Brushes.Black, new Point(10, pos));
        //                        e.Graphics.DrawString(prodname, new Font("Century Gothic", 8), Brushes.Black, new Point(30, pos));
        //                        e.Graphics.DrawString(prodqty.ToString("F1"), new Font("Century Gothic", 8), Brushes.Black, new Point(120, pos));
        //                        e.Graphics.DrawString(prodprice.ToString("F2"), new Font("Century Gothic", 8), Brushes.Black, new Point(160, pos));
        //                        e.Graphics.DrawString(subtotal.ToString("F2"), new Font("Century Gothic", 8), Brushes.Black, new Point(200, pos));

        //                        pos += 20;
        //                        itemNumber++;

        //                        if (pos > e.MarginBounds.Bottom - 40)
        //                        {
        //                            e.HasMorePages = true;
        //                            return;
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            e.Graphics.DrawString($"Error: {ex.Message}", new Font("Century Gothic", 8), Brushes.Red, new Point(10, pos));
        //            pos += 20;
        //        }
        //    }

        //    // ... your footer code (keep this the same) ...
        //}


        private void label8_Click(object sender, EventArgs e)
        {
            ViewBill obj = new ViewBill();
            obj.Show();
            // this.Close();
        }

        private void Search_TextChanged(object sender, EventArgs e)
        {
            string searchTerm = Search.Text.Trim();
            SearchProducts(searchTerm);
        }

        private void GrdTotal_TextChanged(object sender, EventArgs e)
        {

        }

        private void Billing_Load(object sender, EventArgs e)
        {

        }


        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            BillDGV.Rows.Clear();
            // int zero = 0;
            total = 0;
            SubTotal.Text = "";

        }

        private void VATtb_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar))
            {
                // Check if the character is a digit or a decimal point
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                {
                    e.Handled = true; // Ignore the input
                }

                // Optional: Prevent multiple decimal points
                if (e.KeyChar == '.' && VATtb.Text.Contains('.'))
                {
                    e.Handled = true; // Ignore the input
                }
            }
        }

        private void discountTb_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar))
            {
                // Check if the character is a digit or a decimal point
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                {
                    e.Handled = true; // Ignore the input
                }

                // Optional: Prevent multiple decimal points
                if (e.KeyChar == '.' && discountTb.Text.Contains('.'))
                {
                    e.Handled = true; // Ignore the input
                }
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            VATtb.Text = "";
            discountTb.Text = "";
        }

        private void printPreviewDialog1_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Expiring exp = new Expiring();
            exp.Show();
        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form1 vd = new Form1();
            vd.Show();
            vd.TopMost = true;
        }

        private void discountTb_TextChanged(object sender, EventArgs e)
        {

        }


        private void Search_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // Run your search
                button3_Click(SearchProducts, EventArgs.Empty);

                if (ProductsDVG.Rows.Count > 0)
                {
                    var firstRow = ProductsDVG.Rows[0];

                    // Make sure you use the actual column name/indices used by your grid (replace "PId" if different)
                    keyMain = Convert.ToInt32(firstRow.Cells["PId"].Value);   // <-- IMPORTANT
                    PnameTb = firstRow.Cells["PName"].Value?.ToString();
                    Pprice = Convert.ToSingle(firstRow.Cells["Pprice"].Value);
                    PStock = Convert.ToSingle(firstRow.Cells["PQty"].Value);

                    Quantity.Focus();
                }
                else
                {
                    MessageBox.Show("No product found!");
                }

                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }


        
        private void Quantity_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // Trigger Add button click which already calls UpdateQuantity()
                AddBtn.PerformClick();

                // Clear and ready for next product
                Search.Clear();
                Quantity.Clear();
                Search.Focus();

                e.Handled = true;
                e.SuppressKeyPress = true;
                // **DO NOT** call UpdateQuantity() here again
            }
        }


       

       
    }

}
