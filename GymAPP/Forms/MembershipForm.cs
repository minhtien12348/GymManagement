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
using GymDAL.Entities;

namespace GymAPP.Forms
{
    public partial class MembershipForm : Form
    {
        private readonly MembershipService _membershipService = new MembershipService();
        private readonly MemberService _memberService = new MemberService();
        private readonly PackageService _packageService = new PackageService();



        public MembershipForm()
        {
            InitializeComponent(); //Tạo các controls (ComboBox, Label, Button...)
            cboPackage.SelectedIndexChanged += cboPackage_SelectedIndexChanged;
        }



        private async void MembershipForm_Load(object sender, EventArgs e)
        {

            await LoadMembersAsync();
            await LoadPackagesAsync();
            await LoadMembershipGridAsync();
            dtpStartDate.Value = DateTime.Today;
        }

        private async Task LoadMembersAsync()
        {
            var members = await _memberService.GetAllAsync();

            cboMember.DataSource = members;
            cboMember.DisplayMember = "FullName"; //DisplayMember: Là tên thuộc tính mà người dùng nhìn thấy trên màn hình
            cboMember.ValueMember = "MemberId"; //ValueMember: Là giá trị ẩn bên dưới khi chọn thuộc tính


            cboMember.SelectedIndex = members.Count > 0 ? 0 : -1;
            /*if (members.Count > 0)
             * cboMember.SelectedIndex = 0; Chọn người đầu tiên trong danh sách
             els
                cboMember.SelectedIndex = -1; không chọn gì
             */


        }

        private async Task LoadPackagesAsync()
        {
            var packages = await _packageService.GetAllAsync();

            cboPackage.DataSource = packages;
            cboPackage.DisplayMember = "PackageName";
            cboPackage.ValueMember = "PackageId";
            cboPackage.SelectedIndex = packages.Count > 0 ? 0 : -1;
        }

        //xử lí lại thông tin
        private async Task LoadMembershipGridAsync()
        {
            var list = await _membershipService.GetAllAsync();

            dgvMemberships.DataSource = list.Select(x => new
            {
                x.MembershipId,
                x.MemberId,
                Member = x.Member.FullName,
                Package = x.Package.PackageName,
                x.StartDate,
                x.EndDate,
                //Status = x.EndDate >= DateTime.Today ? "Hoạt động" : "Hết hạn"
                Status = (x.IsActive && x.EndDate >= DateTime.Today) ? "Hoạt động" : "Hết hạn"


            }).ToList();


            dgvMemberships.Columns["MembershipId"].HeaderText = "Mã đăng ký";
            dgvMemberships.Columns["Member"].HeaderText = "Hội viên";
            dgvMemberships.Columns["Package"].HeaderText = "Gói tập";
            dgvMemberships.Columns["StartDate"].HeaderText = "Ngày bắt đầu";
            dgvMemberships.Columns["EndDate"].HeaderText = "Ngày kết thúc";
            dgvMemberships.Columns["Status"].HeaderText = "Trạng thái";
            dgvMemberships.Columns["MemberId"].Visible = false;


            // format ngày cho đẹp
            dgvMemberships.Columns["StartDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvMemberships.Columns["EndDate"].DefaultCellStyle.Format = "dd/MM/yyyy";




        }

        private async void btnRegister_Click(object sender, EventArgs e)
        {
            if (cboMember.SelectedValue == null || cboPackage.SelectedValue == null)
            {
                MessageBox.Show("Hãy chọn hội viên và gói tập !");
                return;
            }

            //SelectedValue trả về kiểu dữ liệu chung là object,phải ép kiểu về số nguyên để phù hợp với ID trong db
            int memberId = (int)cboMember.SelectedValue;
            int packageId = (int)cboPackage.SelectedValue;
            DateTime startDate = dtpStartDate.Value.Date; //chỉ lấy phần ngày

            try
            {
                var dto = new MembershipDto
                {
                    MemberId = memberId,
                    PackageId = packageId,
                    StartDate = startDate
                };

                _membershipService.RegisterWithTransaction(dto);



                await LoadMembershipGridAsync();
                MessageBox.Show("Đăng kí thành công !");
            }

            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }


        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        // khi chọn gói tập thì tự động hiển thị ngày hết hạn
        //sự kiện này xảy ra ngay khi chỉ số (Index) của mục được chọn trong ComboBox thay đổi
        private void cboPackage_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPackage.SelectedItem == null) return;   //kiểm tra chọn gói tập chưa     

            var p = cboPackage.SelectedItem as Package;  // trả về kiểu object đang được chọn, ép kiểu sang Package


            if (p == null) return;

            lblPricePreview.Text = "Giá: " + p.Price.ToString("N0") + " VNĐ";

            var start = dtpStartDate.Value.Date; //lấy ngày bắt đầu từ datetime picker
            var end = start.AddDays(p.DurationDays);
            lblEndDatePreview.Text = "Ngày hết hạn: " + end.ToString("dd/MM/yyyy");
        }



        private void cboPackage_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private async void button1_Click(object sender, EventArgs e)
        {
            if (dgvMemberships.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn dòng cần huỷ.");
                return;
            }

            int id = Convert.ToInt32(dgvMemberships.CurrentRow.Cells["MembershipId"].Value);

            var ok = MessageBox.Show("Huỷ sẽ xoá luôn đăng ký này khỏi hệ thống. Tiếp tục?",
                "Xác nhận", MessageBoxButtons.YesNo);

            if (ok != DialogResult.Yes) return;

            _membershipService.Cancel(id);
            await LoadMembershipGridAsync();
            MessageBox.Show("Đã huỷ (đã xoá khỏi hệ thống).");
        }

        private void dgvMemberships_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private async void btnTransfer_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem người dùng đã chọn thẻ cũ dưới bảng chưa
            if (dgvMemberships.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng click chọn một thẻ tập dưới danh sách để chuyển nhượng!");
                return;
            }
            // 2. Kiểm tra xem đã chọn người nhận ở Combobox chưa
            if (cboMember.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn tên người nhận ở ô Chọn Hội Viên!");
                return;
            }
            // Lấy thông tin ID từ giao diện
            int oldMembershipId = Convert.ToInt32(dgvMemberships.CurrentRow.Cells["MembershipId"].Value);
            int oldMemberId = Convert.ToInt32(dgvMemberships.CurrentRow.Cells["MemberId"].Value);
            int newMemberId = (int)cboMember.SelectedValue;
            // Chặn nếu tự chuyển thẻ cho chính mình
            if (oldMemberId == newMemberId)
            {
                MessageBox.Show("Không thể chuyển nhượng thẻ cho chính mình được!");
                return;
            }
            var ok = MessageBox.Show("Bạn có chắc chắn muốn chuyển thẻ này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ok != DialogResult.Yes) return;
            try
            {
                // 3. Đóng gói dữ liệu vào DTO và gọi hàm Transaction vừa viết ban nãy
                var dto = new TransferMembershipDto
                {
                    OldMembershipId = oldMembershipId,
                    OldMemberId = oldMemberId,
                    NewMemberId = newMemberId
                };
                _membershipService.TransferMembershipWithTransaction(dto);
                // 4. Nếu code chạy mượt mà qua đây (không bị Rollback), báo thành công và load lại bảng
                MessageBox.Show("Chuyển nhượng thẻ thành công tuyệt đối!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadMembershipGridAsync();
            }
            catch (Exception ex)
            {
                // Nếu Transaction bị lỗi (thẻ hết hạn, lỗi DB...), nó sẽ nhảy vào đây
                MessageBox.Show("Lỗi chuyển nhượng: " + ex.Message, "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
