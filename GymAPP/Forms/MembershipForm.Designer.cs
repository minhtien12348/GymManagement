namespace GymAPP.Forms
{
    partial class MembershipForm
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
            groupBox1 = new GroupBox();
            btnTransfer = new Button();
            label5 = new Label();
            button1 = new Button();
            lblPricePreview = new Label();
            lblEndDatePreview = new Label();
            label3 = new Label();
            cboPackage = new ComboBox();
            label2 = new Label();
            label1 = new Label();
            btnRegister = new Button();
            dtpStartDate = new DateTimePicker();
            cboMember = new ComboBox();
            dgvMemberships = new DataGridView();
            groupBox2 = new GroupBox();
            panel2 = new Panel();
            panel3 = new Panel();
            panel1 = new Panel();
            panel4 = new Panel();
            label4 = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMemberships).BeginInit();
            groupBox2.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel1.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnTransfer);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(lblPricePreview);
            groupBox1.Controls.Add(lblEndDatePreview);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(cboPackage);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(btnRegister);
            groupBox1.Controls.Add(dtpStartDate);
            groupBox1.Controls.Add(cboMember);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(348, 394);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Hãy đăng kí gói tập";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // btnTransfer
            // 
            btnTransfer.Location = new Point(236, 313);
            btnTransfer.Name = "btnTransfer";
            btnTransfer.Size = new Size(106, 50);
            btnTransfer.TabIndex = 12;
            btnTransfer.Text = "Chuyển nhượng thẻ";
            btnTransfer.UseVisualStyleBackColor = true;
            btnTransfer.Click += btnTransfer_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Franklin Gothic Demi Cond", 21.75F, FontStyle.Regular, GraphicsUnit.Point);
            label5.ForeColor = SystemColors.MenuHighlight;
            label5.Location = new Point(36, 29);
            label5.Name = "label5";
            label5.Size = new Size(201, 37);
            label5.TabIndex = 11;
            label5.Text = "FITNESS CENTER";
            // 
            // button1
            // 
            button1.Location = new Point(131, 313);
            button1.Name = "button1";
            button1.Size = new Size(85, 34);
            button1.TabIndex = 10;
            button1.Text = "Huỷ đăng ký";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // lblPricePreview
            // 
            lblPricePreview.AutoSize = true;
            lblPricePreview.Location = new Point(31, 265);
            lblPricePreview.Name = "lblPricePreview";
            lblPricePreview.Size = new Size(64, 15);
            lblPricePreview.TabIndex = 9;
            lblPricePreview.Text = "Giá gói tập";
            // 
            // lblEndDatePreview
            // 
            lblEndDatePreview.AutoSize = true;
            lblEndDatePreview.Location = new Point(165, 265);
            lblEndDatePreview.Name = "lblEndDatePreview";
            lblEndDatePreview.Size = new Size(116, 15);
            lblEndDatePreview.TabIndex = 8;
            lblEndDatePreview.Text = "ngày hết hạn gói tập";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 205);
            label3.Name = "label3";
            label3.Size = new Size(78, 15);
            label3.TabIndex = 7;
            label3.Text = "Ngày bắt đầu";
            // 
            // cboPackage
            // 
            cboPackage.FormattingEnabled = true;
            cboPackage.Location = new Point(113, 152);
            cboPackage.Name = "cboPackage";
            cboPackage.Size = new Size(199, 23);
            cboPackage.TabIndex = 6;
            cboPackage.SelectedIndexChanged += cboPackage_SelectedIndexChanged_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 155);
            label2.Name = "label2";
            label2.Size = new Size(45, 15);
            label2.TabIndex = 5;
            label2.Text = "Gói tập";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 99);
            label1.Name = "label1";
            label1.Size = new Size(65, 15);
            label1.TabIndex = 4;
            label1.Text = "Thành viên";
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(10, 313);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(85, 34);
            btnRegister.TabIndex = 3;
            btnRegister.Text = "Đăng kí";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // dtpStartDate
            // 
            dtpStartDate.Location = new Point(113, 205);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(199, 23);
            dtpStartDate.TabIndex = 2;
            // 
            // cboMember
            // 
            cboMember.FormattingEnabled = true;
            cboMember.Location = new Point(113, 96);
            cboMember.Name = "cboMember";
            cboMember.Size = new Size(152, 23);
            cboMember.TabIndex = 0;
            // 
            // dgvMemberships
            // 
            dgvMemberships.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMemberships.BackgroundColor = SystemColors.ButtonFace;
            dgvMemberships.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMemberships.Dock = DockStyle.Fill;
            dgvMemberships.Location = new Point(3, 19);
            dgvMemberships.Name = "dgvMemberships";
            dgvMemberships.RowTemplate.Height = 25;
            dgvMemberships.Size = new Size(527, 372);
            dgvMemberships.TabIndex = 1;
            dgvMemberships.CellContentClick += dgvMemberships_CellContentClick;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvMemberships);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(0, 0);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(533, 394);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách đăng kí gói tập";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(panel3);
            panel2.Controls.Add(panel1);
            panel2.Controls.Add(panel4);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(881, 450);
            panel2.TabIndex = 4;
            // 
            // panel3
            // 
            panel3.Controls.Add(groupBox2);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(348, 56);
            panel3.Name = "panel3";
            panel3.Size = new Size(533, 394);
            panel3.TabIndex = 5;
            // 
            // panel1
            // 
            panel1.Controls.Add(groupBox1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 56);
            panel1.Name = "panel1";
            panel1.Size = new Size(348, 394);
            panel1.TabIndex = 4;
            // 
            // panel4
            // 
            panel4.Controls.Add(label4);
            panel4.Dock = DockStyle.Top;
            panel4.Location = new Point(0, 0);
            panel4.Name = "panel4";
            panel4.Size = new Size(881, 56);
            panel4.TabIndex = 1;
            // 
            // label4
            // 
            label4.Dock = DockStyle.Fill;
            label4.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(0, 0);
            label4.Name = "label4";
            label4.Size = new Size(881, 56);
            label4.TabIndex = 1;
            label4.Text = "Thông tin đăng kí gói tập";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // MembershipForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(881, 450);
            Controls.Add(panel2);
            Name = "MembershipForm";
            Text = "MembershipForm";
            Load += MembershipForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMemberships).EndInit();
            groupBox2.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel4.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label2;
        private Label label1;
        private Button btnRegister;
        private DateTimePicker dtpStartDate;
        private ComboBox cboMember;
        private DataGridView dgvMemberships;
        private ComboBox cboPackage;
        private Label label3;
        private GroupBox groupBox2;
        private Panel panel2;
        private Panel panel4;
        private Label label4;
        private Panel panel1;
        private Panel panel3;
        private Label lblEndDatePreview;
        private Label lblPricePreview;
        private Button button1;
        private Label label5;
        private Button btnTransfer;
    }
}