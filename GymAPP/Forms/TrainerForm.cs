using GymBUL;
using GymBUL.Implementations;
using GymDAL.DTO;

namespace GymAPP.Forms
{
    public partial class TrainerForm : Form
    {
        private readonly TrainerService _service = new();

        public TrainerForm()
        {
            InitializeComponent();

            dgvTrainer.CellClick += dgvTrainer_CellClick;



            ClearForm();


        }

        //load từ datagridview lên ô nhập
        private void dgvTrainer_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvTrainer.Rows[e.RowIndex];

            txtId.Text = row.Cells["TrainerId"].Value?.ToString() ?? "";
            txtName.Text = row.Cells["FullName"].Value?.ToString() ?? "";
            txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";
            txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";

        }


        private async void TrainerForm_Load(object sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            dgvTrainer.DataSource = null;
            dgvTrainer.DataSource = await _service.GetAllAsync();


            dgvTrainer.Columns["TrainerId"].HeaderText = "Mã HLV";
            dgvTrainer.Columns["FullName"].HeaderText = "Họ tên";
            dgvTrainer.Columns["Phone"].HeaderText = "Số điện thoại";
            dgvTrainer.Columns["Email"].HeaderText = "Email";


        }

        private void ClearForm()
        {
            txtId.Text = "";
            txtName.Text = "";
            txtPhone.Text = "";
            txtEmail.Text = "";
            txtName.Focus();
        }

        // xác thực dữ liệu
        private bool TryReadForm(out TrainerDto dto, out string error)
        {
            dto = new TrainerDto();
            error = "";

            var name = txtName.Text.Trim();
            var phone = txtPhone.Text.Trim();
            var email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                error = "Tên huấn luyện viên không được để trống.";
                return false;
            }


            if (string.IsNullOrWhiteSpace(phone))
            {
                error = "Số điện thoại không được để trống.";
                return false;
            }

            if (phone.Length != 10)
            {
                error = "Số điện thoại phải đủ 10 chữ số.";
                return false;
            }


            if (string.IsNullOrWhiteSpace(email))
            {
                error = "Email không được để trống.";
                return false;
            }

            //kiểm tra xem chuỗi có kết thúc bằng cụm từ @gmail.com, không phân biệt chữ hoa, thường
            if (!email.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase))
            {
                error = "Email huấn luyện viên phải có dạng ...@gmail.com";
                return false;
            }


            dto = new TrainerDto
            {
                FullName = name,
                Phone = phone,
                Email = email
            };
            return true;
        }

        private int? GetSelectedTrainerId() //int?: có thể trả về giá trị null
        {
            if (dgvTrainer.CurrentRow == null) return null;
            if (dgvTrainer.CurrentRow.Cells["TrainerId"].Value == null) return null;

            // MemberId chỉ tồn tại trong Entity
            return Convert.ToInt32(dgvTrainer.CurrentRow.Cells["TrainerId"].Value);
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
            var id = GetSelectedTrainerId();
            if (id == null)
            {
                MessageBox.Show("Hãy chọn 1 huấn luyện viên để sửa.", "Info");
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
            var id = GetSelectedTrainerId();
            if (id == null)
            {
                MessageBox.Show("Hãy chọn 1 huấn luyện viên để xóa.", "Info");
                return;
            }

            var ok = MessageBox.Show("Xoá huấn luyện viên này?", "Confirm",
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

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            //kiểm tra số và kiểm tra phím chức năng
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                //Handled: đã được xử lí
                e.Handled = true; //chặn không cho hiện lên màn, e: đối tượng chứa info sự kiện
            }
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            var keyword = txtSearch.Text.Trim();
            var results = await _service.SearchAsync(keyword);

            dgvTrainer.DataSource = null;
            dgvTrainer.DataSource = results;


            dgvTrainer.Columns["TrainerId"].HeaderText = "Mã HLV";
            dgvTrainer.Columns["FullName"].HeaderText = "Họ tên";
            dgvTrainer.Columns["Phone"].HeaderText = "Số điện thoại";
            dgvTrainer.Columns["Email"].HeaderText = "Email";
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            dgvTrainer.DataSource = null;
            dgvTrainer.DataSource = await _service.GetAllAsync();



            dgvTrainer.Columns["TrainerId"].HeaderText = "Mã HLV";
            dgvTrainer.Columns["FullName"].HeaderText = "Họ tên";
            dgvTrainer.Columns["Phone"].HeaderText = "Số điện thoại";
            dgvTrainer.Columns["Email"].HeaderText = "Email";
        }
    }
}
