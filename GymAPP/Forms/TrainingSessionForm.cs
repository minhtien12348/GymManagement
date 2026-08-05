using GymBUL.Implementations;
using GymDAL.DTO;
using GymDAL.Entities;

namespace GymAPP.Forms
{
    public partial class TrainingSessionForm : Form
    {

        private readonly TrainingSessionService _service = new TrainingSessionService();
        private readonly MemberService _memberService = new MemberService();
        private readonly TrainerService _trainerService = new TrainerService();
        //private List<ActiveMemberForSessionDto> _activeMembers = new();
        private readonly MembershipService _membershipService = new MembershipService();



        public TrainingSessionForm()
        {
            InitializeComponent();

            //dgvSessions.CellFormatting += dgvSessions_CellFormatting;
            dgvSessions.SelectionChanged += dgvSessions_SelectionChanged;


            dtpSessionDate.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpSessionDate.Format = DateTimePickerFormat.Custom;


        }

        private async void TrainingSessionForm_Load(object sender, EventArgs e)
        {
            await LoadCombosAsync();
            await LoadDataAsync();


            ClearForm();
        }

        // load dữ liệu lên combo box
        private async Task LoadCombosAsync()
        {
            var members = _membershipService.GetActiveMembersForSession();
            cboMember.DataSource = members;
            cboMember.DisplayMember = "Display";
            cboMember.ValueMember = "MemberId";

            var trainers = await _trainerService.GetAllAsync();   // List<Trainer>
            cboTrainer.DataSource = trainers;
            cboTrainer.DisplayMember = "FullName";
            cboTrainer.ValueMember = "TrainerId";

            //lọc 
            cboFilterTrainer.DataSource = trainers.ToList();
            cboFilterTrainer.DisplayMember = "FullName";
            cboFilterTrainer.ValueMember = "TrainerId";


        }

        //căn chỉnh tên cột và định dạng cột hiển thị lên datagridview
        //xóa
        private void LoadGrid(List<TrainingSession> data)
        {
            dgvSessions.AutoGenerateColumns = false;
            dgvSessions.DataSource = null;
            dgvSessions.DataSource = data;

            if (dgvSessions.Columns.Count == 0)
            {
                dgvSessions.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = "Mã phiên tập",
                    DataPropertyName = "TrainingSessionId",
                    Width = 80
                });

                dgvSessions.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = "Hội viên",
                    DataPropertyName = "Member", // sẽ dùng CellFormatting để hiện tên
                    Width = 180
                });

                dgvSessions.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = "HLV",
                    DataPropertyName = "Trainer",
                    Width = 180
                });

                dgvSessions.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = "Ngày tập",
                    DataPropertyName = "SessionDate",
                    Width = 160,
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        Format = "dd/MM/yyyy HH:mm"
                    }
                });

                dgvSessions.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = "Ghi chú",
                    DataPropertyName = "Note",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                });

            }




        }


        //load tất cả dữ liệu lên datagridview
        private async Task LoadDataAsync()
        {
            var list = await _service.GetAllAsync(); // List<TrainingSession> đã Include


            BindSessionsToGrid(list);


        }





        //cách hiển thị ô lên datagridview
        private void dgvSessions_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var colName = dgvSessions.Columns[e.ColumnIndex].Name;

            // DataBoundItem phải là TrainingSession (Cách A)
            if (dgvSessions.Rows[e.RowIndex].DataBoundItem is not TrainingSession s) return;

            if (colName == "Member")
            {
                e.Value = s.Member?.FullName ?? "";
                e.FormattingApplied = true;
            }
            else if (colName == "Trainer")
            {
                e.Value = s.Trainer?.FullName ?? "";
                e.FormattingApplied = true;
            }
        }


        // đổ dữ liệu lên text box khi click 1 dòng
        private void dgvSessions_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSessions.CurrentRow?.DataBoundItem is not TrainingSession s)
                return;

            txtSessionId.Text = s.TrainingSessionId.ToString();
            cboMember.SelectedValue = s.MemberId;
            cboTrainer.SelectedValue = s.TrainerId;

            var v = s.SessionDate;

            // kéo v vào trong khoảng hợp lệ hiện tại
            if (v < dtpSessionDate.MinDate) v = dtpSessionDate.MinDate;
            if (v > dtpSessionDate.MaxDate) v = dtpSessionDate.MaxDate;

            dtpSessionDate.Value = v;



            txtNote.Text = s.Note ?? "";
        }



        //xác thực DTO
        private TrainingSessionDto ReadForm()
        {
            return new TrainingSessionDto
            {
                TrainingSessionId = int.TryParse(txtSessionId.Text, out var id) ? id : 0,
                MemberId = (int)cboMember.SelectedValue,
                TrainerId = (int)cboTrainer.SelectedValue,
                SessionDate = dtpSessionDate.Value,
                Note = txtNote.Text.Trim()


            };
        }


        //hiển thị đúng định dạng lên datagridview
        private void BindSessionsToGrid(List<TrainingSession> list)
        {
            dgvSessions.AutoGenerateColumns = true;
            dgvSessions.DataSource = null;
            dgvSessions.DataSource = list;

            // Header
            dgvSessions.Columns["TrainingSessionId"].HeaderText = "Mã phiên tập";
            dgvSessions.Columns["Member"].HeaderText = "Hội viên";
            dgvSessions.Columns["Trainer"].HeaderText = "HLV";
            dgvSessions.Columns["SessionDate"].HeaderText = "Ngày tập";
            dgvSessions.Columns["Note"].HeaderText = "Ghi chú";

            dgvSessions.Columns["SessionDate"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

            // Thứ tự
            dgvSessions.Columns["TrainingSessionId"].DisplayIndex = 0;
            dgvSessions.Columns["Member"].DisplayIndex = 1;
            dgvSessions.Columns["Trainer"].DisplayIndex = 2;
            dgvSessions.Columns["SessionDate"].DisplayIndex = 3;
            dgvSessions.Columns["Note"].DisplayIndex = 4;

            // Ẩn FK
            if (dgvSessions.Columns.Contains("MemberId")) dgvSessions.Columns["MemberId"].Visible = false;
            if (dgvSessions.Columns.Contains("TrainerId")) dgvSessions.Columns["TrainerId"].Visible = false;
            if (dgvSessions.Columns["MembershipId"] != null)
                dgvSessions.Columns["MembershipId"].Visible = false;

            if (dgvSessions.Columns["Membership"] != null)
                dgvSessions.Columns["Membership"].Visible = false;

        }

        //Áp giới hạn ngày cho datetime picker
        private void ApplySessionDateLimit(DateTime endDate)
        {
            var now = DateTime.Now;

            dtpSessionDate.MinDate = now;
            dtpSessionDate.MaxDate = endDate;

            // kéo Value về hợp lệ nếu đang nằm ngoài khoảng
            if (dtpSessionDate.Value < dtpSessionDate.MinDate)
                dtpSessionDate.Value = dtpSessionDate.MinDate;

            if (dtpSessionDate.Value > dtpSessionDate.MaxDate)
                dtpSessionDate.Value = dtpSessionDate.MaxDate;
        }


        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (cboMember.SelectedValue == null || cboTrainer.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn đầy đủ Học viên và Huấn luyện viên!");
                return; // Dừng lại, không chạy hàm ReadForm() nữa
            }

            try
            {
                _service.CreateWithTransaction(ReadForm());


                await LoadDataAsync();
                //ClearForm();
                MessageBox.Show("Đã thêm lịch tập.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                _service.Update(ReadForm());
                await LoadDataAsync();
                ClearForm();
                MessageBox.Show("Đã cập nhật lịch tập.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtSessionId.Text, out var id) || id <= 0)
                {
                    MessageBox.Show("Chọn 1 lịch tập để xoá.");
                    return;
                }

                _service.Delete(id);
                await LoadDataAsync();
                ClearForm();
                MessageBox.Show("Đã xoá lịch tập.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }



        //làm mới form
        private void ClearForm()
        {
            //txtSessionId.Text = "0";
            if (cboMember.Items.Count > 0)
                cboMember.SelectedIndex = 0;
            if (cboTrainer.Items.Count > 0)
                cboTrainer.SelectedIndex = 0;
            dtpSessionDate.Value = DateTime.Now;
            txtNote.Clear();
        }


        //lọc theo id hlv
        private async void btnFilterTrainer_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(cboFilterTrainer.SelectedValue?.ToString(), out int trainerId))
            {
                MessageBox.Show("Dữ liệu huấn luyện viên không hợp lệ!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // dgvSessions.DataSource = null;
            //dgvSessions.DataSource = await _service.GetByTrainerAsync(trainerId);

            var list = await _service.GetByTrainerAsync(trainerId);
            BindSessionsToGrid(list);


        }


        //lọc theo ngày
        private async void btnFilterDate_Click(object sender, EventArgs e)
        {
            dgvSessions.DataSource = null;
            // dgvSessions.DataSource = await _service.GetByDateAsync(dtpFilterDate.Value.Date);

            var list = await _service.GetByDateAsync(dtpFilterDate.Value.Date);
            BindSessionsToGrid(list);
        }


        private async void btnShow_Click(object sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            //LoadGrid(_service.GetAll());
        }

        private void txtNote_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void cboMember_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMember.SelectedItem is not ActiveMemberForSessionDto m) return;

           info.Text = $"Gói: {m.PackageName} | Hết hạn: {m.EndDate:dd/MM/yyyy}";

            ApplySessionDateLimit(m.EndDate);
        }
    }
}
