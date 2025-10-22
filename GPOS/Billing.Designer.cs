namespace GPOS
{
    partial class Billing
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Billing));
            label12 = new Label();
            label10 = new Label();
            BillDGV = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            label14 = new Label();
            label8 = new Label();
            pictureBox1 = new PictureBox();
            label3 = new Label();
            panel1 = new Panel();
            label2 = new Label();
            pictureBox2 = new PictureBox();
            CusNameCB = new TextBox();
            CusIDCB = new ComboBox();
            BDateCB = new DateTimePicker();
            panel4 = new Panel();
            button2 = new Button();
            AddBtn = new Button();
            Search = new TextBox();
            groupBox1 = new GroupBox();
            pictureBox9 = new PictureBox();
            button3 = new Button();
            ProductsDVG = new DataGridView();
            SubTotal = new TextBox();
            panel5 = new Panel();
            label18 = new Label();
            label16 = new Label();
            TotalDiscount = new TextBox();
            label17 = new Label();
            TotTaxTb = new TextBox();
            PaymentCB = new ComboBox();
            GrdTotal = new TextBox();
            discountTb = new TextBox();
            label15 = new Label();
            VATtb = new TextBox();
            label13 = new Label();
            label19 = new Label();
            Quantity = new TextBox();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            printPreviewDialog1 = new PrintPreviewDialog();
            BtnEdit = new Button();
            panel2 = new Panel();
            button1 = new Button();
            button4 = new Button();
            label4 = new Label();
            label5 = new Label();
            textBox2 = new TextBox();
            button5 = new Button();
            ((System.ComponentModel.ISupportInitialize)BillDGV).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel4.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ProductsDVG).BeginInit();
            panel5.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(10, 15);
            label12.Margin = new Padding(4, 0, 4, 0);
            label12.Name = "label12";
            label12.Size = new Size(94, 22);
            label12.TabIndex = 100;
            label12.Text = "Sub Total";
            label12.Click += label12_Click;
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label10.AutoSize = true;
            label10.Font = new Font("Tahoma", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.FromArgb(255, 128, 0);
            label10.Location = new Point(787, 495);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(68, 28);
            label10.TabIndex = 99;
            label10.Text = "Back";
            label10.Click += label10_Click;
            // 
            // BillDGV
            // 
            BillDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            BillDGV.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5 });
            BillDGV.Location = new Point(47, 542);
            BillDGV.Margin = new Padding(4, 5, 4, 5);
            BillDGV.Name = "BillDGV";
            BillDGV.RowHeadersWidth = 62;
            BillDGV.Size = new Size(808, 442);
            BillDGV.TabIndex = 89;
            BillDGV.CellContentClick += BillDGV_CellContentClick;
//            BillDGV.CellContextMenuStripNeeded += BillDGV_CellContextMenuStripNeeded;
            // 
            // Column1
            // 
            Column1.HeaderText = "Num";
            Column1.MinimumWidth = 8;
            Column1.Name = "Column1";
            Column1.Width = 150;
            // 
            // Column2
            // 
            Column2.HeaderText = "Product";
            Column2.MinimumWidth = 8;
            Column2.Name = "Column2";
            Column2.Width = 150;
            // 
            // Column3
            // 
            Column3.HeaderText = "Quantity";
            Column3.MinimumWidth = 8;
            Column3.Name = "Column3";
            Column3.Width = 150;
            // 
            // Column4
            // 
            Column4.HeaderText = "Price";
            Column4.MinimumWidth = 8;
            Column4.Name = "Column4";
            Column4.Width = 150;
            // 
            // Column5
            // 
            Column5.HeaderText = "SubTotal";
            Column5.MinimumWidth = 8;
            Column5.Name = "Column5";
            Column5.Width = 150;
            // 
            // label14
            // 
            label14.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label14.AutoSize = true;
            label14.Font = new Font("Tahoma", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.Location = new Point(47, 265);
            label14.Margin = new Padding(4, 0, 4, 0);
            label14.Name = "label14";
            label14.Size = new Size(206, 28);
            label14.TabIndex = 92;
            label14.Text = "Customer  Name";
            label14.Click += label14_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Teal;
            label8.Font = new Font("Tahoma", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.White;
            label8.Location = new Point(14, 12);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(138, 28);
            label8.TabIndex = 18;
            label8.Text = "View Sales";
            label8.Click += label8_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(46, 8);
            pictureBox1.Margin = new Padding(4, 5, 4, 5);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(42, 52);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 86;
            pictureBox1.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Teal;
            label3.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Transparent;
            label3.Location = new Point(1013, 28);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(231, 21);
            label3.TabIndex = 5;
            label3.Text = "Point of Sale Version 20.0";
          //  label3.Click += label3_Click;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.Black;
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(pictureBox2);
            panel1.Location = new Point(0, -5);
            panel1.Margin = new Padding(4, 5, 4, 5);
            panel1.Name = "panel1";
            panel1.Size = new Size(1435, 73);
            panel1.TabIndex = 84;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(96, 23);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(356, 29);
            label2.TabIndex = 4;
            label2.Text = "Techsense Technologies Inc.";
            // 
            // pictureBox2
            // 
            pictureBox2.Dock = DockStyle.Right;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(1289, 0);
            pictureBox2.Margin = new Padding(4, 5, 4, 5);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(146, 73);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 4;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // CusNameCB
            // 
            CusNameCB.Location = new Point(46, 300);
            CusNameCB.Margin = new Padding(4, 5, 4, 5);
            CusNameCB.Name = "CusNameCB";
            CusNameCB.Size = new Size(264, 31);
            CusNameCB.TabIndex = 96;
            CusNameCB.TextChanged += SupName_TextChanged;
            // 
            // CusIDCB
            // 
            CusIDCB.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CusIDCB.FormattingEnabled = true;
            CusIDCB.Location = new Point(46, 213);
            CusIDCB.Margin = new Padding(4, 5, 4, 5);
            CusIDCB.Name = "CusIDCB";
            CusIDCB.Size = new Size(264, 36);
            CusIDCB.TabIndex = 101;
            CusIDCB.Text = "Customer ID";
            CusIDCB.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            CusIDCB.SelectionChangeCommitted += CusIDCB_SelectionChangeCommitted;
            CusIDCB.SelectedValueChanged += CusIDCB_SelectedValueChanged;
            // 
            // BDateCB
            // 
            BDateCB.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BDateCB.Format = DateTimePickerFormat.Short;
            BDateCB.Location = new Point(46, 375);
            BDateCB.Margin = new Padding(4, 5, 4, 5);
            BDateCB.Name = "BDateCB";
            BDateCB.Size = new Size(264, 31);
            BDateCB.TabIndex = 102;
            // 
            // panel4
            // 
            panel4.Controls.Add(button2);
            panel4.Controls.Add(AddBtn);
            panel4.Location = new Point(46, 458);
            panel4.Margin = new Padding(4, 5, 4, 5);
            panel4.Name = "panel4";
            panel4.Size = new Size(319, 80);
            panel4.TabIndex = 103;
            // 
            // button2
            // 
            button2.BackColor = Color.Teal;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Tahoma", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.White;
            button2.ImageAlign = ContentAlignment.MiddleRight;
            button2.Location = new Point(128, 10);
            button2.Margin = new Padding(4, 5, 4, 5);
            button2.Name = "button2";
            button2.Padding = new Padding(7, 8, 7, 8);
            button2.Size = new Size(118, 57);
            button2.TabIndex = 105;
            button2.Text = "Remove";
            button2.TextAlign = ContentAlignment.MiddleLeft;
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // AddBtn
            // 
            AddBtn.BackColor = Color.Teal;
            AddBtn.FlatStyle = FlatStyle.Flat;
            AddBtn.Font = new Font("Tahoma", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AddBtn.ForeColor = Color.White;
            AddBtn.Image = (Image)resources.GetObject("AddBtn.Image");
            AddBtn.ImageAlign = ContentAlignment.MiddleRight;
            AddBtn.Location = new Point(6, 10);
            AddBtn.Margin = new Padding(4, 5, 4, 5);
            AddBtn.Name = "AddBtn";
            AddBtn.Padding = new Padding(7, 8, 7, 8);
            AddBtn.Size = new Size(118, 57);
            AddBtn.TabIndex = 104;
            AddBtn.Text = "Add";
            AddBtn.TextAlign = ContentAlignment.MiddleLeft;
            AddBtn.UseVisualStyleBackColor = false;
            AddBtn.Click += AddBtn_Click;
            // 
            // Search
            // 
            Search.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Search.Location = new Point(8, 36);
            Search.Margin = new Padding(4, 5, 4, 5);
            Search.Multiline = true;
            Search.Name = "Search";
            Search.Size = new Size(262, 104);
            Search.TabIndex = 94;
            Search.TextChanged += Search_TextChanged;
            Search.KeyDown += Search_KeyDown;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.Controls.Add(pictureBox9);
            groupBox1.Controls.Add(button3);
            groupBox1.Controls.Add(Search);
            groupBox1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(922, 232);
            groupBox1.Margin = new Padding(4, 5, 4, 5);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 5, 4, 5);
            groupBox1.Size = new Size(464, 148);
            groupBox1.TabIndex = 104;
            groupBox1.TabStop = false;
            groupBox1.Text = "Search By Product Name";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // pictureBox9
            // 
            pictureBox9.Dock = DockStyle.Right;
            pictureBox9.Image = (Image)resources.GetObject("pictureBox9.Image");
            pictureBox9.Location = new Point(289, 31);
            pictureBox9.Margin = new Padding(4, 5, 4, 5);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(61, 112);
            pictureBox9.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox9.TabIndex = 5;
            pictureBox9.TabStop = false;
            pictureBox9.Click += pictureBox9_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.Teal;
            button3.Dock = DockStyle.Right;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Tahoma", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.ForeColor = Color.White;
            button3.Location = new Point(350, 31);
            button3.Margin = new Padding(0);
            button3.Name = "button3";
            button3.Padding = new Padding(7, 8, 7, 8);
            button3.Size = new Size(110, 112);
            button3.TabIndex = 105;
            button3.Text = "Search";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // ProductsDVG
            // 
            ProductsDVG.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            ProductsDVG.BackgroundColor = Color.White;
            ProductsDVG.BorderStyle = BorderStyle.Fixed3D;
            ProductsDVG.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ProductsDVG.GridColor = Color.DimGray;
            ProductsDVG.Location = new Point(922, 390);
            ProductsDVG.Margin = new Padding(4, 5, 4, 5);
            ProductsDVG.Name = "ProductsDVG";
            ProductsDVG.ReadOnly = true;
            ProductsDVG.RowHeadersWidth = 62;
            ProductsDVG.Size = new Size(454, 383);
            ProductsDVG.TabIndex = 89;
            ProductsDVG.CellContentClick += dataGridView1_CellContentClick;
            // 
            // SubTotal
            // 
            SubTotal.Location = new Point(116, 10);
            SubTotal.Margin = new Padding(4, 5, 4, 5);
            SubTotal.Name = "SubTotal";
            SubTotal.Size = new Size(173, 31);
            SubTotal.TabIndex = 106;
            // 
            // panel5
            // 
            panel5.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel5.BorderStyle = BorderStyle.FixedSingle;
            panel5.Controls.Add(label18);
            panel5.Controls.Add(label16);
            panel5.Controls.Add(TotalDiscount);
            panel5.Controls.Add(label17);
            panel5.Controls.Add(TotTaxTb);
            panel5.Controls.Add(PaymentCB);
            panel5.Controls.Add(GrdTotal);
            panel5.Controls.Add(discountTb);
            panel5.Controls.Add(label15);
            panel5.Controls.Add(VATtb);
            panel5.Controls.Add(label13);
            panel5.Controls.Add(SubTotal);
            panel5.Controls.Add(label12);
            panel5.Location = new Point(923, 783);
            panel5.Margin = new Padding(4, 5, 4, 5);
            panel5.Name = "panel5";
            panel5.Size = new Size(429, 201);
            panel5.TabIndex = 107;
            panel5.Paint += panel5_Paint;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label18.Location = new Point(13, 158);
            label18.Margin = new Padding(4, 0, 4, 0);
            label18.Name = "label18";
            label18.Size = new Size(92, 22);
            label18.TabIndex = 110;
            label18.Text = "Grd Total";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.Location = new Point(13, 112);
            label16.Margin = new Padding(4, 0, 4, 0);
            label16.Name = "label16";
            label16.Size = new Size(90, 22);
            label16.TabIndex = 110;
            label16.Text = "Discount";
            // 
            // TotalDiscount
            // 
            TotalDiscount.Location = new Point(276, 102);
            TotalDiscount.Margin = new Padding(4, 5, 4, 5);
            TotalDiscount.Name = "TotalDiscount";
            TotalDiscount.Size = new Size(105, 31);
            TotalDiscount.TabIndex = 109;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label17.Location = new Point(233, 113);
            label17.Margin = new Padding(4, 0, 4, 0);
            label17.Name = "label17";
            label17.Size = new Size(32, 22);
            label17.TabIndex = 108;
            label17.Text = "%";
            // 
            // TotTaxTb
            // 
            TotTaxTb.Enabled = false;
            TotTaxTb.Location = new Point(274, 57);
            TotTaxTb.Margin = new Padding(4, 5, 4, 5);
            TotTaxTb.Name = "TotTaxTb";
            TotTaxTb.Size = new Size(105, 31);
            TotTaxTb.TabIndex = 109;
            // 
            // PaymentCB
            // 
            PaymentCB.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            PaymentCB.FormattingEnabled = true;
            PaymentCB.Items.AddRange(new object[] { "Momo", "Cash", "Credit", "Installment" });
            PaymentCB.Location = new Point(241, 145);
            PaymentCB.Margin = new Padding(4, 5, 4, 5);
            PaymentCB.Name = "PaymentCB";
            PaymentCB.Size = new Size(184, 36);
            PaymentCB.TabIndex = 101;
            PaymentCB.Text = "Payment Method";
            PaymentCB.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // GrdTotal
            // 
            GrdTotal.Location = new Point(117, 148);
            GrdTotal.Margin = new Padding(4, 5, 4, 5);
            GrdTotal.Name = "GrdTotal";
            GrdTotal.Size = new Size(105, 31);
            GrdTotal.TabIndex = 106;
            GrdTotal.TextChanged += GrdTotal_TextChanged;
         //   GrdTotal.KeyDown += GrdTotal_KeyDown;
            // 
            // discountTb
            // 
            discountTb.Location = new Point(117, 103);
            discountTb.Margin = new Padding(4, 5, 4, 5);
            discountTb.Name = "discountTb";
            discountTb.Size = new Size(105, 31);
            discountTb.TabIndex = 106;
            discountTb.TextChanged += discountTb_TextChanged;
            discountTb.KeyPress += discountTb_KeyPress;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.Location = new Point(236, 67);
            label15.Margin = new Padding(4, 0, 4, 0);
            label15.Name = "label15";
            label15.Size = new Size(32, 22);
            label15.TabIndex = 108;
            label15.Text = "%";
            // 
            // VATtb
            // 
            VATtb.Location = new Point(117, 58);
            VATtb.Margin = new Padding(4, 5, 4, 5);
            VATtb.Name = "VATtb";
            VATtb.Size = new Size(105, 31);
            VATtb.TabIndex = 106;
            VATtb.TextChanged += VATtb_TextChanged;
            VATtb.KeyDown += VATtb_KeyDown;
            VATtb.KeyPress += VATtb_KeyPress;
            VATtb.MouseLeave += VATtb_MouseLeave;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(13, 67);
            label13.Margin = new Padding(4, 0, 4, 0);
            label13.Name = "label13";
            label13.Size = new Size(45, 22);
            label13.TabIndex = 107;
            label13.Text = "VAT";
            // 
            // label19
            // 
            label19.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label19.AutoSize = true;
            label19.Font = new Font("Tahoma", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label19.Location = new Point(338, 342);
            label19.Margin = new Padding(4, 0, 4, 0);
            label19.Name = "label19";
            label19.Size = new Size(114, 28);
            label19.TabIndex = 92;
            label19.Text = "Quantity";
            label19.Click += label14_Click;
            // 
            // Quantity
            // 
            Quantity.Location = new Point(339, 375);
            Quantity.Margin = new Padding(4, 5, 4, 5);
            Quantity.Name = "Quantity";
            Quantity.Size = new Size(157, 31);
            Quantity.TabIndex = 96;
            Quantity.TextAlign = HorizontalAlignment.Center;
            Quantity.TextChanged += SupName_TextChanged;
            Quantity.KeyDown += Quantity_KeyDown;
            // 
            // printDocument1
            // 
            printDocument1.PrintPage += printDocument1_PrintPage;
            // 
            // printPreviewDialog1
            // 
            printPreviewDialog1.AutoScrollMargin = new Size(0, 0);
            printPreviewDialog1.AutoScrollMinSize = new Size(0, 0);
            printPreviewDialog1.ClientSize = new Size(400, 300);
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.Enabled = true;
            printPreviewDialog1.Icon = (Icon)resources.GetObject("printPreviewDialog1.Icon");
            printPreviewDialog1.Name = "printPreviewDialog1";
            printPreviewDialog1.Visible = false;
            printPreviewDialog1.Load += printPreviewDialog1_Load;
            // 
            // BtnEdit
            // 
            BtnEdit.BackColor = Color.Teal;
            BtnEdit.FlatStyle = FlatStyle.Flat;
            BtnEdit.Font = new Font("Trebuchet MS", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnEdit.ForeColor = Color.White;
            BtnEdit.Image = (Image)resources.GetObject("BtnEdit.Image");
            BtnEdit.ImageAlign = ContentAlignment.MiddleRight;
            BtnEdit.Location = new Point(613, 469);
            BtnEdit.Margin = new Padding(4, 5, 4, 5);
            BtnEdit.Name = "BtnEdit";
            BtnEdit.Padding = new Padding(29, 0, 0, 0);
            BtnEdit.Size = new Size(154, 57);
            BtnEdit.TabIndex = 98;
            BtnEdit.Text = "Sale";
            BtnEdit.TextAlign = ContentAlignment.MiddleLeft;
            BtnEdit.UseVisualStyleBackColor = false;
            BtnEdit.Click += button1_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Teal;
            panel2.Controls.Add(label8);
            panel2.Location = new Point(1234, 125);
            panel2.Margin = new Padding(4, 5, 4, 5);
            panel2.Name = "panel2";
            panel2.Size = new Size(154, 58);
            panel2.TabIndex = 108;
           /// panel2.Paint += panel2_Paint_1;
            // 
            // button1
            // 
            button1.BackColor = Color.Teal;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Transparent;
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.ImageAlign = ContentAlignment.MiddleRight;
            button1.Location = new Point(454, 469);
            button1.Margin = new Padding(4, 5, 4, 5);
            button1.Name = "button1";
            button1.Padding = new Padding(29, 0, 0, 0);
            button1.Size = new Size(154, 57);
            button1.TabIndex = 110;
            button1.Text = "Reset";
            button1.TextAlign = ContentAlignment.MiddleLeft;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // button4
            // 
            button4.BackColor = Color.Teal;
            button4.BackgroundImageLayout = ImageLayout.Stretch;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button4.ForeColor = Color.White;
            button4.Location = new Point(1056, 125);
            button4.Margin = new Padding(4, 5, 4, 5);
            button4.Name = "button4";
            button4.Size = new Size(180, 58);
            button4.TabIndex = 111;
            button4.Text = "View Expiring";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.FromArgb(192, 0, 0);
            label4.Font = new Font("Consolas", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(98, 96);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(164, 23);
            label4.TabIndex = 113;
            label4.Text = "Today's Sales:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Teal;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(311, 127);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(0, 32);
            label5.TabIndex = 114;
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.Teal;
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox2.ForeColor = Color.White;
            textBox2.Location = new Point(46, 125);
            textBox2.Margin = new Padding(4, 5, 4, 5);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(265, 75);
            textBox2.TabIndex = 116;
            // 
            // button5
            // 
            button5.BackColor = Color.Yellow;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button5.Location = new Point(922, 125);
            button5.Margin = new Padding(4, 5, 4, 5);
            button5.Name = "button5";
            button5.Size = new Size(126, 58);
            button5.TabIndex = 117;
            button5.Text = "Sold Items";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // Billing
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1400, 1050);
            Controls.Add(button5);
            Controls.Add(textBox2);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(button4);
            Controls.Add(button1);
            Controls.Add(panel5);
            Controls.Add(groupBox1);
            Controls.Add(panel4);
            Controls.Add(BDateCB);
            Controls.Add(CusIDCB);
            Controls.Add(label10);
            Controls.Add(ProductsDVG);
            Controls.Add(BillDGV);
            Controls.Add(label19);
            Controls.Add(label14);
            Controls.Add(pictureBox1);
            Controls.Add(BtnEdit);
            Controls.Add(Quantity);
            Controls.Add(CusNameCB);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 5, 4, 5);
            Name = "Billing";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Billing";
            Load += Billing_Load;
            ((System.ComponentModel.ISupportInitialize)BillDGV).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel4.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            ((System.ComponentModel.ISupportInitialize)ProductsDVG).EndInit();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label12;
        private Label label10;
        private DataGridView BillDGV;
        private Label label14;
        private Label label8;
        private PictureBox pictureBox1;
        private Label label3;
        private Panel panel1;
        private Label label2;
        private PictureBox pictureBox2;
        private TextBox CusNameCB;
        private ComboBox CusIDCB;
        private DateTimePicker BDateCB;
        private Panel panel4;
        private Button AddBtn;
        private TextBox Search;
        private GroupBox groupBox1;
        private Button button3;
        private DataGridView ProductsDVG;
        private TextBox SubTotal;
        private Panel panel5;
        private TextBox VATtb;
        private Label label13;
        private Label label18;
        private Label label16;
        private TextBox TotalDiscount;
        private Label label17;
        private TextBox TotTaxTb;
        private ComboBox PaymentCB;
        private TextBox GrdTotal;
        private TextBox discountTb;
        private Label label15;
        private Button button2;
        private PictureBox pictureBox9;
#pragma warning disable CS0169 // The field 'Billing.QtyTb' is never used
        private TextBox QtyTb;
#pragma warning restore CS0169 // The field 'Billing.QtyTb' is never used
        private Label label19;
        private TextBox Quantity;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private PrintPreviewDialog printPreviewDialog1;
        private Button BtnEdit;
        private Panel panel2;
        private Button button1;
        private Button button4;
        private Label label4;
        private Label label5;
        private TextBox textBox2;
        private Button button5;
        //  private TextBox QtyTb;
    }
}