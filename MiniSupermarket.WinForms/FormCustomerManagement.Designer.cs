namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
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

        private void InitializeComponent()
        {
            lblTitle = new Label();
            grpInput = new GroupBox();
            lblCustomerId = new Label();
            txtCustomerId = new TextBox();
            lblCustomerName = new Label();
            txtCustomerName = new TextBox();
            lblPhoneNumber = new Label();
            txtPhoneNumber = new TextBox();
            lblRewardPoints = new Label();
            txtRewardPoints = new TextBox();
            lblMembershipRank = new Label();
            cboMembershipRank = new ComboBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnLoad = new Button();
            grpSearch = new GroupBox();
            lblKeyword = new Label();
            txtKeyword = new TextBox();
            btnSearch = new Button();
            dgvCustomers = new DataGridView();

            grpInput.SuspendLayout();
            grpSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(20, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(550, 28);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUẢN LÝ KHÁCH HÀNG THÂN THIẾT (CUSTOMERS)";

            // grpInput
            grpInput.BackColor = Color.White;
            grpInput.Controls.Add(lblCustomerId);
            grpInput.Controls.Add(txtCustomerId);
            grpInput.Controls.Add(lblCustomerName);
            grpInput.Controls.Add(txtCustomerName);
            grpInput.Controls.Add(lblPhoneNumber);
            grpInput.Controls.Add(txtPhoneNumber);
            grpInput.Controls.Add(lblRewardPoints);
            grpInput.Controls.Add(txtRewardPoints);
            grpInput.Controls.Add(lblMembershipRank);
            grpInput.Controls.Add(cboMembershipRank);
            grpInput.Controls.Add(lblAddress);
            grpInput.Controls.Add(txtAddress);
            grpInput.Controls.Add(btnAdd);
            grpInput.Controls.Add(btnUpdate);
            grpInput.Controls.Add(btnDelete);
            grpInput.Controls.Add(btnLoad);
            grpInput.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpInput.ForeColor = Color.FromArgb(51, 65, 85);
            grpInput.Location = new Point(20, 50);
            grpInput.Name = "grpInput";
            grpInput.Size = new Size(880, 198);
            grpInput.TabIndex = 1;
            grpInput.TabStop = false;
            grpInput.Text = "Thông tin khách hàng";

            // lblCustomerId
            lblCustomerId.Font = new Font("Segoe UI", 9.5F);
            lblCustomerId.Location = new Point(20, 35);
            lblCustomerId.Name = "lblCustomerId";
            lblCustomerId.Size = new Size(95, 23);
            lblCustomerId.TabIndex = 0;
            lblCustomerId.Text = "Mã KH:";

            // txtCustomerId
            txtCustomerId.BackColor = Color.FromArgb(241, 245, 249);
            txtCustomerId.Font = new Font("Segoe UI", 9.5F);
            txtCustomerId.Location = new Point(120, 32);
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.ReadOnly = true;
            txtCustomerId.Size = new Size(140, 27);
            txtCustomerId.TabIndex = 1;

            // lblCustomerName
            lblCustomerName.Font = new Font("Segoe UI", 9.5F);
            lblCustomerName.Location = new Point(290, 35);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(100, 23);
            lblCustomerName.TabIndex = 2;
            lblCustomerName.Text = "Tên khách hàng:";

            // txtCustomerName
            txtCustomerName.Font = new Font("Segoe UI", 9.5F);
            txtCustomerName.Location = new Point(395, 32);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(460, 27);
            txtCustomerName.TabIndex = 3;

            // lblPhoneNumber
            lblPhoneNumber.Font = new Font("Segoe UI", 9.5F);
            lblPhoneNumber.Location = new Point(20, 75);
            lblPhoneNumber.Name = "lblPhoneNumber";
            lblPhoneNumber.Size = new Size(95, 23);
            lblPhoneNumber.TabIndex = 4;
            lblPhoneNumber.Text = "Số điện thoại:";

            // txtPhoneNumber
            txtPhoneNumber.Font = new Font("Segoe UI", 9.5F);
            txtPhoneNumber.Location = new Point(120, 72);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(200, 27);
            txtPhoneNumber.TabIndex = 5;

            // lblRewardPoints
            lblRewardPoints.Font = new Font("Segoe UI", 9.5F);
            lblRewardPoints.Location = new Point(345, 75);
            lblRewardPoints.Name = "lblRewardPoints";
            lblRewardPoints.Size = new Size(105, 23);
            lblRewardPoints.TabIndex = 6;
            lblRewardPoints.Text = "Điểm tích lũy:";

            // txtRewardPoints
            txtRewardPoints.Font = new Font("Segoe UI", 9.5F);
            txtRewardPoints.Location = new Point(455, 72);
            txtRewardPoints.Name = "txtRewardPoints";
            txtRewardPoints.Size = new Size(120, 27);
            txtRewardPoints.TabIndex = 7;

            // lblMembershipRank
            lblMembershipRank.Font = new Font("Segoe UI", 9.5F);
            lblMembershipRank.Location = new Point(600, 75);
            lblMembershipRank.Name = "lblMembershipRank";
            lblMembershipRank.Size = new Size(80, 23);
            lblMembershipRank.TabIndex = 8;
            lblMembershipRank.Text = "Hạng thẻ:";

            // cboMembershipRank
            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMembershipRank.Font = new Font("Segoe UI", 9.5F);
            cboMembershipRank.FormattingEnabled = true;
            cboMembershipRank.Items.AddRange(new object[] { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" });
            cboMembershipRank.Location = new Point(685, 72);
            cboMembershipRank.Name = "cboMembershipRank";
            cboMembershipRank.Size = new Size(170, 28);
            cboMembershipRank.TabIndex = 9;

            // lblAddress
            lblAddress.Font = new Font("Segoe UI", 9.5F);
            lblAddress.Location = new Point(20, 115);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(95, 23);
            lblAddress.TabIndex = 10;
            lblAddress.Text = "Địa chỉ:";

            // txtAddress
            txtAddress.Font = new Font("Segoe UI", 9.5F);
            txtAddress.Location = new Point(120, 112);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(735, 27);
            txtAddress.TabIndex = 11;

            // btnAdd
            btnAdd.BackColor = Color.FromArgb(22, 163, 74);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(120, 150);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(125, 34);
            btnAdd.TabIndex = 12;
            btnAdd.Text = "Thêm mới";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;

            // btnUpdate
            btnUpdate.BackColor = Color.FromArgb(37, 99, 235);
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(257, 150);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(125, 34);
            btnUpdate.TabIndex = 13;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;

            // btnDelete
            btnDelete.BackColor = Color.FromArgb(220, 38, 38);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(394, 150);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(155, 34);
            btnDelete.TabIndex = 14;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;

            // btnLoad
            btnLoad.BackColor = Color.FromArgb(71, 85, 105);
            btnLoad.Cursor = Cursors.Hand;
            btnLoad.FlatAppearance.BorderSize = 0;
            btnLoad.FlatStyle = FlatStyle.Flat;
            btnLoad.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLoad.ForeColor = Color.White;
            btnLoad.Location = new Point(561, 150);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(125, 34);
            btnLoad.TabIndex = 15;
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;

            // grpSearch
            grpSearch.BackColor = Color.White;
            grpSearch.Controls.Add(lblKeyword);
            grpSearch.Controls.Add(txtKeyword);
            grpSearch.Controls.Add(btnSearch);
            grpSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpSearch.ForeColor = Color.FromArgb(51, 65, 85);
            grpSearch.Location = new Point(20, 258);
            grpSearch.Name = "grpSearch";
            grpSearch.Size = new Size(880, 66);
            grpSearch.TabIndex = 2;
            grpSearch.TabStop = false;
            grpSearch.Text = "Tìm kiếm theo Tên hoặc Số điện thoại";

            // lblKeyword
            lblKeyword.Font = new Font("Segoe UI", 9.5F);
            lblKeyword.Location = new Point(20, 28);
            lblKeyword.Name = "lblKeyword";
            lblKeyword.Size = new Size(115, 23);
            lblKeyword.TabIndex = 0;
            lblKeyword.Text = "Tên / SĐT:";

            // txtKeyword
            txtKeyword.Font = new Font("Segoe UI", 9.5F);
            txtKeyword.Location = new Point(140, 25);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(580, 27);
            txtKeyword.TabIndex = 1;

            // btnSearch
            btnSearch.BackColor = Color.FromArgb(15, 118, 110);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(732, 23);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(123, 31);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;

            // dgvCustomers
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AllowUserToDeleteRows = false;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.BackgroundColor = Color.White;
            dgvCustomers.BorderStyle = BorderStyle.FixedSingle;
            dgvCustomers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            dgvCustomers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvCustomers.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            dgvCustomers.ColumnHeadersHeight = 34;
            dgvCustomers.EnableHeadersVisualStyles = false;
            dgvCustomers.Location = new Point(20, 336);
            dgvCustomers.MultiSelect = false;
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.ReadOnly = true;
            dgvCustomers.RowHeadersVisible = false;
            dgvCustomers.RowTemplate.Height = 28;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.Size = new Size(880, 244);
            dgvCustomers.TabIndex = 3;
            dgvCustomers.CellClick += dgvCustomers_CellClick;

            // FormCustomerManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(920, 600);
            Controls.Add(lblTitle);
            Controls.Add(grpInput);
            Controls.Add(grpSearch);
            Controls.Add(dgvCustomers);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormCustomerManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Khách hàng - Mini Supermarket";
            Load += FormCustomerManagement_Load;

            grpInput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtCustomerName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAddress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtKeyword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dgvCustomers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpInput.ResumeLayout(false);
            grpInput.PerformLayout();
            grpSearch.ResumeLayout(false);
            grpSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle = null!;
        private GroupBox grpInput = null!;
        private Label lblCustomerId = null!;
        private TextBox txtCustomerId = null!;
        private Label lblCustomerName = null!;
        private TextBox txtCustomerName = null!;
        private Label lblPhoneNumber = null!;
        private TextBox txtPhoneNumber = null!;
        private Label lblRewardPoints = null!;
        private TextBox txtRewardPoints = null!;
        private Label lblMembershipRank = null!;
        private ComboBox cboMembershipRank = null!;
        private Label lblAddress = null!;
        private TextBox txtAddress = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnLoad = null!;
        private GroupBox grpSearch = null!;
        private Label lblKeyword = null!;
        private TextBox txtKeyword = null!;
        private Button btnSearch = null!;
        private DataGridView dgvCustomers = null!;
    }
}
