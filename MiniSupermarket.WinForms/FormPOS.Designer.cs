namespace MiniSupermarket.WinForms
{
    partial class FormPOS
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

        private static Label MakeCaption(string text) => new()
        {
            Text = text,
            AutoSize = true,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(71, 85, 105),
            Margin = new Padding(0, 8, 0, 2)
        };

        private void InitializeComponent()
        {
            tlpMain = new TableLayoutPanel();
            tlpLeft = new TableLayoutPanel();
            tlpRight = new TableLayoutPanel();
            txtBarcode = new TextBox();
            dgvCart = new DataGridView();
            txtCustomerPhone = new TextBox();
            lblCustomerName = new Label();
            lblTotalAmount = new Label();
            txtCashReceived = new TextBox();
            lblChange = new Label();
            btnCheckout = new Button();
            btnClearCart = new Button();

            tlpMain.SuspendLayout();
            tlpLeft.SuspendLayout();
            tlpRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            SuspendLayout();

            // tlpMain: Trái 65% - Phải 35%
            tlpMain.ColumnCount = 2;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tlpMain.Controls.Add(tlpLeft, 0, 0);
            tlpMain.Controls.Add(tlpRight, 1, 0);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Name = "tlpMain";
            tlpMain.Padding = new Padding(12);
            tlpMain.RowCount = 1;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // tlpLeft
            tlpLeft.BackColor = Color.White;
            tlpLeft.ColumnCount = 1;
            tlpLeft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpLeft.Controls.Add(MakeCaption("Quét / nhập mã vạch rồi nhấn Enter (F2)  -  Chọn dòng + Delete để xóa khỏi giỏ"), 0, 0);
            tlpLeft.Controls.Add(txtBarcode, 0, 1);
            tlpLeft.Controls.Add(dgvCart, 0, 2);
            tlpLeft.Dock = DockStyle.Fill;
            tlpLeft.Margin = new Padding(0, 0, 8, 0);
            tlpLeft.Padding = new Padding(12);
            tlpLeft.RowCount = 3;
            tlpLeft.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpLeft.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // txtBarcode
            txtBarcode.Dock = DockStyle.Top;
            txtBarcode.Font = new Font("Segoe UI", 16F);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.PlaceholderText = "Mã vạch sản phẩm...";
            txtBarcode.KeyDown += txtBarcode_KeyDown;

            // dgvCart
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.AutoGenerateColumns = false;
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.BorderStyle = BorderStyle.None;
            dgvCart.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            dgvCart.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvCart.ColumnHeadersHeight = 36;
            dgvCart.EnableHeadersVisualStyles = false;
            dgvCart.Dock = DockStyle.Fill;
            dgvCart.Margin = new Padding(0, 8, 0, 0);
            dgvCart.MultiSelect = false;
            dgvCart.Name = "dgvCart";
            dgvCart.RowHeadersVisible = false;
            dgvCart.RowTemplate.Height = 32;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.DefaultCellStyle.Font = new Font("Segoe UI", 10.5F);
            dgvCart.CellEndEdit += dgvCart_CellEndEdit;
            dgvCart.KeyDown += dgvCart_KeyDown;

            // tlpRight
            tlpRight.BackColor = Color.White;
            tlpRight.ColumnCount = 1;
            tlpRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRight.Dock = DockStyle.Fill;
            tlpRight.Margin = new Padding(8, 0, 0, 0);
            tlpRight.Padding = new Padding(16, 8, 16, 16);
            int r = 0;
            void AddAuto(Control c)
            {
                tlpRight.Controls.Add(c, 0, r++);
                tlpRight.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }
            AddAuto(MakeCaption("SĐT khách hàng thân thiết (F3) - nhấn Enter để tra cứu"));
            AddAuto(txtCustomerPhone);
            AddAuto(lblCustomerName);
            AddAuto(MakeCaption("TỔNG TIỀN"));
            AddAuto(lblTotalAmount);
            AddAuto(MakeCaption("Tiền khách đưa"));
            AddAuto(txtCashReceived);
            AddAuto(lblChange);
            tlpRight.Controls.Add(new Panel { Dock = DockStyle.Fill }, 0, r++);
            tlpRight.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRight.Controls.Add(btnCheckout, 0, r++);
            tlpRight.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            tlpRight.Controls.Add(btnClearCart, 0, r++);
            tlpRight.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            tlpRight.RowCount = r;

            // txtCustomerPhone
            txtCustomerPhone.Dock = DockStyle.Top;
            txtCustomerPhone.Font = new Font("Segoe UI", 12F);
            txtCustomerPhone.MaxLength = 15;
            txtCustomerPhone.Name = "txtCustomerPhone";
            txtCustomerPhone.PlaceholderText = "Số điện thoại...";
            txtCustomerPhone.KeyDown += txtCustomerPhone_KeyDown;

            // lblCustomerName
            lblCustomerName.AutoSize = true;
            lblCustomerName.Font = new Font("Segoe UI", 10.5F, FontStyle.Italic);
            lblCustomerName.ForeColor = Color.FromArgb(37, 99, 235);
            lblCustomerName.Margin = new Padding(0, 6, 0, 0);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Text = "Khách vãng lai";

            // lblTotalAmount
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.FromArgb(220, 38, 38);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Text = "0 đ";

            // txtCashReceived
            txtCashReceived.Dock = DockStyle.Top;
            txtCashReceived.Font = new Font("Segoe UI", 14F);
            txtCashReceived.Name = "txtCashReceived";
            txtCashReceived.TextAlign = HorizontalAlignment.Right;
            txtCashReceived.TextChanged += txtCashReceived_TextChanged;

            // lblChange
            lblChange.AutoSize = true;
            lblChange.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblChange.ForeColor = Color.FromArgb(22, 163, 74);
            lblChange.Margin = new Padding(0, 8, 0, 0);
            lblChange.Name = "lblChange";
            lblChange.Text = "Tiền thừa: 0 đ";

            // btnCheckout
            btnCheckout.BackColor = Color.FromArgb(22, 163, 74);
            btnCheckout.Cursor = Cursors.Hand;
            btnCheckout.Dock = DockStyle.Fill;
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.Margin = new Padding(0, 0, 0, 8);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Text = "THANH TOÁN (F9)";
            btnCheckout.UseVisualStyleBackColor = false;
            btnCheckout.Click += btnCheckout_Click;

            // btnClearCart
            btnClearCart.BackColor = Color.FromArgb(220, 38, 38);
            btnClearCart.Cursor = Cursors.Hand;
            btnClearCart.Dock = DockStyle.Fill;
            btnClearCart.FlatAppearance.BorderSize = 0;
            btnClearCart.FlatStyle = FlatStyle.Flat;
            btnClearCart.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnClearCart.ForeColor = Color.White;
            btnClearCart.Margin = new Padding(0);
            btnClearCart.Name = "btnClearCart";
            btnClearCart.Text = "HỦY GIỎ HÀNG (Esc)";
            btnClearCart.UseVisualStyleBackColor = false;
            btnClearCart.Click += btnClearCart_Click;

            // FormPOS
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1040, 640);
            Controls.Add(tlpMain);
            KeyPreview = true;
            Name = "FormPOS";
            Text = "Bán hàng (POS)";
            Load += FormPOS_Load;

            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            tlpRight.ResumeLayout(false);
            tlpRight.PerformLayout();
            tlpLeft.ResumeLayout(false);
            tlpLeft.PerformLayout();
            tlpMain.ResumeLayout(false);
            ResumeLayout(false);
        }

        private TableLayoutPanel tlpMain = null!;
        private TableLayoutPanel tlpLeft = null!;
        private TableLayoutPanel tlpRight = null!;
        private TextBox txtBarcode = null!;
        private DataGridView dgvCart = null!;
        private TextBox txtCustomerPhone = null!;
        private Label lblCustomerName = null!;
        private Label lblTotalAmount = null!;
        private TextBox txtCashReceived = null!;
        private Label lblChange = null!;
        private Button btnCheckout = null!;
        private Button btnClearCart = null!;
    }
}
