namespace PharmacyPOS.Forms
{
    partial class UserManagementForm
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
            pnlTop = new Panel();
            lblInfo = new Label();
            pnlBtns = new Panel();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            dgvUsers = new DataGridView();
            cId = new DataGridViewTextBoxColumn();
            cUser = new DataGridViewTextBoxColumn();
            cFull = new DataGridViewTextBoxColumn();
            cRole = new DataGridViewTextBoxColumn();
            cDate = new DataGridViewTextBoxColumn();
            cEdit = new DataGridViewButtonColumn();
            cDel = new DataGridViewButtonColumn();
            pnlTop.SuspendLayout();
            pnlBtns.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(236, 240, 241);
            pnlTop.Controls.Add(lblInfo);
            pnlTop.Controls.Add(pnlBtns);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(10, 8, 10, 8);
            pnlTop.Size = new Size(1079, 55);
            pnlTop.TabIndex = 1;
            // 
            // lblInfo
            // 
            lblInfo.Dock = DockStyle.Fill;
            lblInfo.Font = new Font("Arial", 11F, FontStyle.Bold);
            lblInfo.ForeColor = Color.FromArgb(44, 62, 80);
            lblInfo.Location = new Point(10, 8);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(689, 39);
            lblInfo.TabIndex = 0;
            lblInfo.Text = "👥 إدارة المستخدمين والصلاحيات";
            lblInfo.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlBtns
            // 
            pnlBtns.BackColor = Color.Transparent;
            pnlBtns.Controls.Add(btnDelete);
            pnlBtns.Controls.Add(btnEdit);
            pnlBtns.Controls.Add(btnAdd);
            pnlBtns.Dock = DockStyle.Right;
            pnlBtns.Location = new Point(699, 8);
            pnlBtns.Name = "pnlBtns";
            pnlBtns.Size = new Size(370, 39);
            pnlBtns.TabIndex = 1;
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
            btnAdd.Size = new Size(140, 39);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "➕ مستخدم جديد";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += BtnAdd_Click;
            // 
            // dgvUsers
            // 
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(44, 62, 80);
            dataGridViewCellStyle1.Font = new Font("Arial", 11F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvUsers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvUsers.ColumnHeadersHeight = 40;
            dgvUsers.Columns.AddRange(new DataGridViewColumn[] { cId, cUser, cFull, cRole, cDate, cEdit, cDel });
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.Font = new Font("Arial", 11F);
            dgvUsers.GridColor = Color.FromArgb(220, 230, 240);
            dgvUsers.Location = new Point(0, 55);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.RowHeadersWidth = 51;
            dgvUsers.RowTemplate.Height = 38;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.Size = new Size(1079, 209);
            dgvUsers.TabIndex = 0;
            dgvUsers.CellClick += DgvUsers_CellClick;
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
            // cUser
            // 
            cUser.FillWeight = 22F;
            cUser.HeaderText = "اسم المستخدم";
            cUser.MinimumWidth = 6;
            cUser.Name = "cUser";
            cUser.ReadOnly = true;
            // 
            // cFull
            // 
            cFull.FillWeight = 30F;
            cFull.HeaderText = "الاسم الكامل";
            cFull.MinimumWidth = 6;
            cFull.Name = "cFull";
            cFull.ReadOnly = true;
            // 
            // cRole
            // 
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            cRole.DefaultCellStyle = dataGridViewCellStyle2;
            cRole.FillWeight = 15F;
            cRole.HeaderText = "الدور";
            cRole.MinimumWidth = 6;
            cRole.Name = "cRole";
            cRole.ReadOnly = true;
            // 
            // cDate
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            cDate.DefaultCellStyle = dataGridViewCellStyle3;
            cDate.FillWeight = 18F;
            cDate.HeaderText = "تاريخ الإنشاء";
            cDate.MinimumWidth = 6;
            cDate.Name = "cDate";
            cDate.ReadOnly = true;
            // 
            // cEdit
            // 
            cEdit.FillWeight = 8F;
            cEdit.HeaderText = "تعديل";
            cEdit.MinimumWidth = 6;
            cEdit.Name = "cEdit";
            cEdit.ReadOnly = true;
            cEdit.Text = "✏️ تعديل";
            cEdit.UseColumnTextForButtonValue = true;
            // 
            // cDel
            // 
            cDel.FillWeight = 8F;
            cDel.HeaderText = "حذف";
            cDel.MinimumWidth = 6;
            cDel.Name = "cDel";
            cDel.ReadOnly = true;
            cDel.Text = "🗑️ حذف";
            cDel.UseColumnTextForButtonValue = true;
            // 
            // UserManagementForm
            // 
            BackColor = Color.White;
            ClientSize = new Size(1079, 264);
            Controls.Add(dgvUsers);
            Controls.Add(pnlTop);
            Name = "UserManagementForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            pnlTop.ResumeLayout(false);
            pnlBtns.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
        }

        private void DgvUsers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int editIdx = dgvUsers.Columns.Count - 2;
            int delIdx = dgvUsers.Columns.Count - 1;
            if (e.ColumnIndex == editIdx) BtnEdit_Click(sender!, EventArgs.Empty);
            else if (e.ColumnIndex == delIdx) BtnDelete_Click(sender!, EventArgs.Empty);
        }

        private Panel pnlTop;
        private Panel pnlBtns;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Label lblInfo;
        private DataGridView dgvUsers;

        private DataGridViewTextBoxColumn cId;
        private DataGridViewTextBoxColumn cUser;
        private DataGridViewTextBoxColumn cFull;
        private DataGridViewTextBoxColumn cRole;
        private DataGridViewTextBoxColumn cDate;
        private DataGridViewButtonColumn cEdit;
        private DataGridViewButtonColumn cDel;
    }
}