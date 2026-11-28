#nullable enable

namespace MiniSupermarket.WinForms
{
    partial class FormCategoryManagement
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvCategories = new DataGridView();
            txtId = new TextBox();
            txtCategoryName = new TextBox();
            txtDescription = new TextBox();
            txtKeyword = new TextBox();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnCustomers = new Button();
            lblId = new Label();
            lblCategoryName = new Label();
            lblDescription = new Label();
            lblKeyword = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();
            // 
            // dgvCategories
            // 
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AllowUserToDeleteRows = false;
            dgvCategories.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.ColumnHeadersHeight = 34;
            dgvCategories.Location = new Point(30, 312);
            dgvCategories.Margin = new Padding(4, 4, 4, 4);
            dgvCategories.MultiSelect = false;
            dgvCategories.Name = "dgvCategories";
            dgvCategories.ReadOnly = true;
            dgvCategories.RowHeadersWidth = 62;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.Size = new Size(1065, 375);
            dgvCategories.TabIndex = 9;
            dgvCategories.CellClick += dgvCategories_CellClick;
            dgvCategories.CellContentClick += dgvCategories_CellContentClick;
            // 
            // txtId
            // 
            txtId.Location = new Point(200, 30);
            txtId.Margin = new Padding(4, 4, 4, 4);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(174, 31);
            txtId.TabIndex = 0;
            // 
            // txtCategoryName
            // 
            txtCategoryName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtCategoryName.Location = new Point(200, 82);
            txtCategoryName.Margin = new Padding(4, 4, 4, 4);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(894, 31);
            txtCategoryName.TabIndex = 1;
            // 
            // txtDescription
            // 
            txtDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDescription.Location = new Point(200, 135);
            txtDescription.Margin = new Padding(4, 4, 4, 4);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(894, 31);
            txtDescription.TabIndex = 2;
            // 
            // txtKeyword
            // 
            txtKeyword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtKeyword.Location = new Point(200, 258);
            txtKeyword.Margin = new Padding(4, 4, 4, 4);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(736, 31);
            txtKeyword.TabIndex = 7;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(200, 192);
            btnLoad.Margin = new Padding(4, 4, 4, 4);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(138, 42);
            btnLoad.TabIndex = 3;
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(358, 192);
            btnAdd.Margin = new Padding(4, 4, 4, 4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(138, 42);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(515, 192);
            btnUpdate.Margin = new Padding(4, 4, 4, 4);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(138, 42);
            btnUpdate.TabIndex = 5;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(672, 192);
            btnDelete.Margin = new Padding(4, 4, 4, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(138, 42);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearch.Location = new Point(958, 252);
            btnSearch.Margin = new Padding(4, 4, 4, 4);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(138, 42);
            btnSearch.TabIndex = 8;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(30, 35);
            lblId.Margin = new Padding(4, 0, 4, 0);
            lblId.Name = "lblId";
            lblId.Size = new Size(134, 25);
            lblId.TabIndex = 0;
            lblId.Text = "Mã nhóm hàng";
            // 
            // lblCategoryName
            // 
            lblCategoryName.AutoSize = true;
            lblCategoryName.Location = new Point(30, 88);
            lblCategoryName.Margin = new Padding(4, 0, 4, 0);
            lblCategoryName.Name = "lblCategoryName";
            lblCategoryName.Size = new Size(135, 25);
            lblCategoryName.TabIndex = 1;
            lblCategoryName.Text = "Tên nhóm hàng";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(30, 140);
            lblDescription.Margin = new Padding(4, 0, 4, 0);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(59, 25);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "Mô tả";
            // 
            // lblKeyword
            // 
            lblKeyword.AutoSize = true;
            lblKeyword.Location = new Point(30, 262);
            lblKeyword.Margin = new Padding(4, 0, 4, 0);
            lblKeyword.Name = "lblKeyword";
            lblKeyword.Size = new Size(76, 25);
            lblKeyword.TabIndex = 3;
            lblKeyword.Text = "Từ khóa";
            // 
            // FormCategoryManagement
            // 
            btnCustomers.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCustomers.Location = new Point(865, 24);
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Size = new Size(230, 42);
            btnCustomers.TabIndex = 10;
            btnCustomers.Text = "Khách hàng →";
            btnCustomers.UseVisualStyleBackColor = true;
            btnCustomers.Click += btnCustomers_Click;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1125, 718);
            Controls.Add(lblId);
            Controls.Add(lblCategoryName);
            Controls.Add(lblDescription);
            Controls.Add(lblKeyword);
            Controls.Add(txtId);
            Controls.Add(txtCategoryName);
            Controls.Add(txtDescription);
            Controls.Add(txtKeyword);
            Controls.Add(btnLoad);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnSearch);
            Controls.Add(dgvCategories);
            Controls.Add(btnCustomers);
            Margin = new Padding(4, 4, 4, 4);
            MinimumSize = new Size(970, 586);
            Name = "FormCategoryManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý nhóm hàng";
            Load += FormCategoryManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private DataGridView dgvCategories = null!;
        private TextBox txtId = null!;
        private TextBox txtCategoryName = null!;
        private TextBox txtDescription = null!;
        private TextBox txtKeyword = null!;
        private Button btnLoad = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnSearch = null!;
        private Button btnCustomers = null!;
        private Label lblId = null!;
        private Label lblCategoryName = null!;
        private Label lblDescription = null!;
        private Label lblKeyword = null!;
    }
}
