namespace GymAPP.Forms
{
    partial class StatsForm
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
            label1 = new Label();
            lblActive = new Label();
            dgvActiveMembers = new DataGridView();
            panel1 = new Panel();
            panel3 = new Panel();
            groupBox1 = new GroupBox();
            panel2 = new Panel();
            label3 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvActiveMembers).BeginInit();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            groupBox1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(126, 85);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 0;
            // 
            // lblActive
            // 
            lblActive.AutoSize = true;
            lblActive.Location = new Point(141, 69);
            lblActive.Name = "lblActive";
            lblActive.Size = new Size(97, 15);
            lblActive.TabIndex = 1;
            lblActive.Text = "Hiển thị hội viên ";
            // 
            // dgvActiveMembers
            // 
            dgvActiveMembers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvActiveMembers.BackgroundColor = SystemColors.ControlLight;
            dgvActiveMembers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvActiveMembers.Dock = DockStyle.Fill;
            dgvActiveMembers.Location = new Point(3, 19);
            dgvActiveMembers.Name = "dgvActiveMembers";
            dgvActiveMembers.RowTemplate.Height = 25;
            dgvActiveMembers.Size = new Size(723, 313);
            dgvActiveMembers.TabIndex = 2;
            // 
            // panel1
            // 
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(879, 522);
            panel1.TabIndex = 3;
            // 
            // panel3
            // 
            panel3.Controls.Add(label2);
            panel3.Controls.Add(lblActive);
            panel3.Controls.Add(groupBox1);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(0, 54);
            panel3.Name = "panel3";
            panel3.Size = new Size(879, 468);
            panel3.TabIndex = 4;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvActiveMembers);
            groupBox1.Location = new Point(99, 108);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(729, 335);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Danh sách hội viên đang hoạt động";
            // 
            // panel2
            // 
            panel2.Controls.Add(label3);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(879, 54);
            panel2.TabIndex = 2;
            // 
            // label3
            // 
            label3.Dock = DockStyle.Fill;
            label3.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(0, 0);
            label3.Name = "label3";
            label3.Size = new Size(879, 54);
            label3.TabIndex = 1;
            label3.Text = "Hội viên đang hoạt động";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Franklin Gothic Demi Cond", 21.75F, FontStyle.Regular, GraphicsUnit.Point);
            label2.ForeColor = SystemColors.MenuHighlight;
            label2.Location = new Point(12, 15);
            label2.Name = "label2";
            label2.Size = new Size(201, 37);
            label2.TabIndex = 4;
            label2.Text = "FITNESS CENTER";
            // 
            // StatsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(879, 522);
            Controls.Add(label1);
            Controls.Add(panel1);
            Name = "StatsForm";
            Text = "StatsForm";
            Load += StatsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvActiveMembers).EndInit();
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            groupBox1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblActive;
        private DataGridView dgvActiveMembers;
        private Panel panel1;
        private Panel panel2;
        private GroupBox groupBox1;
        private Label label3;
        private Panel panel3;
        private Label label2;
    }
}