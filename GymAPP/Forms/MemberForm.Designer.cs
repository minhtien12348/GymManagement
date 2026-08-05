namespace GymAPP.Forms
{
    partial class MemberForm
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
            groupBox2 = new GroupBox();
            dgvMember = new DataGridView();
            panel2 = new Panel();
            groupBox1 = new GroupBox();
            btnClear = new Button();
            txtId = new TextBox();
            label2 = new Label();
            label6 = new Label();
            txtName = new TextBox();
            label7 = new Label();
            txtPhone = new TextBox();
            label8 = new Label();
            label1 = new Label();
            txtDoB = new TextBox();
            groupBox3 = new GroupBox();
            deleteMember = new Button();
            updateMember = new Button();
            addMember = new Button();
            panel1 = new Panel();
            panel3 = new Panel();
            panel5 = new Panel();
            groupBox4 = new GroupBox();
            txtSearch = new TextBox();
            btnSearch = new Button();
            panel4 = new Panel();
            panel6 = new Panel();
            label3 = new Label();
            button1 = new Button();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMember).BeginInit();
            panel2.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel5.SuspendLayout();
            groupBox4.SuspendLayout();
            panel4.SuspendLayout();
            panel6.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvMember);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(0, 66);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(547, 254);
            groupBox2.TabIndex = 17;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách học viên";
            // 
            // dgvMember
            // 
            dgvMember.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMember.BackgroundColor = SystemColors.ButtonFace;
            dgvMember.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMember.Dock = DockStyle.Fill;
            dgvMember.GridColor = SystemColors.ButtonFace;
            dgvMember.Location = new Point(3, 19);
            dgvMember.MultiSelect = false;
            dgvMember.Name = "dgvMember";
            dgvMember.ReadOnly = true;
            dgvMember.RowTemplate.Height = 25;
            dgvMember.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMember.Size = new Size(541, 232);
            dgvMember.TabIndex = 9;
            // 
            // panel2
            // 
            panel2.Controls.Add(groupBox1);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(10, 10);
            panel2.Name = "panel2";
            panel2.Size = new Size(284, 433);
            panel2.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnClear);
            groupBox1.Controls.Add(txtId);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(txtName);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(txtPhone);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtDoB);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(284, 433);
            groupBox1.TabIndex = 16;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin học viên";
            // 
            // btnClear
            // 
            btnClear.ForeColor = Color.Black;
            btnClear.Location = new Point(12, 288);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(72, 29);
            btnClear.TabIndex = 7;
            btnClear.Text = "Làm mới";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // txtId
            // 
            txtId.Location = new Point(90, 69);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(121, 23);
            txtId.TabIndex = 20;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 72);
            label2.Name = "label2";
            label2.Size = new Size(72, 15);
            label2.TabIndex = 21;
            label2.Text = "Mã học viên";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(8, 220);
            label6.Name = "label6";
            label6.Size = new Size(58, 15);
            label6.TabIndex = 18;
            label6.Text = "Năm sinh";
            // 
            // txtName
            // 
            txtName.Location = new Point(90, 112);
            txtName.Name = "txtName";
            txtName.Size = new Size(121, 23);
            txtName.TabIndex = 10;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(8, 169);
            label7.Name = "label7";
            label7.Size = new Size(76, 15);
            label7.TabIndex = 17;
            label7.Text = "Số điện thoại";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(90, 166);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(121, 23);
            txtPhone.TabIndex = 11;
            txtPhone.KeyPress += txtPhone_KeyPress;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(30, 115);
            label8.Name = "label8";
            label8.Size = new Size(25, 15);
            label8.TabIndex = 19;
            label8.Text = "Tên";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Franklin Gothic Demi Cond", 21.75F, FontStyle.Regular, GraphicsUnit.Point);
            label1.ForeColor = SystemColors.MenuHighlight;
            label1.Location = new Point(23, 19);
            label1.Name = "label1";
            label1.Size = new Size(201, 37);
            label1.TabIndex = 0;
            label1.Text = "FITNESS CENTER";
            // 
            // txtDoB
            // 
            txtDoB.Location = new Point(90, 217);
            txtDoB.Name = "txtDoB";
            txtDoB.Size = new Size(121, 23);
            txtDoB.TabIndex = 12;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(deleteMember);
            groupBox3.Controls.Add(updateMember);
            groupBox3.Controls.Add(addMember);
            groupBox3.Dock = DockStyle.Fill;
            groupBox3.Location = new Point(0, 0);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(547, 113);
            groupBox3.TabIndex = 18;
            groupBox3.TabStop = false;
            groupBox3.Text = "Tác vụ";
            // 
            // deleteMember
            // 
            deleteMember.ForeColor = Color.Black;
            deleteMember.Location = new Point(181, 38);
            deleteMember.Name = "deleteMember";
            deleteMember.Size = new Size(116, 51);
            deleteMember.TabIndex = 6;
            deleteMember.Text = "Xóa hội viên";
            deleteMember.UseVisualStyleBackColor = true;
            deleteMember.Click += deleteMember_Click;
            // 
            // updateMember
            // 
            updateMember.ForeColor = Color.Black;
            updateMember.Location = new Point(363, 38);
            updateMember.Name = "updateMember";
            updateMember.Size = new Size(116, 51);
            updateMember.TabIndex = 8;
            updateMember.Text = "Sửa hội viên";
            updateMember.UseVisualStyleBackColor = true;
            updateMember.Click += updateMember_Click;
            // 
            // addMember
            // 
            addMember.ForeColor = Color.Black;
            addMember.Location = new Point(6, 38);
            addMember.Name = "addMember";
            addMember.Size = new Size(116, 51);
            addMember.TabIndex = 1;
            addMember.Text = "Thêm hội viên";
            addMember.UseVisualStyleBackColor = true;
            addMember.Click += addMember_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 45);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(10);
            panel1.Size = new Size(851, 453);
            panel1.TabIndex = 19;
            // 
            // panel3
            // 
            panel3.Controls.Add(panel5);
            panel3.Controls.Add(panel4);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(294, 10);
            panel3.Name = "panel3";
            panel3.Size = new Size(547, 433);
            panel3.TabIndex = 19;
            // 
            // panel5
            // 
            panel5.Controls.Add(groupBox2);
            panel5.Controls.Add(groupBox4);
            panel5.Dock = DockStyle.Fill;
            panel5.Location = new Point(0, 0);
            panel5.Name = "panel5";
            panel5.Size = new Size(547, 320);
            panel5.TabIndex = 1;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(button1);
            groupBox4.Controls.Add(txtSearch);
            groupBox4.Controls.Add(btnSearch);
            groupBox4.Dock = DockStyle.Top;
            groupBox4.Location = new Point(0, 0);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(547, 66);
            groupBox4.TabIndex = 18;
            groupBox4.TabStop = false;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(19, 25);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(278, 23);
            txtSearch.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(330, 19);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(80, 25);
            btnSearch.TabIndex = 0;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // panel4
            // 
            panel4.Controls.Add(groupBox3);
            panel4.Dock = DockStyle.Bottom;
            panel4.Location = new Point(0, 320);
            panel4.Name = "panel4";
            panel4.Size = new Size(547, 113);
            panel4.TabIndex = 0;
            // 
            // panel6
            // 
            panel6.Controls.Add(label3);
            panel6.Dock = DockStyle.Top;
            panel6.Location = new Point(0, 0);
            panel6.Name = "panel6";
            panel6.Size = new Size(851, 45);
            panel6.TabIndex = 20;
            // 
            // label3
            // 
            label3.Dock = DockStyle.Fill;
            label3.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(0, 0);
            label3.Name = "label3";
            label3.Size = new Size(851, 45);
            label3.TabIndex = 0;
            label3.Text = "Thông tin học viên";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button1
            // 
            button1.Location = new Point(441, 19);
            button1.Name = "button1";
            button1.Size = new Size(86, 37);
            button1.TabIndex = 2;
            button1.Text = "Hiện tất cả";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // MemberForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(851, 498);
            Controls.Add(panel1);
            Controls.Add(panel6);
            ForeColor = Color.Black;
            Name = "MemberForm";
            Text = "MemberForm";
            Load += MemberForm_Load;
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMember).EndInit();
            panel2.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox3.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel5.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            panel4.ResumeLayout(false);
            panel6.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox2;
        private DataGridView dgvMember;
        private Panel panel2;
        private GroupBox groupBox1;
        private TextBox txtId;
        private Label label2;
        private Label label6;
        private TextBox txtName;
        private Label label7;
        private TextBox txtPhone;
        private Label label8;
        private Label label1;
        private TextBox txtDoB;
        private GroupBox groupBox3;
        private Button btnClear;
        private Button deleteMember;
        private Button updateMember;
        private Button addMember;
        private Panel panel1;
        private Panel panel3;
        private Panel panel5;
        private Panel panel4;
        private Panel panel6;
        private Label label3;
        private GroupBox groupBox4;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button button1;
    }
}