namespace AIUBClubManagement
{
    partial class frmAvailableClubs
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
            dgvclubs = new DataGridView();
            btnback = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvclubs).BeginInit();
            SuspendLayout();
            // 
            // lblheading
            // 
            lblheading.AutoSize = true;
            lblheading.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblheading.Location = new Point(304, 25);
            lblheading.Name = "lblheading";
            lblheading.Size = new Size(234, 41);
            lblheading.TabIndex = 0;
            lblheading.Text = "Available Clubs";
            // 
            // dgvclubs
            // 
            dgvclubs.AllowUserToAddRows = false;
            dgvclubs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvclubs.BackgroundColor = Color.MediumTurquoise;
            dgvclubs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvclubs.Location = new Point(40, 100);
            dgvclubs.Name = "dgvclubs";
            dgvclubs.ReadOnly = true;
            dgvclubs.RowHeadersWidth = 51;
            dgvclubs.Size = new Size(790, 330);
            dgvclubs.TabIndex = 1;
            // 
            // btnback
            // 
            btnback.BackColor = SystemColors.ActiveCaption;
            btnback.Location = new Point(40, 450);
            btnback.Name = "btnback";
            btnback.Size = new Size(100, 35);
            btnback.TabIndex = 2;
            btnback.Text = "Back";
            btnback.UseVisualStyleBackColor = false;
            btnback.Click += btnback_Click;
            // 
            // frmAvailableClubs
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkCyan;
            ClientSize = new Size(864, 506);
            Controls.Add(btnback);
            Controls.Add(dgvclubs);
            Controls.Add(lblheading);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmAvailableClubs";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Available Clubs";
            ((System.ComponentModel.ISupportInitialize)dgvclubs).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblheading;
        private DataGridView dgvclubs;
        private Button btnback;
    }
}