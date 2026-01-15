using GymBUL.Implementations;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GymAPP.Forms
{
    public partial class StatsForm : Form
    {
        public StatsForm()
        {
            InitializeComponent();
        }

        private void StatsForm_Load(object sender, EventArgs e)
        {
            var service = new MembershipService();
            var activeList = service.GetActiveMemberships();



            //service.RefreshActiveStatus();
            lblActive.Text = $"Hội viên đang hoạt động: {activeList.Count}";

            dgvActiveMembers.DataSource = activeList.Select( m=> new
               
            {
                    MemberName = m.Member.FullName,
                    PackageName = m.Package.PackageName,
                    StartDate = m.StartDate.ToString("dd/MM/yyyy"),
                    EndDate = m.EndDate.ToString("dd/MM/yyyy"),
                    //Status = m.IsActive ? "Còn hạn" : "Hết hạn"
            }
              
                ).ToList();


            dgvActiveMembers.Columns["MemberName"].HeaderText = "Tên hội viên";
            dgvActiveMembers.Columns["PackageName"].HeaderText = "Gói tập";
            dgvActiveMembers.Columns["StartDate"].HeaderText = "Ngày bắt đầu";
            dgvActiveMembers.Columns["EndDate"].HeaderText = "Ngày kết thúc";
           // dgvActiveMembers.Columns["Status"].HeaderText = "Trạng thái";
        }
    }
}
