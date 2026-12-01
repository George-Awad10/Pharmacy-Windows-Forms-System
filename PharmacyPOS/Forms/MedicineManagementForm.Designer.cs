namespace PharmacyPOS.Forms
{
    partial class MedicineManagementForm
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
            pnlTop = new Panel();
            pnlButtons = new Panel();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            pnlSearch = new Panel();
            lblCount = new Label();
            txtSearch = new TextBox();
            dgvMedicines = new DataGridView();
            cId = new DataGridViewTextBoxColumn();
            cBarcode = new DataGridViewTextBoxColumn();
            cName = new DataGridViewTextBoxColumn();
            cPub = new DataGridViewTextBoxColumn();
            cPharm = new DataGridViewTextBoxColumn();
            cPurch = new DataGridViewTextBoxColumn();
            cComp = new DataGridViewTextBoxColumn();
            cEdit = new DataGridViewButtonColumn();
            cDel = new DataGridViewButtonColumn();
            pnlTop.SuspendLayout();
            pnlButtons.SuspendLayout();
            pnlSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMedicines).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(236, 240, 241);
            pnlTop.Controls.Add(pnlButtons);
            pnlTop.Controls.Add(pnlSearch);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(10, 8, 10, 8);
            pnlTop.Size = new Size(1327, 55);
            pnlTop.TabIndex = 1;
            // 
            // pnlButtons
            // 
            pnlButtons.BackColor = Color.Transparent;
            pnlButtons.Controls.Add(btnDelete);
            pnlButtons.Controls.Add(btnEdit);
            pnlButtons.Controls.Add(btnAdd);
            pnlButtons.Dock = DockStyle.Right;
            pnlButtons.Location = new Point(957, 8);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(360, 39);
            pnlButtons.TabIndex = 0;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(192, 57, 43);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.Dock = DockStyle.Right;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Arial", 10F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(10, 0);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 39);
            btnDelete.TabIndex = 0;
            btnDelete.Text = "🗑️ حذف";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += BtnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(52, 152, 219);
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.Dock = DockStyle.Right;
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Arial", 10F, FontStyle.Bold);
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(120, 0);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(110, 39);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "✏️ تعديل";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += BtnEdit_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(39, 174, 96);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.Dock = DockStyle.Right;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Arial", 10F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(230, 0);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(130, 39);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "➕ إضافة دواء";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += BtnAdd_Click;
            // 
            // pnlSearch
            // 
            pnlSearch.BackColor = Color.Transparent;
            pnlSearch.Controls.Add(lblCount);
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Dock = DockStyle.Fill;
            pnlSearch.Location = new Point(10, 8);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(1307, 39);
            pnlSearch.TabIndex = 1;
            // 
            // lblCount
            // 
            lblCount.Dock = DockStyle.Right;
            lblCount.Font = new Font("Arial", 9F);
            lblCount.ForeColor = Color.Gray;
            lblCount.Location = new Point(1187, 0);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(120, 39);
            lblCount.TabIndex = 0;
            lblCount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 11F);
            txtSearch.Location = new Point(25, 3);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "بحث بالاسم أو الباركود...";
            txtSearch.RightToLeft = RightToLeft.Yes;
            txtSearch.Size = new Size(897, 32);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // dgvMedicines
            // 
            dgvMedicines.AllowUserToAddRows = false;
            dgvMedicines.AllowUserToDeleteRows = false;
            dgvMedicines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMedicines.BackgroundColor = Color.White;
            dgvMedicines.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(44, 62, 80);
            dataGridViewCellStyle1.Font = new Font("Arial", 11F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvMedicines.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvMedicines.ColumnHeadersHeight = 40;
            dgvMedicines.Columns.AddRange(new DataGridViewColumn[] { cId, cBarcode, cName, cPub, cPharm, cPurch, cComp, cEdit, cDel });
            dgvMedicines.Dock = DockStyle.Fill;
            dgvMedicines.Font = new Font("Arial", 11F);
            dgvMedicines.GridColor = Color.FromArgb(220, 230, 240);
            dgvMedicines.Location = new Point(0, 55);
            dgvMedicines.Name = "dgvMedicines";
            dgvMedicines.ReadOnly = true;
            dgvMedicines.RowHeadersVisible = false;
            dgvMedicines.RowHeadersWidth = 51;
            dgvMedicines.RowTemplate.Height = 36;
            dgvMedicines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMedicines.Size = new Size(1327, 303);
            dgvMedicines.TabIndex = 0;
            dgvMedicines.CellClick += DgvMedicines_CellClick;
            // 
            // cId
            // 
            cId.FillWeight = 1F;
            cId.HeaderText = "ID";
            cId.MinimumWidth = 2;
            cId.Name = "cId";
            cId.ReadOnly = true;
            cId.Visible = false;
            // 
            // cBarcode
            // 
            cBarcode.FillWeight = 18F;
            cBarcode.HeaderText = "الباركود";
            cBarcode.MinimumWidth = 6;
            cBarcode.Name = "cBarcode";
            cBarcode.ReadOnly = true;
            // 
            // cName
            // 
            cName.FillWeight = 32F;
            cName.HeaderText = "اسم الدواء";
            cName.MinimumWidth = 6;
            cName.Name = "cName";
            cName.ReadOnly = true;
            // 
            // cPub
            // 
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            cPub.DefaultCellStyle = dataGridViewCellStyle2;
            cPub.FillWeight = 14F;
            cPub.HeaderText = "سعر الجمهور";
            cPub.MinimumWidth = 6;
            cPub.Name = "cPub";
            cPub.ReadOnly = true;
            // 
            // cPharm
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            cPharm.DefaultCellStyle = dataGridViewCellStyle3;
            cPharm.FillWeight = 14F;
            cPharm.HeaderText = "سعر الصيدلي";
            cPharm.MinimumWidth = 6;
            cPharm.Name = "cPharm";
            cPharm.ReadOnly = true;
            // 
            // cPurch
            // 
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            cPurch.DefaultCellStyle = dataGridViewCellStyle4;
            cPurch.FillWeight = 13F;
            cPurch.HeaderText = "سعر الشراء";
            cPurch.MinimumWidth = 6;
            cPurch.Name = "cPurch";
            cPurch.ReadOnly = true;
            // 
            // cComp
            // 
            cComp.FillWeight = 18F;
            cComp.HeaderText = "الشركة";
            cComp.MinimumWidth = 6;
            cComp.Name = "cComp";
            cComp.ReadOnly = true;
            // 
            // cEdit
            // 
            cEdit.FillWeight = 8F;
            cEdit.HeaderText = "تعديل";
            cEdit.MinimumWidth = 6;
            cEdit.Name = "cEdit";
            cEdit.ReadOnly = true;
            cEdit.Text = "✏️";
            cEdit.UseColumnTextForButtonValue = true;
            // 
            // cDel
            // 
            cDel.FillWeight = 8F;
            cDel.HeaderText = "حذف";
            cDel.MinimumWidth = 6;
            cDel.Name = "cDel";
            cDel.ReadOnly = true;
            cDel.Text = "🗑️";
            cDel.UseColumnTextForButtonValue = true;
            // 
            // MedicineManagementForm
            // 
            BackColor = Color.White;
            ClientSize = new Size(1327, 358);
            Controls.Add(dgvMedicines);
            Controls.Add(pnlTop);
            Name = "MedicineManagementForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            pnlTop.ResumeLayout(false);
            pnlButtons.ResumeLayout(false);
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMedicines).EndInit();
            ResumeLayout(false);
        }

        // Handle inline Edit/Delete buttons in the grid
        private void DgvMedicines_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int editCol = dgvMedicines.Columns["colEditBtn"]?.Index ?? dgvMedicines.Columns.Count - 2;
            int delCol  = dgvMedicines.Columns["colDelBtn"]?.Index  ?? dgvMedicines.Columns.Count - 1;

            // Find by column index position
            int editIdx = dgvMedicines.Columns.Count - 2;
            int delIdx  = dgvMedicines.Columns.Count - 1;

            if (e.ColumnIndex == editIdx)      BtnEdit_Click(sender!, EventArgs.Empty);
            else if (e.ColumnIndex == delIdx)  BtnDelete_Click(sender!, EventArgs.Empty);
        }

        private Panel        pnlTop;
        private Panel        pnlSearch;
        private TextBox      txtSearch;
        private Label        lblCount;
        private Panel        pnlButtons;
        private Button       btnAdd;
        private Button       btnEdit;
        private Button       btnDelete;
        private DataGridView dgvMedicines;
        private DataGridViewTextBoxColumn cId;
        private DataGridViewTextBoxColumn cBarcode;
        private DataGridViewTextBoxColumn cName;
        private DataGridViewTextBoxColumn cPub;
        private DataGridViewTextBoxColumn cPharm;
        private DataGridViewTextBoxColumn cPurch;
        private DataGridViewTextBoxColumn cComp;
        private DataGridViewButtonColumn cEdit;
        private DataGridViewButtonColumn cDel;
    }
}
