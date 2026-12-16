namespace MiniSupermarket.WinForms
{
    partial class FormCategoryManagement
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
            lblId = new Label();
            txtId = new TextBox();
            lblCategoryName = new Label();
            txtCategoryName = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnLoad = new Button();
            grpSearch = new GroupBox();
            lblKeyword = new Label();
            txtKeyword = new TextBox();
            btnSearch = new Button();
            dgvCategories = new DataGridView();

            grpInput.SuspendLayout();
            grpSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(20, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(500, 28);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUẢN LÝ NHÓM HÀNG (CATEGORIES)";

            // grpInput
            grpInput.BackColor = Color.White;
            grpInput.Controls.Add(lblId);
            grpInput.Controls.Add(txtId);
            grpInput.Controls.Add(lblCategoryName);
            grpInput.Controls.Add(txtCategoryName);
            grpInput.Controls.Add(lblDescription);
            grpInput.Controls.Add(txtDescription);
            grpInput.Controls.Add(btnAdd);
            grpInput.Controls.Add(btnUpdate);
            grpInput.Controls.Add(btnDelete);
            grpInput.Controls.Add(btnLoad);
            grpInput.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpInput.ForeColor = Color.FromArgb(51, 65, 85);
            grpInput.Location = new Point(20, 50);
            grpInput.Name = "grpInput";
            grpInput.Size = new Size(820, 162);
            grpInput.TabIndex = 1;
            grpInput.TabStop = false;
            grpInput.Text = "Thông tin nhóm hàng";

            // lblId
            lblId.Font = new Font("Segoe UI", 9.5F);
            lblId.Location = new Point(20, 35);
            lblId.Name = "lblId";
            lblId.Size = new Size(90, 23);
            lblId.TabIndex = 0;
            lblId.Text = "Mã nhóm:";

            // txtId
            txtId.BackColor = Color.FromArgb(241, 245, 249);
            txtId.Font = new Font("Segoe UI", 9.5F);
            txtId.Location = new Point(115, 32);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(160, 27);
            txtId.TabIndex = 1;

            // lblCategoryName
            lblCategoryName.Font = new Font("Segoe UI", 9.5F);
            lblCategoryName.Location = new Point(305, 35);
            lblCategoryName.Name = "lblCategoryName";
            lblCategoryName.Size = new Size(115, 23);
            lblCategoryName.TabIndex = 2;
            lblCategoryName.Text = "Tên nhóm hàng:";

            // txtCategoryName
            txtCategoryName.Font = new Font("Segoe UI", 9.5F);
            txtCategoryName.Location = new Point(425, 32);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(370, 27);
            txtCategoryName.TabIndex = 3;

            // lblDescription
            lblDescription.Font = new Font("Segoe UI", 9.5F);
            lblDescription.Location = new Point(20, 75);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(90, 23);
            lblDescription.TabIndex = 4;
            lblDescription.Text = "Mô tả:";

            // txtDescription
            txtDescription.Font = new Font("Segoe UI", 9.5F);
            txtDescription.Location = new Point(115, 72);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(680, 27);
            txtDescription.TabIndex = 5;

            // btnAdd
            btnAdd.BackColor = Color.FromArgb(22, 163, 74);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(115, 114);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(120, 34);
            btnAdd.TabIndex = 6;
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
            btnUpdate.Location = new Point(247, 114);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(120, 34);
            btnUpdate.TabIndex = 7;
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
            btnDelete.Location = new Point(379, 114);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(120, 34);
            btnDelete.TabIndex = 8;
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
            btnLoad.Location = new Point(511, 114);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(120, 34);
            btnLoad.TabIndex = 9;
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
            grpSearch.Location = new Point(20, 222);
            grpSearch.Name = "grpSearch";
            grpSearch.Size = new Size(820, 66);
            grpSearch.TabIndex = 2;
            grpSearch.TabStop = false;
            grpSearch.Text = "Tìm kiếm nhóm hàng";

            // lblKeyword
            lblKeyword.Font = new Font("Segoe UI", 9.5F);
            lblKeyword.Location = new Point(20, 28);
            lblKeyword.Name = "lblKeyword";
            lblKeyword.Size = new Size(135, 23);
            lblKeyword.TabIndex = 0;
            lblKeyword.Text = "Từ khóa tìm kiếm:";

            // txtKeyword
            txtKeyword.Font = new Font("Segoe UI", 9.5F);
            txtKeyword.Location = new Point(160, 25);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(510, 27);
            txtKeyword.TabIndex = 1;

            // btnSearch
            btnSearch.BackColor = Color.FromArgb(15, 118, 110);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(682, 23);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(113, 31);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;

            // dgvCategories
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AllowUserToDeleteRows = false;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.BackgroundColor = Color.White;
            dgvCategories.BorderStyle = BorderStyle.FixedSingle;
            dgvCategories.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            dgvCategories.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvCategories.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            dgvCategories.ColumnHeadersHeight = 34;
            dgvCategories.EnableHeadersVisualStyles = false;
            dgvCategories.Location = new Point(20, 300);
            dgvCategories.MultiSelect = false;
            dgvCategories.Name = "dgvCategories";
            dgvCategories.ReadOnly = true;
            dgvCategories.RowHeadersVisible = false;
            dgvCategories.RowTemplate.Height = 28;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.Size = new Size(820, 240);
            dgvCategories.TabIndex = 3;
            dgvCategories.CellClick += dgvCategories_CellClick;

            // FormCategoryManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(860, 560);
            Controls.Add(lblTitle);
            Controls.Add(grpInput);
            Controls.Add(grpSearch);
            Controls.Add(dgvCategories);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormCategoryManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Nhóm hàng - Mini Supermarket";
            Load += FormCategoryManagement_Load;

            grpInput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtCategoryName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtKeyword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dgvCategories.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpInput.ResumeLayout(false);
            grpInput.PerformLayout();
            grpSearch.ResumeLayout(false);
            grpSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle = null!;
        private GroupBox grpInput = null!;
        private Label lblId = null!;
        private TextBox txtId = null!;
        private Label lblCategoryName = null!;
        private TextBox txtCategoryName = null!;
        private Label lblDescription = null!;
        private TextBox txtDescription = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnLoad = null!;
        private GroupBox grpSearch = null!;
        private Label lblKeyword = null!;
        private TextBox txtKeyword = null!;
        private Button btnSearch = null!;
        private DataGridView dgvCategories = null!;
    }
}
