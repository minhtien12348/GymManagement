using GymBUL.Implementations;
using GymDAL.DTO;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace GymAPP.Forms
{
    public partial class PackageForm : Form
    {
        private readonly PackageService _service = new();
        public PackageForm()
        {
            InitializeComponent();

            dgvPackages.CellClick += dgvPackages_CellClick;



            ClearForm();

        }

        //load từ datagridview lên ô nhập
        private void dgvPackages_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvPackages.Rows[e.RowIndex];

            txtId.Text = row.Cells["PackageId"].Value?.ToString() ?? "";
            txtPkgName.Text = row.Cells["PackageName"].Value?.ToString() ?? "";
            txtDuration.Text = row.Cells["DurationDays"].Value?.ToString() ?? "";
            txtPrice.Text = row.Cells["Price"].Value?.ToString() ?? "";

        }



        private async void PackageForm_Load(object sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            dgvPackages.DataSource = null;
            dgvPackages.DataSource = await _service.GetAllAsync();

            dgvPackages.Columns["PackageId"].HeaderText = "Mã gói tập";
            dgvPackages.Columns["PackageName"].HeaderText = "Loại gói tập";
            dgvPackages.Columns["DurationDays"].HeaderText = "Số ngày diễn ra";
            dgvPackages.Columns["Price"].HeaderText = "Giá gói";



        }


        private void ClearForm()
        {
            txtId.Text = "";
            txtPkgName.Text = "";
            txtDuration.Text = "";
            txtPrice.Text = "";
            txtPkgName.Focus();
        }

        // xác thực dữ liệu
        private bool TryReadForm(out PackageDto dto, out string error)
        {
            dto = new PackageDto();
            error = "";

            var name = txtPkgName.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                error = "PackageName không được để trống.";
                return false;
            }

            if (!int.TryParse(txtDuration.Text.Trim(), out var days))
            {
                error = "DurationDays phải là số nguyên (ví dụ 30).";
                return false;
            }

            if (days <= 0)
            {
                error = "DurationDays phải > 0.";
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out var price))
            {
                error = "Price phải là số (ví dụ 299000 hoặc 299000.5).";
                return false;
            }
            if (price < 0)
            {
                error = "Price không được âm.";
                return false;
            }

            dto = new PackageDto
            {
                PackageName = name,
                DurationDays = days,
                Price = price
            };

            return true;

        }
        private int? GetSelectedId()
        {
            if (dgvPackages.CurrentRow == null) return null;
            var val = dgvPackages.CurrentRow.Cells["PackageId"].Value;
            if (val == null) return null;
            return Convert.ToInt32(val);
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (!TryReadForm(out var dto, out var err))
            {
                MessageBox.Show(err, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _service.Create(dto);
            await LoadDataAsync();
            ClearForm();

        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            var id = GetSelectedId();

            if (id == null)
            {
                MessageBox.Show("Hãy chọn 1 gói để sửa.", "Info");
                return;
            }

            if (!TryReadForm(out var dto, out var err))
            {
                MessageBox.Show(err, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _service.Update(id.Value, dto);
            await LoadDataAsync();
            ClearForm();

        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            var id = GetSelectedId();
            if (id == null)
            {
                MessageBox.Show("Hãy chọn 1 gói để xoá.", "Info");
                return;
            }

            var ok = MessageBox.Show("Xoá gói tập này?", "Confirm",
         MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (ok != DialogResult.Yes) return;

            try
            {
                _service.Delete(id.Value);
                await LoadDataAsync();
                ClearForm();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể xoá", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }


        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            var keyword = txtSearch.Text.Trim();
            var results = await _service.SearchAsync(keyword);

            dgvPackages.DataSource = null;
            dgvPackages.DataSource = results;

            dgvPackages.Columns["PackageId"].HeaderText = "Mã gói tập";
            dgvPackages.Columns["PackageName"].HeaderText = "Loại gói tập";
            dgvPackages.Columns["DurationDays"].HeaderText = "Số ngày diễn ra";
            dgvPackages.Columns["Price"].HeaderText = "Giá gói";

        }

        private async void button1_Click(object sender, EventArgs e)
        {
            dgvPackages.DataSource = null;
            dgvPackages.DataSource = await _service.GetAllAsync();

            dgvPackages.Columns["PackageId"].HeaderText = "Mã gói tập";
            dgvPackages.Columns["PackageName"].HeaderText = "Loại gói tập";
            dgvPackages.Columns["DurationDays"].HeaderText = "Số ngày diễn ra";
            dgvPackages.Columns["Price"].HeaderText = "Giá gói";
        }
    }
}
