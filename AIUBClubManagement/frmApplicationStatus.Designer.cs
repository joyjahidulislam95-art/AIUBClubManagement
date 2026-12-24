namespace AIUBClubManagement
{
    partial class frmApplicationStatus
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
            lblheading = new Label();
            dgvstatus = new DataGridView();
            btnback = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvstatus).BeginInit();
            SuspendLayout();
            // 
            // lblheading
            // 
            lblheading.AutoSize = true;
            lblheading.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblheading.Location = new Point(280, 35);
            lblheading.Name = "lblheading";
            lblheading.Size = new Size(330, 41);
            lblheading.TabIndex = 0;
            lblheading.Text = "My Application Status";
            // 
            // dgvstatus
            // 
            dgvstatus.AllowUserToAddRows = false;
            dgvstatus.AllowUserToDeleteRows = false;
            dgvstatus.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvstatus.BackgroundColor = Color.MediumTurquoise;
            dgvstatus.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvstatus.Location = new Point(40, 110);
            dgvstatus.MultiSelect = false;
            dgvstatus.Name = "dgvstatus";
            dgvstatus.ReadOnly = true;
            dgvstatus.RowHeadersVisible = false;
            dgvstatus.RowHeadersWidth = 51;
            dgvstatus.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvstatus.Size = new Size(790, 330);
            dgvstatus.TabIndex = 1;
            // 
            // btnback
            // 
            btnback.BackColor = SystemColors.ActiveCaption;
            btnback.Location = new Point(40, 465);
            btnback.Name = "btnback";
            btnback.Size = new Size(100, 35);
            btnback.TabIndex = 2;
            btnback.Text = "Back";
            btnback.UseVisualStyleBackColor = false;
            btnback.Click += btnback_Click;
            // 
            // frmApplicationStatus
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkCyan;
            ClientSize = new Size(864, 506);
            Controls.Add(btnback);
            Controls.Add(dgvstatus);
            Controls.Add(lblheading);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmApplicationStatus";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Application Status";
            Load += frmApplicationStatus_Load;
            ((System.ComponentModel.ISupportInitialize)dgvstatus).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblheading;
        private DataGridView dgvstatus;
        private Button btnback;
    }
}