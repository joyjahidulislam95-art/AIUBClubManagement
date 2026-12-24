namespace AIUBClubManagement
{
    partial class frmWithdrawMembership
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
            dgvwithdraw = new DataGridView();
            btnwithdraw = new Button();
            btnback = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvwithdraw).BeginInit();
            SuspendLayout();
            // 
            // lblheading
            // 
            lblheading.BackColor = Color.DarkTurquoise;
            lblheading.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblheading.Location = new Point(-6, 0);
            lblheading.Name = "lblheading";
            lblheading.Size = new Size(878, 85);
            lblheading.TabIndex = 0;
            lblheading.Text = "Withdraw Membership Application";
            lblheading.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dgvwithdraw
            // 
            dgvwithdraw.AllowUserToAddRows = false;
            dgvwithdraw.AllowUserToDeleteRows = false;
            dgvwithdraw.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvwithdraw.BackgroundColor = Color.Teal;
            dgvwithdraw.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvwithdraw.Location = new Point(59, 114);
            dgvwithdraw.MultiSelect = false;
            dgvwithdraw.Name = "dgvwithdraw";
            dgvwithdraw.ReadOnly = true;
            dgvwithdraw.RowHeadersVisible = false;
            dgvwithdraw.RowHeadersWidth = 51;
            dgvwithdraw.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvwithdraw.Size = new Size(737, 275);
            dgvwithdraw.TabIndex = 1;
            // 
            // btnwithdraw
            // 
            btnwithdraw.BackColor = SystemColors.ActiveCaption;
            btnwithdraw.Location = new Point(325, 419);
            btnwithdraw.Name = "btnwithdraw";
            btnwithdraw.Size = new Size(172, 29);
            btnwithdraw.TabIndex = 2;
            btnwithdraw.Text = "Withdraw Application";
            btnwithdraw.UseVisualStyleBackColor = false;
            btnwithdraw.Click += btnwithdraw_Click;
            // 
            // btnback
            // 
            btnback.BackColor = SystemColors.ActiveCaption;
            btnback.Location = new Point(59, 465);
            btnback.Name = "btnback";
            btnback.Size = new Size(94, 29);
            btnback.TabIndex = 3;
            btnback.Text = "Back";
            btnback.UseVisualStyleBackColor = false;
            btnback.Click += btnback_Click;
            // 
            // frmWithdrawMembership
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Teal;
            ClientSize = new Size(864, 506);
            Controls.Add(btnback);
            Controls.Add(btnwithdraw);
            Controls.Add(dgvwithdraw);
            Controls.Add(lblheading);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmWithdrawMembership";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Withdraw Membership";
            Load += frmWithdrawMembership_Load;
            ((System.ComponentModel.ISupportInitialize)dgvwithdraw).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblheading;
        private DataGridView dgvwithdraw;
        private Button btnwithdraw;
        private Button btnback;
    }
}