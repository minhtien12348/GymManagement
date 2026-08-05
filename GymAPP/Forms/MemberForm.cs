using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GymBUL.Implementations;
using GymDAL.DTO;

namespace GymAPP.Forms
{
    public partial class MemberForm : Form
    {
        private readonly MemberService _service = new();

        public MemberForm()
        {
            InitializeComponent();

            //khi sự kiện cell click xảy ra hãy thực hiện thêm hành động này.
            dgvMember.CellClick += dgvMember_CellClick;


            ClearForm();


        }


        private void dgvMember_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvMember.Rows[e.RowIndex]; //lấy về chỉ số hàng

            txtId.Text = row.Cells["MemberId"].Value?.ToString() ?? "";
            txtName.Text = row.Cells["FullName"].Value?.ToString() ?? ""; //?? "": nếu kết quả cuối cùng là null, lấy giá trị mặc định là 1 chuỗi rỗng
            txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";
            txtDoB.Text = row.Cells["DoB"].Value?.ToString() ?? "";
        }



        private async void MemberForm_Load(object sender, EventArgs e)
        {
            await LoadDataAsync();
        }


        private async Task LoadDataAsync()
        {
            dgvMember.DataSource = null;
            dgvMember.DataSource = await _service.GetAllAsync();

            dgvMember.Columns["MemberId"].HeaderText = "Mã hội viên";
            dgvMember.Columns["FullName"].HeaderText = "Họ tên";
            dgvMember.Columns["Phone"].HeaderText = "Số điện thoại";
            dgvMember.Columns["DoB"].HeaderText = "Năm sinh";
            dgvMember.Columns["JoinDate"].HeaderText = "Ngày tham gia";

            dgvMember.Columns["JoinDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }


        //làm trống các ô nhập
        private void ClearForm()
        {
            txtId.Text = "";
            txtName.Text = "";
            txtPhone.Text = "";
            txtDoB.Text = "";
            txtName.Focus(); //con trỏ chuột nhảy về ô đầu tiên
        }

        // hàm kiểm tra nhập liệu vào textbox
        private bool TryReadForm(out MemberDto dto, out string error)
        {
            dto = new MemberDto();
            error = "";

            var name = txtName.Text.Trim();
            var phone = txtPhone.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                error = "Tên của Hội viên không được để trống.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(phone))
            {
                error = "Số điện thoại không được để trống.";
                return false;
            }

            if (!int.TryParse(txtDoB.Text.Trim(), out var dob))
            {
                error = "Năm sinh phải là số (ví dụ 2003).";
                return false;
            }

            
            if (dob < 1960 || dob > 2020)
            {
                error = $"Năm sinh phải trong khoảng 1900 - 2020.";
                return false;
            }

            if (phone.Length != 10)
            {
                error = "Số điện thoại phải đủ 10 chữ số.";
                return false;
            }

            dto = new MemberDto
            {
                FullName = name,
                Phone = phone,
                DoB = dob
            };

            return true;
        }

        private int? GetSelectedMemberId() //int?: có thể trả về giá trị null
        {
            if (dgvMember.CurrentRow == null) return null;
            if (dgvMember.CurrentRow.Cells["MemberId"].Value == null) return null;

            // MemberId chỉ tồn tại trong Entity
            return Convert.ToInt32(dgvMember.CurrentRow.Cells["MemberId"].Value);
        }



        private async void addMember_Click(object sender, EventArgs e)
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

        private async void updateMember_Click(object sender, EventArgs e)
        {
            var id = GetSelectedMemberId();
            if (id == null)
            {
                MessageBox.Show("Hãy chọn 1 hội viên để sửa.", "Info");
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

        private async void deleteMember_Click(object sender, EventArgs e)
        {
            var id = GetSelectedMemberId();

            if (id == null)
            {
                MessageBox.Show("Hãy chọn 1 hội viên để xoá.", "Info");
                return;
            }

            var ok = MessageBox.Show("Xoá hội viên này?", "Confirm",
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
                MessageBox.Show(ex.Message, "Không thể xoá", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }



        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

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

            dgvMember.DataSource = null;
            dgvMember.DataSource = results;

            dgvMember.Columns["MemberId"].HeaderText = "Mã hội viên";
            dgvMember.Columns["FullName"].HeaderText = "Họ tên";
            dgvMember.Columns["Phone"].HeaderText = "Số điện thoại";
            dgvMember.Columns["DoB"].HeaderText = "Năm sinh";
            dgvMember.Columns["JoinDate"].HeaderText = "Ngày tham gia";

            dgvMember.Columns["JoinDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            dgvMember.DataSource = null;
            dgvMember.DataSource = await _service.GetAllAsync();

            dgvMember.Columns["MemberId"].HeaderText = "Mã hội viên";
            dgvMember.Columns["FullName"].HeaderText = "Họ tên";
            dgvMember.Columns["Phone"].HeaderText = "Số điện thoại";
            dgvMember.Columns["DoB"].HeaderText = "Năm sinh";
            dgvMember.Columns["JoinDate"].HeaderText = "Ngày tham gia";

            dgvMember.Columns["JoinDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }
    }
}
