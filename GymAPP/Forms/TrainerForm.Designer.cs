namespace GymAPP.Forms
{
    partial class TrainerForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtName = new TextBox();
            txtPhone = new TextBox();
            txtEmail = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            dgvTrainer = new DataGridView();
            txtId = new TextBox();
            groupBox1 = new GroupBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            groupBox3 = new GroupBox();
            groupBox4 = new GroupBox();
            button1 = new Button();
            txtSearch = new TextBox();
            btnSearch = new Button();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvTrainer).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Location = new Point(107, 178);
            txtName.Name = "txtName";
            txtName.Size = new Size(115, 23);
            txtName.TabIndex = 0;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(107, 254);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(115, 23);
            txtPhone.TabIndex = 1;
            txtPhone.KeyPress += txtPhone_KeyPress;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(107, 326);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(115, 23);
            txtEmail.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(6, 34);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(76, 40);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(122, 34);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(76, 40);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(245, 34);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(76, 40);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(76, 393);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(76, 40);
            btnClear.TabIndex = 6;
            btnClear.Text = "Làm mới";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // dgvTrainer
            // 
            dgvTrainer.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTrainer.BackgroundColor = SystemColors.ControlLight;
            dgvTrainer.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTrainer.Dock = DockStyle.Fill;
            dgvTrainer.Location = new Point(3, 19);
            dgvTrainer.Name = "dgvTrainer";
            dgvTrainer.RowTemplate.Height = 25;
            dgvTrainer.Size = new Size(531, 238);
            dgvTrainer.TabIndex = 7;
            // 
            // txtId
            // 
            txtId.Location = new Point(107, 110);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(115, 23);
            txtId.TabIndex = 8;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(btnClear);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtId);
            groupBox1.Controls.Add(txtName);
            groupBox1.Controls.Add(txtPhone);
            groupBox1.Controls.Add(txtEmail);
            groupBox1.Dock = DockStyle.Left;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(263, 450);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin Huấn luyện viên";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(25, 334);
            label4.Name = "label4";
            label4.Size = new Size(36, 15);
            label4.TabIndex = 12;
            label4.Text = "Email";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(25, 257);
            label3.Name = "label3";
            label3.Size = new Size(76, 15);
            label3.TabIndex = 11;
            label3.Text = "Số điện thoại";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(25, 181);
            label2.Name = "label2";
            label2.Size = new Size(64, 15);
            label2.TabIndex = 10;
            label2.Text = "Tên đầy đủ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 114);
            label1.Name = "label1";
            label1.Size = new Size(48, 15);
            label1.TabIndex = 9;
            label1.Text = "Mã HLV";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnUpdate);
            groupBox2.Controls.Add(btnAdd);
            groupBox2.Controls.Add(btnDelete);
            groupBox2.Dock = DockStyle.Bottom;
            groupBox2.Location = new Point(263, 351);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(537, 99);
            groupBox2.TabIndex = 10;
            groupBox2.TabStop = false;
            groupBox2.Text = "Tác vụ";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dgvTrainer);
            groupBox3.Dock = DockStyle.Fill;
            groupBox3.Location = new Point(263, 91);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(537, 260);
            groupBox3.TabIndex = 11;
            groupBox3.TabStop = false;
            groupBox3.Text = "Danh sách Huấn luyện viên ";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(button1);
            groupBox4.Controls.Add(txtSearch);
            groupBox4.Controls.Add(btnSearch);
            groupBox4.Dock = DockStyle.Top;
            groupBox4.Location = new Point(263, 0);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(537, 91);
            groupBox4.TabIndex = 12;
            groupBox4.TabStop = false;
            // 
            // button1
            // 
            button1.Location = new Point(439, 34);
            button1.Name = "button1";
            button1.Size = new Size(86, 37);
            button1.TabIndex = 8;
            button1.Text = "Hiện tất cả";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(31, 22);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(278, 23);
            txtSearch.TabIndex = 7;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(333, 22);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(80, 25);
            btnSearch.TabIndex = 6;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Franklin Gothic Demi Cond", 21.75F, FontStyle.Regular, GraphicsUnit.Point);
            label5.ForeColor = SystemColors.MenuHighlight;
            label5.Location = new Point(25, 29);
            label5.Name = "label5";
            label5.Size = new Size(201, 37);
            label5.TabIndex = 13;
            label5.Text = "FITNESS CENTER";
            // 
            // TrainerForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox4);
            Controls.Add(groupBox1);
            Name = "TrainerForm";
            Text = "TrainerForm";
            Load += TrainerForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTrainer).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtName;
        private TextBox txtPhone;
        private TextBox txtEmail;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private DataGridView dgvTrainer;
        private TextBox txtId;
        private GroupBox groupBox1;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private Button button1;
        private TextBox txtSearch;
        private Button btnSearch;
        private Label label5;
    }
}