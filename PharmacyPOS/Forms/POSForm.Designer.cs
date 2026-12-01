namespace PharmacyPOS.Forms
{
    partial class POSForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            pnlTop = new Panel();
            lblPharmName = new Label();
            lblCashier = new Label();
            lblDateTime = new Label();
            btnLogout = new Button();
            pnlLeft = new Panel();
            pnlAddRow = new Panel();
            btnAddToCart = new Button();
            numQty = new NumericUpDown();
            lblQty = new Label();
            pnlResult = new Panel();
            lblFoundName = new Label();
            lblFoundPrice = new Label();
            lblPharmPrice = new Label();
            pnlSearchRow = new Panel();
            btnSearch = new Button();
            txtBarcode = new TextBox();
            lblSearchTitle = new Label();
            dgvCart = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colRow = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colQty = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();
            colDel = new DataGridViewTextBoxColumn();
            pnlBottom = new Panel();
            pnlBottomRight = new Panel();
            btnCompleteSale = new Button();
            btnNewSale = new Button();
            btnPrint = new Button();
            pnlBottomLeft = new Panel();
            lblSummary = new Label();
            pnlTotals = new Panel();
            lblTotalLbl = new Label();
            lblTotal = new Label();
            lblFinalLbl = new Label();
            lblFinalTotal = new Label();
            pnlDiscountRow = new Panel();
            lblDiscountLbl = new Label();
            numDiscount = new NumericUpDown();
            pnlTop.SuspendLayout();
            pnlLeft.SuspendLayout();
            pnlAddRow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numQty).BeginInit();
            pnlResult.SuspendLayout();
            pnlSearchRow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            pnlBottom.SuspendLayout();
            pnlBottomRight.SuspendLayout();
            pnlBottomLeft.SuspendLayout();
            pnlTotals.SuspendLayout();
            pnlDiscountRow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDiscount).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(44, 62, 80);
            pnlTop.Controls.Add(lblPharmName);
            pnlTop.Controls.Add(lblCashier);
            pnlTop.Controls.Add(lblDateTime);
            pnlTop.Controls.Add(btnLogout);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(12, 0, 12, 0);
            pnlTop.Size = new Size(1006, 65);
            pnlTop.TabIndex = 3;
            // 
            // lblPharmName
            // 
            lblPharmName.Dock = DockStyle.Left;
            lblPharmName.Font = new Font("Arial", 17F, FontStyle.Bold);
            lblPharmName.ForeColor = Color.White;
            lblPharmName.Location = new Point(232, 0);
            lblPharmName.Name = "lblPharmName";
            lblPharmName.Size = new Size(280, 65);
            lblPharmName.TabIndex = 0;
            lblPharmName.Text = "💊 صيدلية النور";
            lblPharmName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCashier
            // 
            lblCashier.Dock = DockStyle.Left;
            lblCashier.Font = new Font("Arial", 9F);
            lblCashier.ForeColor = Color.FromArgb(180, 200, 220);
            lblCashier.Location = new Point(12, 0);
            lblCashier.Name = "lblCashier";
            lblCashier.Size = new Size(220, 65);
            lblCashier.TabIndex = 1;
            lblCashier.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDateTime
            // 
            lblDateTime.Dock = DockStyle.Fill;
            lblDateTime.Font = new Font("Consolas", 14F, FontStyle.Bold);
            lblDateTime.ForeColor = Color.FromArgb(241, 196, 15);
            lblDateTime.Location = new Point(12, 0);
            lblDateTime.Name = "lblDateTime";
            lblDateTime.Size = new Size(882, 65);
            lblDateTime.TabIndex = 2;
            lblDateTime.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(192, 57, 43);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Dock = DockStyle.Right;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Arial", 10F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(894, 0);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(100, 65);
            btnLogout.TabIndex = 3;
            btnLogout.Text = "🚪 خروج";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += BtnLogout_Click;
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.FromArgb(240, 244, 248);
            pnlLeft.Controls.Add(pnlAddRow);
            pnlLeft.Controls.Add(pnlResult);
            pnlLeft.Controls.Add(pnlSearchRow);
            pnlLeft.Controls.Add(lblSearchTitle);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(0, 65);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Padding = new Padding(12);
            pnlLeft.Size = new Size(420, 408);
            pnlLeft.TabIndex = 1;
            // 
            // pnlAddRow
            // 
            pnlAddRow.BackColor = Color.Transparent;
            pnlAddRow.Controls.Add(btnAddToCart);
            pnlAddRow.Controls.Add(numQty);
            pnlAddRow.Controls.Add(lblQty);
            pnlAddRow.Dock = DockStyle.Top;
            pnlAddRow.Location = new Point(12, 208);
            pnlAddRow.Name = "pnlAddRow";
            pnlAddRow.Padding = new Padding(0, 6, 0, 0);
            pnlAddRow.Size = new Size(396, 55);
            pnlAddRow.TabIndex = 0;
            // 
            // btnAddToCart
            // 
            btnAddToCart.BackColor = Color.FromArgb(39, 174, 96);
            btnAddToCart.Cursor = Cursors.Hand;
            btnAddToCart.Dock = DockStyle.Fill;
            btnAddToCart.FlatAppearance.BorderSize = 0;
            btnAddToCart.FlatStyle = FlatStyle.Flat;
            btnAddToCart.Font = new Font("Arial", 11F, FontStyle.Bold);
            btnAddToCart.ForeColor = Color.White;
            btnAddToCart.Location = new Point(0, 6);
            btnAddToCart.Name = "btnAddToCart";
            btnAddToCart.Size = new Size(251, 49);
            btnAddToCart.TabIndex = 0;
            btnAddToCart.Text = "➕  إضافة للسلة";
            btnAddToCart.UseVisualStyleBackColor = false;
            btnAddToCart.Click += BtnAddToCart_Click;
            // 
            // numQty
            // 
            numQty.Dock = DockStyle.Right;
            numQty.Font = new Font("Arial", 12F, FontStyle.Bold);
            numQty.Location = new Point(251, 6);
            numQty.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            numQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQty.Name = "numQty";
            numQty.Size = new Size(80, 30);
            numQty.TabIndex = 1;
            numQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblQty
            // 
            lblQty.Dock = DockStyle.Right;
            lblQty.Font = new Font("Arial", 11F, FontStyle.Bold);
            lblQty.ForeColor = Color.FromArgb(44, 62, 80);
            lblQty.Location = new Point(331, 6);
            lblQty.Name = "lblQty";
            lblQty.Size = new Size(65, 49);
            lblQty.TabIndex = 2;
            lblQty.Text = "الكمية:";
            lblQty.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlResult
            // 
            pnlResult.BackColor = Color.White;
            pnlResult.BorderStyle = BorderStyle.FixedSingle;
            pnlResult.Controls.Add(lblFoundName);
            pnlResult.Controls.Add(lblFoundPrice);
            pnlResult.Controls.Add(lblPharmPrice);
            pnlResult.Dock = DockStyle.Top;
            pnlResult.Location = new Point(12, 98);
            pnlResult.Margin = new Padding(0, 8, 0, 0);
            pnlResult.Name = "pnlResult";
            pnlResult.Size = new Size(396, 110);
            pnlResult.TabIndex = 1;
            pnlResult.Visible = false;
            // 
            // lblFoundName
            // 
            lblFoundName.Dock = DockStyle.Top;
            lblFoundName.Font = new Font("Arial", 13F, FontStyle.Bold);
            lblFoundName.Location = new Point(0, 58);
            lblFoundName.Name = "lblFoundName";
            lblFoundName.Size = new Size(394, 38);
            lblFoundName.TabIndex = 0;
            lblFoundName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblFoundPrice
            // 
            lblFoundPrice.Dock = DockStyle.Top;
            lblFoundPrice.Font = new Font("Arial", 11F);
            lblFoundPrice.ForeColor = Color.FromArgb(41, 128, 185);
            lblFoundPrice.Location = new Point(0, 26);
            lblFoundPrice.Name = "lblFoundPrice";
            lblFoundPrice.Size = new Size(394, 32);
            lblFoundPrice.TabIndex = 1;
            lblFoundPrice.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPharmPrice
            // 
            lblPharmPrice.Dock = DockStyle.Top;
            lblPharmPrice.Font = new Font("Arial", 10F);
            lblPharmPrice.ForeColor = Color.FromArgb(127, 140, 141);
            lblPharmPrice.Location = new Point(0, 0);
            lblPharmPrice.Name = "lblPharmPrice";
            lblPharmPrice.Size = new Size(394, 26);
            lblPharmPrice.TabIndex = 2;
            lblPharmPrice.TextAlign = ContentAlignment.MiddleCenter;
            lblPharmPrice.Visible = false;
            // 
            // pnlSearchRow
            // 
            pnlSearchRow.BackColor = Color.Transparent;
            pnlSearchRow.Controls.Add(btnSearch);
            pnlSearchRow.Controls.Add(txtBarcode);
            pnlSearchRow.Dock = DockStyle.Top;
            pnlSearchRow.Location = new Point(12, 50);
            pnlSearchRow.Name = "pnlSearchRow";
            pnlSearchRow.Size = new Size(396, 48);
            pnlSearchRow.TabIndex = 2;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(52, 152, 219);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.Dock = DockStyle.Right;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Arial", 11F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(286, 0);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(110, 48);
            btnSearch.TabIndex = 0;
            btnSearch.Text = "بحث 🔍";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += BtnSearch_Click;
            // 
            // txtBarcode
            // 
            txtBarcode.Dock = DockStyle.Fill;
            txtBarcode.Font = new Font("Arial", 13F, FontStyle.Bold);
            txtBarcode.Location = new Point(0, 0);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.PlaceholderText = "اكتب الباركود أو اسم الدواء...";
            txtBarcode.Size = new Size(396, 32);
            txtBarcode.TabIndex = 1;
            txtBarcode.TextAlign = HorizontalAlignment.Right;
            txtBarcode.TextChanged += txtBarcode_TextChanged;
            // 
            // lblSearchTitle
            // 
            lblSearchTitle.Dock = DockStyle.Top;
            lblSearchTitle.Font = new Font("Arial", 12F, FontStyle.Bold);
            lblSearchTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblSearchTitle.Location = new Point(12, 12);
            lblSearchTitle.Name = "lblSearchTitle";
            lblSearchTitle.Size = new Size(396, 38);
            lblSearchTitle.TabIndex = 3;
            lblSearchTitle.Text = "🔍 بحث بالباركود أو اسم الدواء";
            lblSearchTitle.TextAlign = ContentAlignment.BottomRight;
            // 
            // dgvCart
            // 
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(44, 62, 80);
            dataGridViewCellStyle1.Font = new Font("Arial", 11F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvCart.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvCart.ColumnHeadersHeight = 42;
            dgvCart.Columns.AddRange(new DataGridViewColumn[] { colId, colRow, colName, colQty, colPrice, colTotal, colDel });
            dgvCart.Dock = DockStyle.Fill;
            dgvCart.Font = new Font("Arial", 11F);
            dgvCart.GridColor = Color.FromArgb(220, 230, 240);
            dgvCart.Location = new Point(420, 65);
            dgvCart.Name = "dgvCart";
            dgvCart.ReadOnly = true;
            dgvCart.RowHeadersVisible = false;
            dgvCart.RowHeadersWidth = 51;
            dgvCart.RowTemplate.Height = 38;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.Size = new Size(586, 408);
            dgvCart.TabIndex = 0;
            dgvCart.CellClick += DgvCart_CellClick;
            // 
            // colId
            // 
            colId.HeaderText = "ID";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            colId.ReadOnly = true;
            colId.Visible = false;
            // 
            // colRow
            // 
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colRow.DefaultCellStyle = dataGridViewCellStyle2;
            colRow.FillWeight = 5F;
            colRow.HeaderText = "#";
            colRow.MinimumWidth = 6;
            colRow.Name = "colRow";
            colRow.ReadOnly = true;
            // 
            // colName
            // 
            colName.FillWeight = 45F;
            colName.HeaderText = "اسم الدواء";
            colName.MinimumWidth = 6;
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colQty
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colQty.DefaultCellStyle = dataGridViewCellStyle3;
            colQty.FillWeight = 12F;
            colQty.HeaderText = "الكمية";
            colQty.MinimumWidth = 6;
            colQty.Name = "colQty";
            colQty.ReadOnly = true;
            // 
            // colPrice
            // 
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colPrice.DefaultCellStyle = dataGridViewCellStyle4;
            colPrice.FillWeight = 18F;
            colPrice.HeaderText = "سعر الوحدة";
            colPrice.MinimumWidth = 6;
            colPrice.Name = "colPrice";
            colPrice.ReadOnly = true;
            // 
            // colTotal
            // 
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colTotal.DefaultCellStyle = dataGridViewCellStyle5;
            colTotal.FillWeight = 18F;
            colTotal.HeaderText = "الإجمالي";
            colTotal.MinimumWidth = 6;
            colTotal.Name = "colTotal";
            colTotal.ReadOnly = true;
            // 
            // colDel
            // 
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colDel.DefaultCellStyle = dataGridViewCellStyle6;
            colDel.FillWeight = 10F;
            colDel.HeaderText = "🗑️ حذف";
            colDel.MinimumWidth = 6;
            colDel.Name = "colDel";
            colDel.ReadOnly = true;
            // 
            // pnlBottom
            // 
            pnlBottom.BackColor = Color.FromArgb(30, 42, 54);
            pnlBottom.Controls.Add(pnlBottomRight);
            pnlBottom.Controls.Add(pnlBottomLeft);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(0, 473);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new Size(1006, 130);
            pnlBottom.TabIndex = 2;
            // 
            // pnlBottomRight
            // 
            pnlBottomRight.BackColor = Color.Transparent;
            pnlBottomRight.Controls.Add(btnCompleteSale);
            pnlBottomRight.Controls.Add(btnNewSale);
            pnlBottomRight.Controls.Add(btnPrint);
            pnlBottomRight.Dock = DockStyle.Right;
            pnlBottomRight.Location = new Point(586, 0);
            pnlBottomRight.Name = "pnlBottomRight";
            pnlBottomRight.Padding = new Padding(10, 8, 15, 8);
            pnlBottomRight.Size = new Size(420, 130);
            pnlBottomRight.TabIndex = 0;
            // 
            // btnCompleteSale
            // 
            btnCompleteSale.BackColor = Color.FromArgb(39, 174, 96);
            btnCompleteSale.Cursor = Cursors.Hand;
            btnCompleteSale.Dock = DockStyle.Bottom;
            btnCompleteSale.Enabled = false;
            btnCompleteSale.FlatAppearance.BorderSize = 0;
            btnCompleteSale.FlatStyle = FlatStyle.Flat;
            btnCompleteSale.Font = new Font("Arial", 14F, FontStyle.Bold);
            btnCompleteSale.ForeColor = Color.White;
            btnCompleteSale.Location = new Point(10, 76);
            btnCompleteSale.Name = "btnCompleteSale";
            btnCompleteSale.Size = new Size(395, 46);
            btnCompleteSale.TabIndex = 0;
            btnCompleteSale.Text = "✅  إنهاء البيع";
            btnCompleteSale.UseVisualStyleBackColor = false;
            btnCompleteSale.Click += BtnCompleteSale_Click;
            // 
            // btnNewSale
            // 
            btnNewSale.BackColor = Color.FromArgb(230, 126, 34);
            btnNewSale.Cursor = Cursors.Hand;
            btnNewSale.Dock = DockStyle.Top;
            btnNewSale.FlatAppearance.BorderSize = 0;
            btnNewSale.FlatStyle = FlatStyle.Flat;
            btnNewSale.Font = new Font("Arial", 10F, FontStyle.Bold);
            btnNewSale.ForeColor = Color.White;
            btnNewSale.Location = new Point(10, 46);
            btnNewSale.Name = "btnNewSale";
            btnNewSale.Size = new Size(395, 38);
            btnNewSale.TabIndex = 1;
            btnNewSale.Text = "🔄 فاتورة جديدة";
            btnNewSale.UseVisualStyleBackColor = false;
            btnNewSale.Click += BtnNewSale_Click;
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.FromArgb(52, 73, 94);
            btnPrint.Cursor = Cursors.Hand;
            btnPrint.Dock = DockStyle.Top;
            btnPrint.FlatAppearance.BorderSize = 0;
            btnPrint.FlatStyle = FlatStyle.Flat;
            btnPrint.Font = new Font("Arial", 10F, FontStyle.Bold);
            btnPrint.ForeColor = Color.White;
            btnPrint.Location = new Point(10, 8);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(395, 38);
            btnPrint.TabIndex = 2;
            btnPrint.Text = "🖨️ طباعة آخر فاتورة";
            btnPrint.UseVisualStyleBackColor = false;
            btnPrint.Click += BtnPrint_Click;
            // 
            // pnlBottomLeft
            // 
            pnlBottomLeft.BackColor = Color.Transparent;
            pnlBottomLeft.Controls.Add(lblSummary);
            pnlBottomLeft.Controls.Add(pnlTotals);
            pnlBottomLeft.Controls.Add(pnlDiscountRow);
            pnlBottomLeft.Dock = DockStyle.Fill;
            pnlBottomLeft.Location = new Point(0, 0);
            pnlBottomLeft.Name = "pnlBottomLeft";
            pnlBottomLeft.Padding = new Padding(15, 8, 15, 8);
            pnlBottomLeft.Size = new Size(1006, 130);
            pnlBottomLeft.TabIndex = 1;
            // 
            // lblSummary
            // 
            lblSummary.Dock = DockStyle.Bottom;
            lblSummary.Font = new Font("Arial", 9F);
            lblSummary.ForeColor = Color.FromArgb(140, 160, 180);
            lblSummary.Location = new Point(15, 102);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(976, 20);
            lblSummary.TabIndex = 0;
            lblSummary.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlTotals
            // 
            pnlTotals.BackColor = Color.Transparent;
            pnlTotals.Controls.Add(lblTotalLbl);
            pnlTotals.Controls.Add(lblTotal);
            pnlTotals.Controls.Add(lblFinalLbl);
            pnlTotals.Controls.Add(lblFinalTotal);
            pnlTotals.Dock = DockStyle.Top;
            pnlTotals.Location = new Point(15, 46);
            pnlTotals.Name = "pnlTotals";
            pnlTotals.Size = new Size(976, 55);
            pnlTotals.TabIndex = 1;
            // 
            // lblTotalLbl
            // 
            lblTotalLbl.AutoSize = true;
            lblTotalLbl.Font = new Font("Arial", 10F);
            lblTotalLbl.ForeColor = Color.FromArgb(180, 200, 220);
            lblTotalLbl.Location = new Point(0, 4);
            lblTotalLbl.Name = "lblTotalLbl";
            lblTotalLbl.Size = new Size(61, 19);
            lblTotalLbl.TabIndex = 0;
            lblTotalLbl.Text = "الإجمالي:";
            // 
            // lblTotal
            // 
            lblTotal.Font = new Font("Arial", 11F, FontStyle.Bold);
            lblTotal.ForeColor = Color.White;
            lblTotal.Location = new Point(75, 2);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(200, 26);
            lblTotal.TabIndex = 1;
            // 
            // lblFinalLbl
            // 
            lblFinalLbl.AutoSize = true;
            lblFinalLbl.Font = new Font("Arial", 12F, FontStyle.Bold);
            lblFinalLbl.ForeColor = Color.FromArgb(241, 196, 15);
            lblFinalLbl.Location = new Point(0, 30);
            lblFinalLbl.Name = "lblFinalLbl";
            lblFinalLbl.Size = new Size(64, 24);
            lblFinalLbl.TabIndex = 2;
            lblFinalLbl.Text = "الصافي:";
            // 
            // lblFinalTotal
            // 
            lblFinalTotal.Font = new Font("Arial", 14F, FontStyle.Bold);
            lblFinalTotal.ForeColor = Color.FromArgb(241, 196, 15);
            lblFinalTotal.Location = new Point(75, 28);
            lblFinalTotal.Name = "lblFinalTotal";
            lblFinalTotal.Size = new Size(250, 30);
            lblFinalTotal.TabIndex = 3;
            // 
            // pnlDiscountRow
            // 
            pnlDiscountRow.BackColor = Color.Transparent;
            pnlDiscountRow.Controls.Add(lblDiscountLbl);
            pnlDiscountRow.Controls.Add(numDiscount);
            pnlDiscountRow.Dock = DockStyle.Top;
            pnlDiscountRow.Location = new Point(15, 8);
            pnlDiscountRow.Name = "pnlDiscountRow";
            pnlDiscountRow.Size = new Size(976, 38);
            pnlDiscountRow.TabIndex = 2;
            // 
            // lblDiscountLbl
            // 
            lblDiscountLbl.Dock = DockStyle.Left;
            lblDiscountLbl.Font = new Font("Arial", 11F, FontStyle.Bold);
            lblDiscountLbl.ForeColor = Color.FromArgb(241, 196, 15);
            lblDiscountLbl.Location = new Point(140, 0);
            lblDiscountLbl.Name = "lblDiscountLbl";
            lblDiscountLbl.Size = new Size(130, 38);
            lblDiscountLbl.TabIndex = 0;
            lblDiscountLbl.Text = "الخصم (ج.م):";
            lblDiscountLbl.TextAlign = ContentAlignment.MiddleRight;
            // 
            // numDiscount
            // 
            numDiscount.DecimalPlaces = 2;
            numDiscount.Dock = DockStyle.Left;
            numDiscount.Font = new Font("Arial", 12F, FontStyle.Bold);
            numDiscount.ForeColor = Color.FromArgb(231, 76, 60);
            numDiscount.Location = new Point(0, 0);
            numDiscount.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            numDiscount.Name = "numDiscount";
            numDiscount.Size = new Size(140, 30);
            numDiscount.TabIndex = 1;
            // 
            // POSForm
            // 
            BackColor = Color.White;
            ClientSize = new Size(1006, 603);
            Controls.Add(dgvCart);
            Controls.Add(pnlLeft);
            Controls.Add(pnlBottom);
            Controls.Add(pnlTop);
            KeyPreview = true;
            MinimumSize = new Size(1024, 650);
            Name = "POSForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Text = "شاشة الكاشير — PharmacyPOS";
            WindowState = FormWindowState.Maximized;
            pnlTop.ResumeLayout(false);
            pnlLeft.ResumeLayout(false);
            pnlAddRow.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numQty).EndInit();
            pnlResult.ResumeLayout(false);
            pnlSearchRow.ResumeLayout(false);
            pnlSearchRow.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            pnlBottom.ResumeLayout(false);
            pnlBottomRight.ResumeLayout(false);
            pnlBottomLeft.ResumeLayout(false);
            pnlTotals.ResumeLayout(false);
            pnlTotals.PerformLayout();
            pnlDiscountRow.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numDiscount).EndInit();
            ResumeLayout(false);
        }

        private Panel           pnlTop;
        private Label           lblPharmName;
        private Label           lblDateTime;
        private Label           lblCashier;
        private Button          btnLogout;
        private Panel           pnlLeft;
        private Label           lblSearchTitle;
        private Panel           pnlSearchRow;
        private TextBox         txtBarcode;
        private Button          btnSearch;
        private Panel           pnlResult;
        private Label           lblFoundName;
        private Label           lblFoundPrice;
        private Label           lblPharmPrice;
        private Panel           pnlAddRow;
        private Label           lblQty;
        private NumericUpDown   numQty;
        private Button          btnAddToCart;
        private DataGridView    dgvCart;
        private Panel           pnlBottom;
        private Panel           pnlBottomLeft;
        private Panel           pnlDiscountRow;
        private Label           lblDiscountLbl;
        private NumericUpDown   numDiscount;
        private Panel           pnlTotals;
        private Label           lblTotalLbl;
        private Label           lblTotal;
        private Label           lblFinalLbl;
        private Label           lblFinalTotal;
        private Label           lblSummary;
        private Panel           pnlBottomRight;
        private Button          btnPrint;
        private Button          btnNewSale;
        private Button          btnCompleteSale;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colRow;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colQty;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colTotal;
        private DataGridViewTextBoxColumn colDel;
    }
}
