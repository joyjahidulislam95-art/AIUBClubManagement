namespace AIUBClubManagement
{
    partial class frmApplyMembership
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
            lblclub = new Label();
            cmbclub = new ComboBox();
            btnapply = new Button();
            btnback = new Button();
            lblerror = new Label();
            SuspendLayout();
            // 
            // lblheading
            // 
            lblheading.BackColor = Color.DarkTurquoise;
            lblheading.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblheading.Location = new Point(-8, -3);
            lblheading.Name = "lblheading";
            lblheading.Size = new Size(872, 103);
            lblheading.TabIndex = 0;
            lblheading.Text = "Apply for Club Membership";
            lblheading.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblclub
            // 
            lblclub.AutoSize = true;
            lblclub.Location = new Point(202, 188);
            lblclub.Name = "lblclub";
            lblclub.Size = new Size(83, 20);
            lblclub.TabIndex = 1;
            lblclub.Text = "Select Club";
            // 
            // cmbclub
            // 
            cmbclub.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbclub.FormattingEnabled = true;
            cmbclub.Location = new Point(322, 185);
            cmbclub.Name = "cmbclub";
            cmbclub.Size = new Size(299, 28);
            cmbclub.TabIndex = 2;
            // 
            // btnapply
            // 
            btnapply.BackColor = SystemColors.ActiveCaption;
            btnapply.Location = new Point(337, 280);
            btnapply.Name = "btnapply";
            btnapply.Size = new Size(167, 33);
            btnapply.TabIndex = 3;
            btnapply.Text = "Submit Application";
            btnapply.UseVisualStyleBackColor = false;
            btnapply.Click += btnapply_Click;
            // 
            // btnback
            // 
            btnback.BackColor = SystemColors.ActiveCaption;
            btnback.Location = new Point(47, 439);
            btnback.Name = "btnback";
            btnback.Size = new Size(100, 35);
            btnback.TabIndex = 4;
            btnback.Text = "Back";
            btnback.UseVisualStyleBackColor = false;
            btnback.Click += btnback_Click;
            // 
            // lblerror
            // 
            lblerror.AutoSize = true;
            lblerror.ForeColor = Color.Red;
            lblerror.Location = new Point(370, 206);
            lblerror.Name = "lblerror";
            lblerror.Size = new Size(0, 20);
            lblerror.TabIndex = 5;
            // 
            // frmApplyMembership
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkCyan;
            ClientSize = new Size(864, 506);
            Controls.Add(lblerror);
            Controls.Add(btnback);
            Controls.Add(btnapply);
            Controls.Add(cmbclub);
            Controls.Add(lblclub);
            Controls.Add(lblheading);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmApplyMembership";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Apply for Club Membership";
            Load += frmApplyMembership_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblheading;
        private Label lblclub;
        private ComboBox cmbclub;
        private Button btnapply;
        private Button btnback;
        private Label lblerror;
    }
}