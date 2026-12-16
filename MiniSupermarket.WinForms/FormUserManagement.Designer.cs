namespace MiniSupermarket.WinForms
{
    partial class FormUserManagement
    {
        private System.ComponentModel.IContainer components = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private static Button MakeButton(string name, string text, Color color, EventHandler click)
        {
            var b = new Button
            {
                Name = name,
                Text = text,
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 8),
                UseVisualStyleBackColor = false
            };
            b.FlatAppearance.BorderSize = 0;
            b.Click += click;
            return b;
        }

        private static Label MakeLabel(string text) => new()
        {
            Text = text,
            AutoSize = true,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(51, 65, 85),
            Margin = new Padding(0, 8, 0, 2)
        };

        private void InitializeComponent()
        {
            tlpBody = new TableLayoutPanel();
            dgvUsers = new DataGridView();
            grpDetail = new GroupBox();
            tlpDetail = new TableLayoutPanel();
            txtUserId = new TextBox();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            txtFullName = new TextBox();
            cboRole = new ComboBox();
            btnAdd = MakeButton("btnAdd", "Thêm mới", Color.FromArgb(22, 163, 74), btnAdd_Click);
            btnResetPassword = MakeButton("btnResetPassword", "Đặt lại mật khẩu (123456)", Color.FromArgb(37, 99, 235), btnResetPassword_Click);
            btnToggleLock = MakeButton("btnToggleLock", "Khóa / Mở khóa", Color.FromArgb(234, 88, 12), btnToggleLock_Click);
            btnLoad = MakeButton("btnLoad", "Tải lại / Làm mới", Color.FromArgb(71, 85, 105), btnLoad_Click);

            tlpBody.SuspendLayout();
            grpDetail.SuspendLayout();
            tlpDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();

            // tlpBody
            tlpBody.ColumnCount = 2;
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tlpBody.Controls.Add(dgvUsers, 0, 0);
            tlpBody.Controls.Add(grpDetail, 1, 0);
            tlpBody.Dock = DockStyle.Fill;
            tlpBody.Name = "tlpBody";
            tlpBody.Padding = new Padding(12);
            tlpBody.RowCount = 1;
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // dgvUsers
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.AutoGenerateColumns = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.BorderStyle = BorderStyle.FixedSingle;
            dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvUsers.ColumnHeadersHeight = 34;
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.EnableHeadersVisualStyles = false;
            dgvUsers.Margin = new Padding(0, 0, 10, 0);
            dgvUsers.MultiSelect = false;
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.RowTemplate.Height = 28;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.SelectionChanged += dgvUsers_SelectionChanged;
            dgvUsers.DataBindingComplete += dgvUsers_DataBindingComplete;

            // grpDetail
            grpDetail.BackColor = Color.White;
            grpDetail.Controls.Add(tlpDetail);
            grpDetail.Dock = DockStyle.Fill;
            grpDetail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpDetail.Margin = new Padding(0);
            grpDetail.Name = "grpDetail";
            grpDetail.Padding = new Padding(12, 6, 12, 12);
            grpDetail.Text = "Thông tin tài khoản";

            // tlpDetail
            tlpDetail.AutoScroll = true;
            tlpDetail.ColumnCount = 1;
            tlpDetail.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpDetail.Dock = DockStyle.Fill;
            tlpDetail.Name = "tlpDetail";
            int r = 0;
            void Row(string caption, Control input)
            {
                tlpDetail.Controls.Add(MakeLabel(caption), 0, r++);
                tlpDetail.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                input.Dock = DockStyle.Top;
                input.Font = new Font("Segoe UI", 10F);
                tlpDetail.Controls.Add(input, 0, r++);
                tlpDetail.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }
            Row("Mã tài khoản (UserId)", txtUserId);
            Row("Tên đăng nhập", txtUsername);
            Row("Mật khẩu (chỉ dùng khi thêm mới)", txtPassword);
            Row("Họ và tên", txtFullName);
            Row("Vai trò", cboRole);
            int firstBtn = r;
            foreach (var b in new[] { btnAdd, btnResetPassword, btnToggleLock, btnLoad })
            {
                tlpDetail.Controls.Add(b, 0, r++);
                tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            }
            tlpDetail.Controls[tlpDetail.Controls.IndexOf(btnAdd)].Margin = new Padding(0, 14, 0, 8);
            tlpDetail.RowStyles[firstBtn].Height = 52F;
            tlpDetail.RowCount = r;

            txtUserId.BackColor = Color.FromArgb(241, 245, 249);
            txtUserId.Name = "txtUserId";
            txtUserId.ReadOnly = true;
            txtUsername.MaxLength = 50;
            txtUsername.Name = "txtUsername";
            txtPassword.MaxLength = 100;
            txtPassword.Name = "txtPassword";
            txtPassword.UseSystemPasswordChar = true;
            txtFullName.MaxLength = 100;
            txtFullName.Name = "txtFullName";
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Items.AddRange(new object[] { "Admin", "Cashier", "Warehouse" });
            cboRole.Name = "cboRole";

            // FormUserManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1040, 640);
            Controls.Add(tlpBody);
            Name = "FormUserManagement";
            Text = "Quản trị Tài khoản";
            Load += FormUserManagement_Load;

            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            tlpDetail.ResumeLayout(false);
            tlpDetail.PerformLayout();
            grpDetail.ResumeLayout(false);
            tlpBody.ResumeLayout(false);
            ResumeLayout(false);
        }

        private TableLayoutPanel tlpBody = null!;
        private DataGridView dgvUsers = null!;
        private GroupBox grpDetail = null!;
        private TableLayoutPanel tlpDetail = null!;
        private TextBox txtUserId = null!;
        private TextBox txtUsername = null!;
        private TextBox txtPassword = null!;
        private TextBox txtFullName = null!;
        private ComboBox cboRole = null!;
        private Button btnAdd = null!;
        private Button btnResetPassword = null!;
        private Button btnToggleLock = null!;
        private Button btnLoad = null!;
    }
}
