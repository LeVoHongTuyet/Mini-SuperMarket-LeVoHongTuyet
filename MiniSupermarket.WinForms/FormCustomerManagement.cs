using System.Net.Http.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms {
    public partial class FormCustomerManagement : Form {
        private static HttpClient _client => ApiClientService.Client;
        private readonly AddressPicker addressPicker;

        public FormCustomerManagement() {
            InitializeComponent();
            addressPicker = new AddressPicker(txtAddress);
            Controls.Add(addressPicker);
            dgvCustomers.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            dgvCustomers.ColumnAdded += (_, e) =>
            {
                if (e.Column.DataPropertyName == nameof(CustomerDto.Address))
                {
                    e.Column.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    e.Column.DefaultCellStyle.Padding = new Padding(5, 7, 5, 7);
                }
            };
            Shown += async (_, _) => await addressPicker.LoadPlacesAsync();
            btnDelete.Enabled = SessionManager.CurrentRole == "Admin";
            if (!btnDelete.Enabled) btnDelete.Text = "Xóa (Chỉ Admin)";
            Text = $"Mộc Garden - Quản lý Khách hàng - {SessionManager.CurrentRole}";


        }

        // Tự động tải danh sách khách hàng khi mở Form
        private async void FormCustomerManagement_Load(object sender, EventArgs e) {
            await LoadCustomersAsync();
        }

        // Hàm dùng chung: Gọi API GET lấy danh sách khách hàng đổ lên DataGridView
        private async Task LoadCustomersAsync() {
            try {
                var customers = await _client.GetFromJsonAsync<List<CustomerDto>>("customers");
                dgvCustomers.DataSource = customers;
            } catch (Exception ex) {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nút Tải lại danh sách
        private async void btnLoad_Click(object sender, EventArgs e) {
            await LoadCustomersAsync();
        }

        // Khi click vào một dòng trên DataGridView: Hiển thị dữ liệu lên các ô nhập liệu
        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e) {
            if (e.RowIndex >= 0) {
                DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
                txtCustomerId.Text = row.Cells["CustomerId"].Value?.ToString() ?? string.Empty;
                txtCustomerName.Text = row.Cells["CustomerName"].Value?.ToString() ?? string.Empty;
                txtPhoneNumber.Text = row.Cells["PhoneNumber"].Value?.ToString() ?? string.Empty;
                addressPicker.SetAddress(row.Cells["Address"].Value?.ToString() ?? string.Empty);
                txtRewardPoints.Text = row.Cells["RewardPoints"].Value?.ToString() ?? "0";
                cboMembershipRank.Text = row.Cells["MembershipRank"].Value?.ToString() ?? "Chuẩn";
            }
        }

        // Nút THÊM MỚI (CREATE)
        private async void btnAdd_Click(object sender, EventArgs e) {
            int.TryParse(txtRewardPoints.Text, out int points);

            if (!addressPicker.TryGetAddress(out var address)) return;
            var newCustomer = new {
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = address,
                RewardPoints = points,
                MembershipRank = string.IsNullOrWhiteSpace(cboMembershipRank.Text) ? "Chuẩn" : cboMembershipRank.Text
            };

            var response = await _client.PostAsJsonAsync("customers", newCustomer);
            if (response.IsSuccessStatusCode) {
                MessageBox.Show("Thêm khách hàng mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadCustomersAsync();
                ClearInputs();
            } else {
                MessageBox.Show("Thêm mới thất bại! Kiểm tra lại thông tin hoặc số điện thoại bị trùng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Nút CẬP NHẬT (UPDATE)
        private async void btnUpdate_Click(object sender, EventArgs e) {
            if (string.IsNullOrEmpty(txtCustomerId.Text)) {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(txtCustomerId.Text);
            int.TryParse(txtRewardPoints.Text, out int points);

            if (!addressPicker.TryGetAddress(out var address)) return;
            var updateCustomer = new {
                CustomerId = id,
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = address,
                RewardPoints = points,
                MembershipRank = string.IsNullOrWhiteSpace(cboMembershipRank.Text) ? "Chuẩn" : cboMembershipRank.Text
            };

            var response = await _client.PutAsJsonAsync($"customers/{id}", updateCustomer);
            if (response.IsSuccessStatusCode) {
                MessageBox.Show("Cập nhật khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadCustomersAsync();
                ClearInputs();
            } else {
                MessageBox.Show("Cập nhật thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Nút XÓA (DELETE)
        private async void btnDelete_Click(object sender, EventArgs e) {
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show("Chỉ Admin được phép xóa khách hàng!", "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtCustomerId.Text)) {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(txtCustomerId.Text);
            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa khách hàng ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes) {
                var response = await _client.DeleteAsync($"customers/{id}");
                if (response.IsSuccessStatusCode) {
                    MessageBox.Show("Xóa khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCustomersAsync();
                    ClearInputs();
                } else {
                    MessageBox.Show("Xóa thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        // Nút TÌM KIẾM (SEARCH theo Tên hoặc Số điện thoại)
        private async void btnSearch_Click(object sender, EventArgs e) {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrEmpty(keyword)) {
                await LoadCustomersAsync();
                return;
            }

            try {
                var result = await _client.GetFromJsonAsync<List<CustomerDto>>($"customers/search?keyword={Uri.EscapeDataString(keyword)}");
                dgvCustomers.DataSource = result;
            } catch (Exception) {
                MessageBox.Show("Không tìm thấy khách hàng phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Hàm phụ trợ: Xóa trắng các ô nhập liệu
        private void ClearInputs() {
            txtCustomerId.Text = "";
            txtCustomerName.Text = "";
            txtPhoneNumber.Text = "";
            addressPicker.SetAddress("");
            txtRewardPoints.Text = "0";
            cboMembershipRank.SelectedIndex = 0;
        }
    }

    // Lớp DTO trung gian tại Client hứng dữ liệu JSON trả về từ Server
    public class CustomerDto {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Address { get; set; }
        public int RewardPoints { get; set; }
        public string MembershipRank { get; set; } = "Chuẩn";
    }
}
