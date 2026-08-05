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

namespace GymAPP.Forms
{
    public partial class LoginForm : Form
    {
        

        public LoginForm()
        {
            InitializeComponent();
            CenterPanel();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Kịch bản hardcode: Kiểm tra tài khoản là admin và mật khẩu là 123
            if (txtUsername.Text == "admin" && txtPassword.Text == "123")
            {
                // Mở màn hình chính lên
                MainForm mainForm = new MainForm();
                this.Hide(); // Ẩn màn hình đăng nhập đi

                mainForm.ShowDialog(); // Chờ đến khi màn hình chính bị tắt

                this.Close(); // Tắt luôn màn hình đăng nhập ngầm để thoát hoàn toàn phần mềm
            }
            else
            {
                // Hiển thị thông báo nếu nhập sai
                MessageBox.Show("Tài khoản hoặc mật khẩu không đúng!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }



        private void CenterPanel()
        {
            
        }

        private void LoginForm_Resize(object sender, EventArgs e)
        {
           
        }
    }
}
