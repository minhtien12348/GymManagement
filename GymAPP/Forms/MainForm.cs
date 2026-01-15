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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();



        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        // 1. Khai báo một biến để lưu form đang hiển thị
        private Form activeForm = null;


        // 2. Tạo hàm để mở form con vào panelContent
        private void openChildForm(Form childForm)
        {
            // Nếu có form đang mở rồi thì đóng nó lại
            if (activeForm != null)
                activeForm.Close();

            activeForm = childForm;

            // Thiết lập form con để nó không chạy độc lập mà nằm trong panel
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None; // Xóa thanh tiêu đề (x, _, [])
            childForm.Dock = DockStyle.Fill; // Lấp đầy panel

            panelContent.Controls.Add(childForm);
            panelContent.Tag = childForm;

            childForm.BringToFront();
            childForm.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Gọi hàm đã viết ở trên để mở MemberForm
            openChildForm(new MemberForm());
        }



        private void button2_Click(object sender, EventArgs e)
        {
            openChildForm(new MembershipForm());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            openChildForm(new TrainingSessionForm());
        }

        private void button4_Click(object sender, EventArgs e)
        {
            openChildForm(new StatsForm());
        }

        private void button5_Click(object sender, EventArgs e)
        {
            openChildForm(new PackageForm());
        }

        private void button6_Click(object sender, EventArgs e)
        {
            openChildForm(new TrainerForm());
        }





        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            openChildForm(new RevenueForm());
        }
    }
}
