namespace GymAPP.Forms
{
    partial class RevenueForm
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
            dtFrom = new DateTimePicker();
            dtTo = new DateTimePicker();
            btnView = new Button();
            dgvRevenue = new DataGridView();
            lblTotal = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvRevenue).BeginInit();
            SuspendLayout();
            // 
            // dtFrom
            // 
            dtFrom.Location = new Point(93, 54);
            dtFrom.Name = "dtFrom";
            dtFrom.Size = new Size(194, 23);
            dtFrom.TabIndex = 0;
            // 
            // dtTo
            // 
            dtTo.Location = new Point(395, 50);
            dtTo.Name = "dtTo";
            dtTo.Size = new Size(206, 23);
            dtTo.TabIndex = 1;
            // 
            // btnView
            // 
            btnView.Location = new Point(42, 127);
            btnView.Name = "btnView";
            btnView.Size = new Size(78, 38);
            btnView.TabIndex = 2;
            btnView.Text = "Xem";
            btnView.UseVisualStyleBackColor = true;
            btnView.Click += btnView_Click;
            // 
            // dgvRevenue
            // 
            dgvRevenue.BackgroundColor = SystemColors.ControlLight;
            dgvRevenue.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRevenue.Location = new Point(290, 136);
            dgvRevenue.Name = "dgvRevenue";
            dgvRevenue.RowTemplate.Height = 25;
            dgvRevenue.Size = new Size(483, 285);
            dgvRevenue.TabIndex = 3;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(203, 99);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(34, 15);
            lblTotal.TabIndex = 4;
            lblTotal.Text = "Tổng";
            // 
            // RevenueForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(800, 450);
            Controls.Add(lblTotal);
            Controls.Add(dgvRevenue);
            Controls.Add(btnView);
            Controls.Add(dtTo);
            Controls.Add(dtFrom);
            Name = "RevenueForm";
            Text = "RevenueForm";
            Load += RevenueForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRevenue).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dtFrom;
        private DateTimePicker dtTo;
        private Button btnView;
        private DataGridView dgvRevenue;
        private Label lblTotal;
    }
}