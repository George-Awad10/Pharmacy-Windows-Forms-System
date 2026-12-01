namespace PharmacyPOS.Forms
{
    partial class SalesReportForm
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
            pnlTop = new Panel();
            lblTitle = new Label();
            pnlFilter = new Panel();
            pnlDates = new Panel();
            dtpTo = new DateTimePicker();
            lblTo = new Label();
            dtpFrom = new DateTimePicker();
            lblFrom = new Label();
            pnlFilterBtns = new Panel();
            btnThisMonth = new Button();
            btnToday = new Button();
            btnSearch = new Button();
            dgvSales = new DataGridView();
            cInv = new DataGridViewTextBoxColumn();
            cDate2 = new DataGridViewTextBoxColumn();
            cCash = new DataGridViewTextBoxColumn();
            cTotal = new DataGridViewTextBoxColumn();
            cDisc = new DataGridViewTextBoxColumn();
            cNet = new DataGridViewTextBoxColumn();
            pnlStats = new Panel();
            lblInvoiceCount = new Label();
            lblTotalSales = new Label();
            lblTotalDiscounts = new Label();
            lblNetSales = new Label();
            pnlTop.SuspendLayout();
            pnlFilter.SuspendLayout();
            pnlDates.SuspendLayout();
            pnlFilterBtns.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSales).BeginInit();
            pnlStats.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(44, 62, 80);
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1276, 52);
            pnlTop.TabIndex = 3;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Arial", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1276, 52);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "📊 تقارير المبيعات اليومية والشهرية";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlFilter
            // 
            pnlFilter.BackColor = Color.FromArgb(245, 248, 250);
            pnlFilter.Controls.Add(pnlDates);
            pnlFilter.Controls.Add(pnlFilterBtns);
            pnlFilter.Dock = DockStyle.Top;
            pnlFilter.Location = new Point(0, 52);
            pnlFilter.Name = "pnlFilter";
            pnlFilter.Padding = new Padding(12, 8, 12, 8);
            pnlFilter.Size = new Size(1276, 58);
            pnlFilter.TabIndex = 2;
            // 
            // pnlDates
            // 
            pnlDates.BackColor = Color.Transparent;
            pnlDates.Controls.Add(dtpTo);
            pnlDates.Controls.Add(lblTo);
            pnlDates.Controls.Add(dtpFrom);
            pnlDates.Controls.Add(lblFrom);
            pnlDates.Dock = DockStyle.Fill;
            pnlDates.Location = new Point(392, 8);
            pnlDates.Name = "pnlDates";
            pnlDates.Size = new Size(872, 42);
            pnlDates.TabIndex = 1;
            pnlDates.Paint += pnlDates_Paint;
            // 
            // dtpTo
            // 
            dtpTo.Dock = DockStyle.Right;
            dtpTo.Font = new Font("Arial", 11F);
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(412, 0);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(140, 29);
            dtpTo.TabIndex = 3;
            // 
            // lblTo
            // 
            lblTo.Dock = DockStyle.Right;
            lblTo.Font = new Font("Arial", 11F, FontStyle.Bold);
            lblTo.Location = new Point(552, 0);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(50, 42);
            lblTo.TabIndex = 2;
            lblTo.Text = "إلى:";
            lblTo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dtpFrom
            // 
            dtpFrom.Dock = DockStyle.Right;
            dtpFrom.Font = new Font("Arial", 11F);
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(602, 0);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(140, 29);
            dtpFrom.TabIndex = 1;
            // 
            // lblFrom
            // 
            lblFrom.Dock = DockStyle.Right;
            lblFrom.Font = new Font("Arial", 11F, FontStyle.Bold);
            lblFrom.Location = new Point(742, 0);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(130, 42);
            lblFrom.TabIndex = 0;
            lblFrom.Text = "تصفية الفواتير من:";
            lblFrom.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlFilterBtns
            // 
            pnlFilterBtns.BackColor = Color.Transparent;
            pnlFilterBtns.Controls.Add(btnThisMonth);
            pnlFilterBtns.Controls.Add(btnToday);
            pnlFilterBtns.Controls.Add(btnSearch);
            pnlFilterBtns.Dock = DockStyle.Left;
            pnlFilterBtns.Location = new Point(12, 8);
            pnlFilterBtns.Name = "pnlFilterBtns";
            pnlFilterBtns.Size = new Size(380, 42);
            pnlFilterBtns.TabIndex = 0;
            // 
            // btnThisMonth
            // 
            btnThisMonth.BackColor = Color.FromArgb(230, 126, 34);
            btnThisMonth.Cursor = Cursors.Hand;
            btnThisMonth.Dock = DockStyle.Left;
            btnThisMonth.FlatAppearance.BorderSize = 0;
            btnThisMonth.FlatStyle = FlatStyle.Flat;
            btnThisMonth.Font = new Font("Arial", 10F, FontStyle.Bold);
            btnThisMonth.ForeColor = Color.White;
            btnThisMonth.Location = new Point(230, 0);
            btnThisMonth.Name = "btnThisMonth";
            btnThisMonth.Size = new Size(140, 42);
            btnThisMonth.TabIndex = 2;
            btnThisMonth.Text = "📆 هذا الشهر";
            btnThisMonth.UseVisualStyleBackColor = false;
            btnThisMonth.Click += BtnThisMonth_Click;
            // 
            // btnToday
            // 
            btnToday.BackColor = Color.FromArgb(39, 174, 96);
            btnToday.Cursor = Cursors.Hand;
            btnToday.Dock = DockStyle.Left;
            btnToday.FlatAppearance.BorderSize = 0;
            btnToday.FlatStyle = FlatStyle.Flat;
            btnToday.Font = new Font("Arial", 10F, FontStyle.Bold);
            btnToday.ForeColor = Color.White;
            btnToday.Location = new Point(110, 0);
            btnToday.Name = "btnToday";
            btnToday.Size = new Size(120, 42);
            btnToday.TabIndex = 1;
            btnToday.Text = "📅 اليوم";
            btnToday.UseVisualStyleBackColor = false;
            btnToday.Click += BtnToday_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(52, 152, 219);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.Dock = DockStyle.Left;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Arial", 10F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(0, 0);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(110, 42);
            btnSearch.TabIndex = 0;
            btnSearch.Text = "🔍 بحث";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += BtnSearch_Click;
            // 
            // dgvSales
            // 
            dgvSales.AllowUserToAddRows = false;
            dgvSales.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvSales.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSales.BackgroundColor = Color.White;
            dgvSales.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(44, 62, 80);
            dataGridViewCellStyle2.Font = new Font("Arial", 11F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvSales.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvSales.ColumnHeadersHeight = 40;
            dgvSales.Columns.AddRange(new DataGridViewColumn[] { cInv, cDate2, cCash, cTotal, cDisc, cNet });
            dgvSales.Dock = DockStyle.Fill;
            dgvSales.Font = new Font("Arial", 11F);
            dgvSales.GridColor = Color.FromArgb(220, 230, 240);
            dgvSales.Location = new Point(0, 110);
            dgvSales.Name = "dgvSales";
            dgvSales.ReadOnly = true;
            dgvSales.RowHeadersVisible = false;
            dgvSales.RowHeadersWidth = 51;
            dgvSales.RowTemplate.Height = 36;
            dgvSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSales.Size = new Size(1276, 56);
            dgvSales.TabIndex = 0;
            dgvSales.CellContentClick += dgvSales_CellContentClick;
            // 
            // cInv
            // 
            cInv.FillWeight = 20F;
            cInv.HeaderText = "رقم الفاتورة";
            cInv.MinimumWidth = 6;
            cInv.Name = "cInv";
            cInv.ReadOnly = true;
            // 
            // cDate2
            // 
            cDate2.FillWeight = 22F;
            cDate2.HeaderText = "التاريخ والوقت";
            cDate2.MinimumWidth = 6;
            cDate2.Name = "cDate2";
            cDate2.ReadOnly = true;
            // 
            // cCash
            // 
            cCash.FillWeight = 20F;
            cCash.HeaderText = "الكاشير";
            cCash.MinimumWidth = 6;
            cCash.Name = "cCash";
            cCash.ReadOnly = true;
            // 
            // cTotal
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            cTotal.DefaultCellStyle = dataGridViewCellStyle3;
            cTotal.FillWeight = 14F;
            cTotal.HeaderText = "الإجمالي";
            cTotal.MinimumWidth = 6;
            cTotal.Name = "cTotal";
            cTotal.ReadOnly = true;
            // 
            // cDisc
            // 
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            cDisc.DefaultCellStyle = dataGridViewCellStyle4;
            cDisc.FillWeight = 11F;
            cDisc.HeaderText = "الخصم";
            cDisc.MinimumWidth = 6;
            cDisc.Name = "cDisc";
            cDisc.ReadOnly = true;
            // 
            // cNet
            // 
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            cNet.DefaultCellStyle = dataGridViewCellStyle5;
            cNet.FillWeight = 14F;
            cNet.HeaderText = "الصافي";
            cNet.MinimumWidth = 6;
            cNet.Name = "cNet";
            cNet.ReadOnly = true;
            // 
            // pnlStats
            // 
            pnlStats.BackColor = Color.FromArgb(30, 42, 54);
            pnlStats.Controls.Add(lblInvoiceCount);
            pnlStats.Controls.Add(lblTotalSales);
            pnlStats.Controls.Add(lblTotalDiscounts);
            pnlStats.Controls.Add(lblNetSales);
            pnlStats.Dock = DockStyle.Bottom;
            pnlStats.Location = new Point(0, 166);
            pnlStats.Name = "pnlStats";
            pnlStats.Padding = new Padding(15, 0, 15, 0);
            pnlStats.Size = new Size(1276, 55);
            pnlStats.TabIndex = 1;
            // 
            // lblInvoiceCount
            // 
            lblInvoiceCount.Dock = DockStyle.Left;
            lblInvoiceCount.Font = new Font("Arial", 11F, FontStyle.Bold);
            lblInvoiceCount.ForeColor = Color.White;
            lblInvoiceCount.Location = new Point(535, 0);
            lblInvoiceCount.Name = "lblInvoiceCount";
            lblInvoiceCount.Size = new Size(200, 55);
            lblInvoiceCount.TabIndex = 0;
            lblInvoiceCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTotalSales
            // 
            lblTotalSales.Dock = DockStyle.Left;
            lblTotalSales.Font = new Font("Arial", 11F, FontStyle.Bold);
            lblTotalSales.ForeColor = Color.FromArgb(46, 204, 113);
            lblTotalSales.Location = new Point(275, 0);
            lblTotalSales.Name = "lblTotalSales";
            lblTotalSales.Size = new Size(260, 55);
            lblTotalSales.TabIndex = 1;
            lblTotalSales.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTotalDiscounts
            // 
            lblTotalDiscounts.Dock = DockStyle.Left;
            lblTotalDiscounts.Font = new Font("Arial", 11F, FontStyle.Bold);
            lblTotalDiscounts.ForeColor = Color.FromArgb(231, 76, 60);
            lblTotalDiscounts.Location = new Point(15, 0);
            lblTotalDiscounts.Name = "lblTotalDiscounts";
            lblTotalDiscounts.Size = new Size(260, 55);
            lblTotalDiscounts.TabIndex = 2;
            lblTotalDiscounts.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblNetSales
            // 
            lblNetSales.Dock = DockStyle.Fill;
            lblNetSales.Font = new Font("Arial", 12F, FontStyle.Bold);
            lblNetSales.ForeColor = Color.FromArgb(241, 196, 15);
            lblNetSales.Location = new Point(15, 0);
            lblNetSales.Name = "lblNetSales";
            lblNetSales.Size = new Size(1246, 55);
            lblNetSales.TabIndex = 3;
            lblNetSales.TextAlign = ContentAlignment.MiddleRight;
            // 
            // SalesReportForm
            // 
            BackColor = Color.White;
            ClientSize = new Size(1276, 221);
            Controls.Add(dgvSales);
            Controls.Add(pnlStats);
            Controls.Add(pnlFilter);
            Controls.Add(pnlTop);
            Name = "SalesReportForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            pnlTop.ResumeLayout(false);
            pnlFilter.ResumeLayout(false);
            pnlDates.ResumeLayout(false);
            pnlFilterBtns.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSales).EndInit();
            pnlStats.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel pnlTop;
        private Label lblTitle;
        private Panel pnlFilter;
        private Panel pnlDates;
        private Label lblFrom;
        private DateTimePicker dtpFrom;
        private Label lblTo;
        private DateTimePicker dtpTo;
        private Panel pnlFilterBtns;
        private Button btnSearch;
        private Button btnToday;
        private Button btnThisMonth;
        private DataGridView dgvSales;
        private Panel pnlStats;
        private Label lblInvoiceCount;
        private Label lblTotalSales;
        private Label lblTotalDiscounts;
        private Label lblNetSales;

        private DataGridViewTextBoxColumn cInv;
        private DataGridViewTextBoxColumn cDate2;
        private DataGridViewTextBoxColumn cCash;
        private DataGridViewTextBoxColumn cTotal;
        private DataGridViewTextBoxColumn cDisc;
        private DataGridViewTextBoxColumn cNet;
    }
}