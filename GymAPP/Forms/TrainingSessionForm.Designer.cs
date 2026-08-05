namespace GymAPP.Forms
{
    partial class TrainingSessionForm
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
            cboMember = new ComboBox();
            cboTrainer = new ComboBox();
            dtpSessionDate = new DateTimePicker();
            txtNote = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            cboFilterTrainer = new ComboBox();
            btnFilterTrainer = new Button();
            dtpFilterDate = new DateTimePicker();
            btnFilterDate = new Button();
            btnShowAll = new Button();
            txtSessionId = new TextBox();
            dgvSessions = new DataGridView();
            groupBox1 = new GroupBox();
            panel1 = new Panel();
            panel6 = new Panel();
            panel5 = new Panel();
            groupBox4 = new GroupBox();
            btnShow = new Button();
            label8 = new Label();
            label7 = new Label();
            panel4 = new Panel();
            groupBox2 = new GroupBox();
            info = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel3 = new Panel();
            groupBox3 = new GroupBox();
            panel2 = new Panel();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvSessions).BeginInit();
            groupBox1.SuspendLayout();
            panel1.SuspendLayout();
            panel6.SuspendLayout();
            panel5.SuspendLayout();
            groupBox4.SuspendLayout();
            panel4.SuspendLayout();
            groupBox2.SuspendLayout();
            panel3.SuspendLayout();
            groupBox3.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // cboMember
            // 
            cboMember.FormattingEnabled = true;
            cboMember.Location = new Point(113, 91);
            cboMember.Name = "cboMember";
            cboMember.Size = new Size(165, 23);
            cboMember.TabIndex = 1;
            cboMember.SelectedIndexChanged += cboMember_SelectedIndexChanged;
            // 
            // cboTrainer
            // 
            cboTrainer.FormattingEnabled = true;
            cboTrainer.Location = new Point(118, 192);
            cboTrainer.Name = "cboTrainer";
            cboTrainer.Size = new Size(165, 23);
            cboTrainer.TabIndex = 2;
            // 
            // dtpSessionDate
            // 
            dtpSessionDate.Format = DateTimePickerFormat.Custom;
            dtpSessionDate.Location = new Point(86, 251);
            dtpSessionDate.Name = "dtpSessionDate";
            dtpSessionDate.Size = new Size(161, 23);
            dtpSessionDate.TabIndex = 3;
            // 
            // txtNote
            // 
            txtNote.Location = new Point(86, 297);
            txtNote.Name = "txtNote";
            txtNote.Size = new Size(161, 23);
            txtNote.TabIndex = 4;
            txtNote.TextChanged += txtNote_TextChanged;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(15, 22);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 41);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(203, 20);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 41);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "Sửa";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(108, 20);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 41);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(113, 349);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 41);
            btnClear.TabIndex = 8;
            btnClear.Text = "Làm mới";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // cboFilterTrainer
            // 
            cboFilterTrainer.FormattingEnabled = true;
            cboFilterTrainer.Location = new Point(72, 24);
            cboFilterTrainer.Name = "cboFilterTrainer";
            cboFilterTrainer.Size = new Size(143, 23);
            cboFilterTrainer.TabIndex = 9;
            // 
            // btnFilterTrainer
            // 
            btnFilterTrainer.Location = new Point(95, 63);
            btnFilterTrainer.Name = "btnFilterTrainer";
            btnFilterTrainer.Size = new Size(100, 24);
            btnFilterTrainer.TabIndex = 10;
            btnFilterTrainer.Text = "Lọc theo HLV";
            btnFilterTrainer.UseVisualStyleBackColor = true;
            btnFilterTrainer.Click += btnFilterTrainer_Click;
            // 
            // dtpFilterDate
            // 
            dtpFilterDate.Location = new Point(293, 24);
            dtpFilterDate.Name = "dtpFilterDate";
            dtpFilterDate.Size = new Size(221, 23);
            dtpFilterDate.TabIndex = 11;
            // 
            // btnFilterDate
            // 
            btnFilterDate.Location = new Point(362, 63);
            btnFilterDate.Name = "btnFilterDate";
            btnFilterDate.Size = new Size(96, 24);
            btnFilterDate.TabIndex = 12;
            btnFilterDate.Text = "Lọc theo ngày";
            btnFilterDate.UseVisualStyleBackColor = true;
            btnFilterDate.Click += btnFilterDate_Click;
            // 
            // btnShowAll
            // 
            btnShowAll.Location = new Point(257, 126);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(89, 33);
            btnShowAll.TabIndex = 13;
            btnShowAll.Text = "Hiện tất cả";
            btnShowAll.UseVisualStyleBackColor = true;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // txtSessionId
            // 
            txtSessionId.Location = new Point(113, 40);
            txtSessionId.Name = "txtSessionId";
            txtSessionId.ReadOnly = true;
            txtSessionId.Size = new Size(59, 23);
            txtSessionId.TabIndex = 14;
            // 
            // dgvSessions
            // 
            dgvSessions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSessions.BackgroundColor = SystemColors.ControlLight;
            dgvSessions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSessions.Dock = DockStyle.Fill;
            dgvSessions.Location = new Point(3, 19);
            dgvSessions.Name = "dgvSessions";
            dgvSessions.RowTemplate.Height = 25;
            dgvSessions.Size = new Size(586, 254);
            dgvSessions.TabIndex = 0;
            dgvSessions.CellFormatting += dgvSessions_CellFormatting;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvSessions);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(592, 276);
            groupBox1.TabIndex = 15;
            groupBox1.TabStop = false;
            groupBox1.Text = "Theo dõi lịch tập";
            // 
            // panel1
            // 
            panel1.Controls.Add(panel6);
            panel1.Controls.Add(panel5);
            panel1.Controls.Add(panel4);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(912, 523);
            panel1.TabIndex = 16;
            // 
            // panel6
            // 
            panel6.Controls.Add(groupBox1);
            panel6.Dock = DockStyle.Fill;
            panel6.Location = new Point(320, 168);
            panel6.Name = "panel6";
            panel6.Size = new Size(592, 276);
            panel6.TabIndex = 23;
            // 
            // panel5
            // 
            panel5.Controls.Add(groupBox4);
            panel5.Dock = DockStyle.Top;
            panel5.Location = new Point(320, 48);
            panel5.Name = "panel5";
            panel5.Size = new Size(592, 120);
            panel5.TabIndex = 22;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(btnShow);
            groupBox4.Controls.Add(label8);
            groupBox4.Controls.Add(label7);
            groupBox4.Controls.Add(cboFilterTrainer);
            groupBox4.Controls.Add(btnShowAll);
            groupBox4.Controls.Add(btnFilterTrainer);
            groupBox4.Controls.Add(btnFilterDate);
            groupBox4.Controls.Add(dtpFilterDate);
            groupBox4.Dock = DockStyle.Fill;
            groupBox4.Location = new Point(0, 0);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(592, 120);
            groupBox4.TabIndex = 18;
            groupBox4.TabStop = false;
            groupBox4.Text = "Lựa chọn lọc";
            // 
            // btnShow
            // 
            btnShow.Location = new Point(487, 63);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(73, 40);
            btnShow.TabIndex = 8;
            btnShow.Text = "Hiện tất cả";
            btnShow.UseVisualStyleBackColor = true;
            btnShow.Click += btnShow_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(227, 30);
            label8.Name = "label8";
            label8.Size = new Size(65, 15);
            label8.TabIndex = 21;
            label8.Text = "Chọn ngày";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 27);
            label7.Name = "label7";
            label7.Size = new Size(60, 15);
            label7.TabIndex = 20;
            label7.Text = "Chọn HLV";
            // 
            // panel4
            // 
            panel4.Controls.Add(groupBox2);
            panel4.Dock = DockStyle.Left;
            panel4.Location = new Point(0, 48);
            panel4.Name = "panel4";
            panel4.Size = new Size(320, 396);
            panel4.TabIndex = 21;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(info);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(btnClear);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(txtSessionId);
            groupBox2.Controls.Add(cboTrainer);
            groupBox2.Controls.Add(dtpSessionDate);
            groupBox2.Controls.Add(txtNote);
            groupBox2.Controls.Add(cboMember);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(0, 0);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(320, 396);
            groupBox2.TabIndex = 16;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông tin chính";
            // 
            // info
            // 
            info.AutoSize = true;
            info.Location = new Point(108, 139);
            info.Name = "info";
            info.Size = new Size(102, 15);
            info.TabIndex = 20;
            info.Text = "hiển thị thông tin ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(20, 259);
            label6.Name = "label6";
            label6.Size = new Size(55, 15);
            label6.TabIndex = 19;
            label6.Text = "Ngày tập";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(16, 195);
            label5.Name = "label5";
            label5.Size = new Size(93, 15);
            label5.TabIndex = 18;
            label5.Text = "Huấn luyện viên";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(15, 91);
            label4.Name = "label4";
            label4.Size = new Size(51, 15);
            label4.TabIndex = 17;
            label4.Text = "Hội viên";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 297);
            label2.Name = "label2";
            label2.Size = new Size(48, 15);
            label2.TabIndex = 16;
            label2.Text = "Ghi chú";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(11, 40);
            label1.Name = "label1";
            label1.Size = new Size(66, 15);
            label1.TabIndex = 15;
            label1.Text = "Mã lịch tập";
            // 
            // panel3
            // 
            panel3.Controls.Add(groupBox3);
            panel3.Dock = DockStyle.Bottom;
            panel3.Location = new Point(0, 444);
            panel3.Name = "panel3";
            panel3.Size = new Size(912, 79);
            panel3.TabIndex = 20;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnAdd);
            groupBox3.Controls.Add(btnUpdate);
            groupBox3.Controls.Add(btnDelete);
            groupBox3.Dock = DockStyle.Fill;
            groupBox3.Location = new Point(0, 0);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(912, 79);
            groupBox3.TabIndex = 17;
            groupBox3.TabStop = false;
            groupBox3.Text = "Tác vụ";
            // 
            // panel2
            // 
            panel2.Controls.Add(label3);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(912, 48);
            panel2.TabIndex = 0;
            // 
            // label3
            // 
            label3.Dock = DockStyle.Fill;
            label3.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(0, 0);
            label3.Name = "label3";
            label3.Size = new Size(912, 48);
            label3.TabIndex = 1;
            label3.Text = "Theo dõi lịch tập cùng HLV";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            label3.Click += label3_Click;
            // 
            // TrainingSessionForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(912, 523);
            Controls.Add(panel1);
            Name = "TrainingSessionForm";
            Text = "TrainingSessionForm";
            Load += TrainingSessionForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSessions).EndInit();
            groupBox1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel5.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            panel4.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            panel3.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private ComboBox cboMember;
        private ComboBox cboTrainer;
        private DateTimePicker dtpSessionDate;
        private TextBox txtNote;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private ComboBox cboFilterTrainer;
        private Button btnFilterTrainer;
        private DateTimePicker dtpFilterDate;
        private Button btnFilterDate;
        private Button btnShowAll;
        private TextBox txtSessionId;
        private DataGridView dgvSessions;
        private GroupBox groupBox1;
        private Panel panel1;
        private Panel panel2;
        private Label label3;
        private GroupBox groupBox4;
        private GroupBox groupBox3;
        private GroupBox groupBox2;
        private Label label1;
        private Label label2;
        private Label label6;
        private Label label5;
        private Label label4;
        private Panel panel3;
        private Panel panel4;
        private Panel panel6;
        private Panel panel5;
        private Label label8;
        private Label label7;
        private Button btnShow;
        private Label info;
    }
}