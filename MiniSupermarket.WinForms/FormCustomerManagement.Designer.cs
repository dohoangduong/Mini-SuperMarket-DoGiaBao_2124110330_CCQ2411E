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
            tlpRoot = new TableLayoutPanel();
            pnlToolbar = new RoundedPanel();
            tlpBody = new TableLayoutPanel();
            pnlGridCard = new RoundedPanel();
            pnlDetailCard = new RoundedPanel();

            lblTitle = new Label();
            txtKeyword = new RoundedTextBox();
            btnSearch = UiTheme.CreatePrimaryButton("Tìm kiếm");
            btnLoad = UiTheme.CreateSecondaryButton("Làm mới");

            dgvCustomers = new DataGridView();

            lblDetailTitle = new Label();
            lblCustomerId = new Label();
            txtCustomerId = new RoundedTextBox();
            lblCustomerName = new Label();
            txtCustomerName = new RoundedTextBox();
            lblPhoneNumber = new Label();
            txtPhoneNumber = new RoundedTextBox();
            lblRewardPoints = new Label();
            txtRewardPoints = new RoundedTextBox();
            lblMembershipRank = new Label();
            cboMembershipRank = new ComboBox();
            lblAddress = new Label();
            txtAddress = new RoundedTextBox();

            btnAdd = UiTheme.CreatePrimaryButton("Thêm mới");
            btnUpdate = UiTheme.CreateInfoButton("Cập nhật");
            btnDelete = UiTheme.CreateDangerButton("Xóa");
            btnClear = UiTheme.CreateSecondaryButton("Nhập mới");

            tlpRoot.SuspendLayout();
            pnlToolbar.SuspendLayout();
            tlpBody.SuspendLayout();
            pnlGridCard.SuspendLayout();
            pnlDetailCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();

            // Root
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.RowCount = 2;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.BackColor = UiTheme.WorkspaceBg;
            tlpRoot.Controls.Add(pnlToolbar, 0, 0);
            tlpRoot.Controls.Add(tlpBody, 0, 1);

            // Toolbar
            pnlToolbar.Dock = DockStyle.Fill;
            pnlToolbar.Margin = new Padding(0, 0, 0, 12);
            pnlToolbar.Padding = new Padding(16, 10, 16, 10);

            var tlpBar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = UiTheme.CardBg
            };
            tlpBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tlpBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            tlpBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12F));
            tlpBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12F));

            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = UiTheme.FontTitle;
            lblTitle.ForeColor = UiTheme.TextPrimary;
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            tlpBar.Controls.Add(lblTitle, 0, 0);

            txtKeyword.Dock = DockStyle.Fill;
            txtKeyword.Margin = new Padding(8, 2, 8, 2);
            txtKeyword.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnSearch.PerformClick(); } };
            tlpBar.Controls.Add(txtKeyword, 1, 0);

            btnSearch.Dock = DockStyle.Fill;
            btnSearch.Margin = new Padding(0, 2, 8, 2);
            btnSearch.Click += btnSearch_Click;
            tlpBar.Controls.Add(btnSearch, 2, 0);

            btnLoad.Dock = DockStyle.Fill;
            btnLoad.Margin = new Padding(0, 2, 0, 2);
            btnLoad.Click += btnLoad_Click;
            tlpBar.Controls.Add(btnLoad, 3, 0);

            pnlToolbar.Controls.Add(tlpBar);

            // Body: 66% Grid / 34% Detail
            tlpBody.Dock = DockStyle.Fill;
            tlpBody.ColumnCount = 2;
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tlpBody.RowCount = 1;
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBody.BackColor = UiTheme.WorkspaceBg;
            tlpBody.Controls.Add(pnlGridCard, 0, 0);
            tlpBody.Controls.Add(pnlDetailCard, 1, 0);

            // Grid Card
            pnlGridCard.Dock = DockStyle.Fill;
            pnlGridCard.Margin = new Padding(0, 0, 12, 0);
            pnlGridCard.Padding = new Padding(12);

            UiTheme.StyleDataGridView(dgvCustomers);
            dgvCustomers.AutoGenerateColumns = false;
            dgvCustomers.ReadOnly = true;
            dgvCustomers.Dock = DockStyle.Fill;
            dgvCustomers.CellClick += dgvCustomers_CellClick;
            pnlGridCard.Controls.Add(dgvCustomers);

            // Detail Card
            pnlDetailCard.Dock = DockStyle.Fill;
            pnlDetailCard.Margin = new Padding(0);
            pnlDetailCard.Padding = new Padding(18, 16, 18, 16);

            var tlpDetail = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 12,
                BackColor = UiTheme.CardBg,
                AutoScroll = true
            };
            tlpDetail.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpDetail.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F)); // 0: Header
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F)); // 1: lblId / lblPhone
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F)); // 2: txtId / txtPhone
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F)); // 3: lblName
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F)); // 4: txtName
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F)); // 5: lblPoints / lblRank
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F)); // 6: txtPoints / cboRank
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F)); // 7: lblAddress
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F)); // 8: txtAddress
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F)); // 9: Add / Update
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F)); // 10: Delete / Clear
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // 11: Spacer hút khoảng trống thừa

            lblDetailTitle.Dock = DockStyle.Fill;
            lblDetailTitle.Font = UiTheme.FontSection;
            lblDetailTitle.ForeColor = UiTheme.TextPrimary;
            lblDetailTitle.TextAlign = ContentAlignment.MiddleLeft;
            tlpDetail.Controls.Add(lblDetailTitle, 0, 0);
            tlpDetail.SetColumnSpan(lblDetailTitle, 2);

            StyleFieldLabel(lblCustomerId);
            StyleFieldLabel(lblPhoneNumber);
            tlpDetail.Controls.Add(lblCustomerId, 0, 1);
            tlpDetail.Controls.Add(lblPhoneNumber, 1, 1);

            txtCustomerId.Dock = DockStyle.Fill;
            txtCustomerId.ReadOnly = true;
            txtCustomerId.Margin = new Padding(0, 2, 6, 4);
            tlpDetail.Controls.Add(txtCustomerId, 0, 2);

            txtPhoneNumber.Dock = DockStyle.Fill;
            txtPhoneNumber.Margin = new Padding(6, 2, 0, 4);
            tlpDetail.Controls.Add(txtPhoneNumber, 1, 2);

            StyleFieldLabel(lblCustomerName);
            tlpDetail.Controls.Add(lblCustomerName, 0, 3);
            tlpDetail.SetColumnSpan(lblCustomerName, 2);

            txtCustomerName.Dock = DockStyle.Fill;
            txtCustomerName.Margin = new Padding(0, 2, 0, 4);
            tlpDetail.Controls.Add(txtCustomerName, 0, 4);
            tlpDetail.SetColumnSpan(txtCustomerName, 2);

            StyleFieldLabel(lblRewardPoints);
            StyleFieldLabel(lblMembershipRank);
            tlpDetail.Controls.Add(lblRewardPoints, 0, 5);
            tlpDetail.Controls.Add(lblMembershipRank, 1, 5);

            txtRewardPoints.Dock = DockStyle.Fill;
            txtRewardPoints.TextAlign = HorizontalAlignment.Right;
            txtRewardPoints.Margin = new Padding(0, 2, 6, 4);
            tlpDetail.Controls.Add(txtRewardPoints, 0, 6);

            cboMembershipRank.Dock = DockStyle.Top;
            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMembershipRank.Font = UiTheme.FontInput;
            cboMembershipRank.Items.AddRange(new object[] { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" });
            cboMembershipRank.Margin = new Padding(6, 6, 0, 4);
            tlpDetail.Controls.Add(cboMembershipRank, 1, 6);

            StyleFieldLabel(lblAddress);
            tlpDetail.Controls.Add(lblAddress, 0, 7);
            tlpDetail.SetColumnSpan(lblAddress, 2);

            txtAddress.Dock = DockStyle.Fill;
            txtAddress.Margin = new Padding(0, 2, 0, 6);
            tlpDetail.Controls.Add(txtAddress, 0, 8);
            tlpDetail.SetColumnSpan(txtAddress, 2);

            btnAdd.Dock = DockStyle.Fill;
            btnAdd.Margin = new Padding(0, 8, 6, 4);
            btnAdd.Click += btnAdd_Click;
            tlpDetail.Controls.Add(btnAdd, 0, 9);

            btnUpdate.Dock = DockStyle.Fill;
            btnUpdate.Margin = new Padding(6, 8, 0, 4);
            btnUpdate.Click += btnUpdate_Click;
            tlpDetail.Controls.Add(btnUpdate, 1, 9);

            btnDelete.Dock = DockStyle.Fill;
            btnDelete.Margin = new Padding(0, 4, 6, 4);
            btnDelete.Click += btnDelete_Click;
            tlpDetail.Controls.Add(btnDelete, 0, 10);

            btnClear.Dock = DockStyle.Fill;
            btnClear.Margin = new Padding(6, 4, 0, 4);
            btnClear.Click += (_, _) => ClearInputs();
            tlpDetail.Controls.Add(btnClear, 1, 10);

            pnlDetailCard.Controls.Add(tlpDetail);

            // FormCustomerManagement
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = UiTheme.WorkspaceBg;
            ClientSize = new Size(1160, 640);
            Controls.Add(tlpRoot);
            Font = UiTheme.FontBody;
            Name = "FormCustomerManagement";
            Text = "Khách hàng thân thiết";
            Load += FormCustomerManagement_Load;

            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            pnlDetailCard.ResumeLayout(false);
            pnlGridCard.ResumeLayout(false);
            tlpBody.ResumeLayout(false);
            pnlToolbar.ResumeLayout(false);
            tlpRoot.ResumeLayout(false);
            ResumeLayout(false);
        }

        private static void StyleFieldLabel(Label lbl)
        {
            lbl.Dock = DockStyle.Fill;
            lbl.Font = UiTheme.FontLabel;
            lbl.ForeColor = UiTheme.TextSecondary;
            lbl.TextAlign = ContentAlignment.BottomLeft;
        }

        private TableLayoutPanel tlpRoot = null!;
        private RoundedPanel pnlToolbar = null!;
        private TableLayoutPanel tlpBody = null!;
        private RoundedPanel pnlGridCard = null!;
        private RoundedPanel pnlDetailCard = null!;

        private Label lblTitle = null!;
        private RoundedTextBox txtKeyword = null!;
        private RoundedButton btnSearch = null!;
        private RoundedButton btnLoad = null!;

        private DataGridView dgvCustomers = null!;

        private Label lblDetailTitle = null!;
        private Label lblCustomerId = null!;
        private RoundedTextBox txtCustomerId = null!;
        private Label lblCustomerName = null!;
        private RoundedTextBox txtCustomerName = null!;
        private Label lblPhoneNumber = null!;
        private RoundedTextBox txtPhoneNumber = null!;
        private Label lblRewardPoints = null!;
        private RoundedTextBox txtRewardPoints = null!;
        private Label lblMembershipRank = null!;
        private ComboBox cboMembershipRank = null!;
        private Label lblAddress = null!;
        private RoundedTextBox txtAddress = null!;

        private RoundedButton btnAdd = null!;
        private RoundedButton btnUpdate = null!;
        private RoundedButton btnDelete = null!;
        private RoundedButton btnClear = null!;
    }
}
