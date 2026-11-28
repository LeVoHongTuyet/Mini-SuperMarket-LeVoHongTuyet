#nullable enable annotations

namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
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
            dgvCustomers = new DataGridView();
            txtCustomerId = new TextBox();
            txtCustomerName = new TextBox();
            txtPhoneNumber = new TextBox();
            txtAddress = new TextBox();
            txtRewardPoints = new TextBox();
            txtKeyword = new TextBox();
            cboMembershipRank = new ComboBox();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnCategories = new Button();
            lblCustomerId = new Label();
            lblCustomerName = new Label();
            lblPhoneNumber = new Label();
            lblAddress = new Label();
            lblRewardPoints = new Label();
            lblMembershipRank = new Label();
            lblKeyword = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();
            //
            // dgvCustomers
            //
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AllowUserToDeleteRows = false;
            dgvCustomers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.Location = new Point(24, 300);
            dgvCustomers.MultiSelect = false;
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.ReadOnly = true;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.Size = new Size(1052, 326);
            dgvCustomers.TabIndex = 12;
            dgvCustomers.CellClick += dgvCustomers_CellClick;
            //
            // Labels
            //
            lblCustomerId.AutoSize = true;
            lblCustomerId.Location = new Point(24, 28);
            lblCustomerId.Name = "lblCustomerId";
            lblCustomerId.Text = "Mã khách hàng";
            lblCustomerName.AutoSize = true;
            lblCustomerName.Location = new Point(24, 72);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Text = "Tên khách hàng";
            lblPhoneNumber.AutoSize = true;
            lblPhoneNumber.Location = new Point(560, 72);
            lblPhoneNumber.Name = "lblPhoneNumber";
            lblPhoneNumber.Text = "Số điện thoại";
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(24, 116);
            lblAddress.Name = "lblAddress";
            lblAddress.Text = "Địa chỉ";
            lblRewardPoints.AutoSize = true;
            lblRewardPoints.Location = new Point(24, 160);
            lblRewardPoints.Name = "lblRewardPoints";
            lblRewardPoints.Text = "Điểm thưởng";
            lblMembershipRank.AutoSize = true;
            lblMembershipRank.Location = new Point(560, 160);
            lblMembershipRank.Name = "lblMembershipRank";
            lblMembershipRank.Text = "Hạng thành viên";
            lblKeyword.AutoSize = true;
            lblKeyword.Location = new Point(24, 260);
            lblKeyword.Name = "lblKeyword";
            lblKeyword.Text = "Từ khóa";
            //
            // Input controls
            //
            txtCustomerId.Location = new Point(170, 24);
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.ReadOnly = true;
            txtCustomerId.Size = new Size(160, 27);
            txtCustomerId.TabIndex = 0;
            txtCustomerName.Location = new Point(170, 68);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(350, 27);
            txtCustomerName.TabIndex = 1;
            txtPhoneNumber.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPhoneNumber.Location = new Point(716, 68);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(360, 27);
            txtPhoneNumber.TabIndex = 2;
            txtAddress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAddress.Location = new Point(170, 112);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(906, 27);
            txtAddress.TabIndex = 3;
            txtRewardPoints.Location = new Point(170, 156);
            txtRewardPoints.Name = "txtRewardPoints";
            txtRewardPoints.Size = new Size(350, 27);
            txtRewardPoints.TabIndex = 4;
            txtRewardPoints.Text = "0";
            cboMembershipRank.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMembershipRank.FormattingEnabled = true;
            cboMembershipRank.Items.AddRange(new object[] { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" });
            cboMembershipRank.Location = new Point(716, 156);
            cboMembershipRank.Name = "cboMembershipRank";
            cboMembershipRank.Size = new Size(360, 28);
            cboMembershipRank.TabIndex = 5;
            cboMembershipRank.SelectedIndex = 0;
            //
            // Action buttons
            //
            btnLoad.Location = new Point(170, 204);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(110, 34);
            btnLoad.TabIndex = 6;
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            btnAdd.Location = new Point(296, 204);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(110, 34);
            btnAdd.TabIndex = 7;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Location = new Point(422, 204);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(110, 34);
            btnUpdate.TabIndex = 8;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Location = new Point(548, 204);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 34);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            //
            // Search controls
            //
            txtKeyword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtKeyword.Location = new Point(170, 256);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(780, 27);
            txtKeyword.TabIndex = 10;
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearch.Location = new Point(966, 252);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(110, 34);
            btnSearch.TabIndex = 11;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            //
            // FormCustomerManagement
            //
            btnCategories.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCategories.Location = new Point(890, 20);
            btnCategories.Name = "btnCategories";
            btnCategories.Size = new Size(186, 34);
            btnCategories.TabIndex = 13;
            btnCategories.Text = "Nhóm hàng →";
            btnCategories.UseVisualStyleBackColor = true;
            btnCategories.Click += btnCategories_Click;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 650);
            Controls.AddRange(new Control[] {
                lblCustomerId, lblCustomerName, lblPhoneNumber, lblAddress,
                lblRewardPoints, lblMembershipRank, lblKeyword,
                txtCustomerId, txtCustomerName, txtPhoneNumber, txtAddress,
                txtRewardPoints, txtKeyword, cboMembershipRank,
                btnLoad, btnAdd, btnUpdate, btnDelete, btnSearch, dgvCustomers,
                btnCategories
            });
            MinimumSize = new Size(1040, 550);
            Name = "FormCustomerManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý khách hàng";
            Load += FormCustomerManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private DataGridView dgvCustomers = null!;
        private TextBox txtCustomerId = null!;
        private TextBox txtCustomerName = null!;
        private TextBox txtPhoneNumber = null!;
        private TextBox txtAddress = null!;
        private TextBox txtRewardPoints = null!;
        private TextBox txtKeyword = null!;
        private ComboBox cboMembershipRank = null!;
        private Button btnLoad = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnSearch = null!;
        private Button btnCategories = null!;
        private Label lblCustomerId = null!;
        private Label lblCustomerName = null!;
        private Label lblPhoneNumber = null!;
        private Label lblAddress = null!;
        private Label lblRewardPoints = null!;
        private Label lblMembershipRank = null!;
        private Label lblKeyword = null!;
    }
}
