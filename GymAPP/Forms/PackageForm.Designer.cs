namespace GymAPP.Forms
{
    partial class PackageForm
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
            txtPkgName = new TextBox();
            txtDuration = new TextBox();
            txtPrice = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            dgvPackages = new DataGridView();
            groupBox1 = new GroupBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtId = new TextBox();
            panel1 = new Panel();
            panel4 = new Panel();
            groupBox2 = new GroupBox();
            groupBox3 = new GroupBox();
            button1 = new Button();
            txtSearch = new TextBox();
            btnSearch = new Button();
            panel3 = new Panel();
            panel2 = new Panel();
            label5 = new Label();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPackages).BeginInit();
            groupBox1.SuspendLayout();
            panel1.SuspendLayout();
            panel4.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // txtPkgName
            // 
            txtPkgName.Location = new Point(110, 123);
            txtPkgName.Name = "txtPkgName";
            txtPkgName.Size = new Size(106, 23);
            txtPkgName.TabIndex = 0;
            // 
            // txtDuration
            // 
            txtDuration.Location = new Point(110, 172);
            txtDuration.Name = "txtDuration";
            txtDuration.Size = new Size(106, 23);
            txtDuration.TabIndex = 1;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(110, 220);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(106, 23);
            txtPrice.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(137, 306);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(96, 29);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Thêm gói tập";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(12, 362);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(84, 29);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "Sửa gói tập";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(12, 306);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(84, 29);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Xóa gói tập";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(48, 259);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(84, 29);
            btnClear.TabIndex = 6;
            btnClear.Text = "Làm mới";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // dgvPackages
            // 
            dgvPackages.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPackages.BackgroundColor = SystemColors.ControlLight;
            dgvPackages.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPackages.Dock = DockStyle.Fill;
            dgvPackages.Location = new Point(3, 19);
            dgvPackages.Name = "dgvPackages";
            dgvPackages.RowTemplate.Height = 25;
            dgvPackages.Size = new Size(543, 304);
            dgvPackages.TabIndex = 7;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(btnClear);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(btnDelete);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(btnUpdate);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(btnAdd);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtId);
            groupBox1.Controls.Add(txtPkgName);
            groupBox1.Controls.Add(txtDuration);
            groupBox1.Controls.Add(txtPrice);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(251, 403);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin gói tập";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(22, 228);
            label4.Name = "label4";
            label4.Size = new Size(24, 15);
            label4.TabIndex = 13;
            label4.Text = "Giá";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(22, 175);
            label3.Name = "label3";
            label3.Size = new Size(56, 15);
            label3.TabIndex = 12;
            label3.Text = "Thời gian";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 126);
            label2.Name = "label2";
            label2.Size = new Size(69, 15);
            label2.TabIndex = 11;
            label2.Text = "Loại gói tập";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 76);
            label1.Name = "label1";
            label1.Size = new Size(64, 15);
            label1.TabIndex = 10;
            label1.Text = "Mã gói tập";
            // 
            // txtId
            // 
            txtId.Location = new Point(110, 73);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(106, 23);
            txtId.TabIndex = 9;
            // 
            // panel1
            // 
            panel1.Controls.Add(panel4);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 450);
            panel1.TabIndex = 10;
            // 
            // panel4
            // 
            panel4.Controls.Add(groupBox2);
            panel4.Controls.Add(groupBox3);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(251, 47);
            panel4.Name = "panel4";
            panel4.Size = new Size(549, 403);
            panel4.TabIndex = 11;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvPackages);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(0, 77);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(549, 326);
            groupBox2.TabIndex = 8;
            groupBox2.TabStop = false;
            groupBox2.Text = "Các gói tập hiện có";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(button1);
            groupBox3.Controls.Add(txtSearch);
            groupBox3.Controls.Add(btnSearch);
            groupBox3.Dock = DockStyle.Top;
            groupBox3.Location = new Point(0, 0);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(549, 77);
            groupBox3.TabIndex = 9;
            groupBox3.TabStop = false;
            // 
            // button1
            // 
            button1.Location = new Point(442, 20);
            button1.Name = "button1";
            button1.Size = new Size(86, 37);
            button1.TabIndex = 5;
            button1.Text = "Hiện tất cả";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(20, 26);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(278, 23);
            txtSearch.TabIndex = 4;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(331, 20);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(80, 25);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // panel3
            // 
            panel3.Controls.Add(groupBox1);
            panel3.Dock = DockStyle.Left;
            panel3.Location = new Point(0, 47);
            panel3.Name = "panel3";
            panel3.Size = new Size(251, 403);
            panel3.TabIndex = 10;
            // 
            // panel2
            // 
            panel2.Controls.Add(label5);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(800, 47);
            panel2.TabIndex = 9;
            // 
            // label5
            // 
            label5.Dock = DockStyle.Fill;
            label5.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(0, 0);
            label5.Name = "label5";
            label5.Size = new Size(800, 47);
            label5.TabIndex = 1;
            label5.Text = "Thông tin gói tập";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Franklin Gothic Demi Cond", 21.75F, FontStyle.Regular, GraphicsUnit.Point);
            label6.ForeColor = SystemColors.MenuHighlight;
            label6.Location = new Point(15, 20);
            label6.Name = "label6";
            label6.Size = new Size(201, 37);
            label6.TabIndex = 14;
            label6.Text = "FITNESS CENTER";
            // 
            // PackageForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "PackageForm";
            Text = "PackageForm";
            Load += PackageForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPackages).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel1.ResumeLayout(false);
            panel4.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            panel3.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtPkgName;
        private TextBox txtDuration;
        private TextBox txtPrice;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private DataGridView dgvPackages;
        private GroupBox groupBox1;
        private TextBox txtId;
        private Panel panel1;
        private Panel panel3;
        private Panel panel2;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Panel panel4;
        private GroupBox groupBox2;
        private Label label5;
        private GroupBox groupBox3;
        private Button button1;
        private TextBox txtSearch;
        private Button btnSearch;
        private Label label6;
    }
}