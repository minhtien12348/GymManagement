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

        //  Khai báo một biến để lưu form đang hiển thị
        private Form activeForm = null;


        // Tạo hàm để mở form con vào panelContent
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


        private void ResetAllButtons()
        {
            button1.Font = new Font(button1.Font, FontStyle.Regular);
            button1.BackColor = SystemColors.GradientActiveCaption;

            button2.Font = new Font(button2.Font, FontStyle.Regular);
            button2.BackColor = SystemColors.GradientActiveCaption;

            button3.Font = new Font(button3.Font, FontStyle.Regular);
            button3.BackColor = SystemColors.GradientActiveCaption;

            button4.Font = new Font(button4.Font, FontStyle.Regular);
            button4.BackColor = SystemColors.GradientActiveCaption;

            button5.Font = new Font(button5.Font, FontStyle.Regular);
            button5.BackColor = SystemColors.GradientActiveCaption;

            button6.Font = new Font(button6.Font, FontStyle.Regular);
            button6.BackColor = SystemColors.GradientActiveCaption;

           
        }

        // Làm đậm button được chọn
        private void HighlightButton(Button button)
        {
            ResetAllButtons(); 
            button.Font = new Font(button.Font, FontStyle.Bold); // Làm đậm chữ
            button.BackColor = SystemColors.ControlDark; // Đổi màu nền đậm hơn
        }

        private void button1_Click(object sender, EventArgs e)
        {
            HighlightButton(button1);
            // Gọi hàm đã viết ở trên để mở MemberForm
            openChildForm(new MemberForm());
        }



        private void button2_Click(object sender, EventArgs e)
        {
            HighlightButton(button2);
            openChildForm(new MembershipForm());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            HighlightButton(button3);
            openChildForm(new TrainingSessionForm());
        }

        private void button4_Click(object sender, EventArgs e)
        {
            HighlightButton(button4);
            openChildForm(new StatsForm());
        }

        private void button5_Click(object sender, EventArgs e)
        {
            HighlightButton(button5);
            openChildForm(new PackageForm());
        }

        private void button6_Click(object sender, EventArgs e)
        {
            HighlightButton(button6);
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
