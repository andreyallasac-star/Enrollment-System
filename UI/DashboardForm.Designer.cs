namespace UI
{
    partial class DashboardForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DashboardForm));
            label1 = new Label();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            btnStudentInfoReport = new Button();
            btnPaymentHistoryReceipts = new Button();
            btnPaymentCashiering = new Button();
            btnAssessment = new Button();
            btnStudentEnrollment = new Button();
            btnSectionManagement = new Button();
            btnStudentManagement = new Button();
            btnUserAccount = new Button();
            btnSearch = new Button();
            btnDashboard = new Button();
            btnLogout = new Button();
            label6 = new Label();
            lblWelcome = new Label();
            panel3 = new Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 35F, FontStyle.Bold);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(99, 17);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(474, 62);
            label1.TabIndex = 0;
            label1.Text = "ANIC HIGH SCHOOL";
            // 
            // panel1
            // 
            panel1.BackColor = Color.RoyalBlue;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(btnLogout);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(lblWelcome);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(-2, -3);
            panel1.Margin = new Padding(2, 3, 2, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(1543, 1200);
            panel1.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(14, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(80, 74);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.RoyalBlue;
            panel2.Controls.Add(btnStudentInfoReport);
            panel2.Controls.Add(btnPaymentHistoryReceipts);
            panel2.Controls.Add(btnPaymentCashiering);
            panel2.Controls.Add(btnAssessment);
            panel2.Controls.Add(btnStudentEnrollment);
            panel2.Controls.Add(btnSectionManagement);
            panel2.Controls.Add(btnStudentManagement);
            panel2.Controls.Add(btnUserAccount);
            panel2.Controls.Add(btnSearch);
            panel2.Controls.Add(btnDashboard);
            panel2.Location = new Point(2, 72);
            panel2.Margin = new Padding(2, 3, 2, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(289, 950);
            panel2.TabIndex = 2;
            // 
            // btnStudentInfoReport
            // 
            btnStudentInfoReport.BackColor = Color.RoyalBlue;
            btnStudentInfoReport.FlatStyle = FlatStyle.Flat;
            btnStudentInfoReport.Font = new Font("Segoe UI Semibold", 13.2000008F, FontStyle.Bold);
            btnStudentInfoReport.ForeColor = Color.Black;
            btnStudentInfoReport.Location = new Point(11, 652);
            btnStudentInfoReport.Margin = new Padding(2, 3, 2, 3);
            btnStudentInfoReport.Name = "btnStudentInfoReport";
            btnStudentInfoReport.Size = new Size(263, 54);
            btnStudentInfoReport.TabIndex = 11;
            btnStudentInfoReport.Text = "Student Information Report";
            btnStudentInfoReport.UseVisualStyleBackColor = false;
            btnStudentInfoReport.Click += btnStudentInfoReport_Click;
            // 
            // btnPaymentHistoryReceipts
            // 
            btnPaymentHistoryReceipts.BackColor = Color.RoyalBlue;
            btnPaymentHistoryReceipts.FlatStyle = FlatStyle.Flat;
            btnPaymentHistoryReceipts.Font = new Font("Segoe UI Semibold", 13.2000008F, FontStyle.Bold);
            btnPaymentHistoryReceipts.ForeColor = Color.Black;
            btnPaymentHistoryReceipts.Location = new Point(11, 445);
            btnPaymentHistoryReceipts.Margin = new Padding(2, 3, 2, 3);
            btnPaymentHistoryReceipts.Name = "btnPaymentHistoryReceipts";
            btnPaymentHistoryReceipts.Size = new Size(263, 54);
            btnPaymentHistoryReceipts.TabIndex = 10;
            btnPaymentHistoryReceipts.Text = "Payment History/ Receipts";
            btnPaymentHistoryReceipts.UseVisualStyleBackColor = false;
            btnPaymentHistoryReceipts.Click += btnPaymentHistoryReceipts_Click;
            // 
            // btnPaymentCashiering
            // 
            btnPaymentCashiering.BackColor = Color.RoyalBlue;
            btnPaymentCashiering.FlatStyle = FlatStyle.Flat;
            btnPaymentCashiering.Font = new Font("Segoe UI Semibold", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPaymentCashiering.ForeColor = Color.Black;
            btnPaymentCashiering.Location = new Point(11, 374);
            btnPaymentCashiering.Margin = new Padding(2, 3, 2, 3);
            btnPaymentCashiering.Name = "btnPaymentCashiering";
            btnPaymentCashiering.Size = new Size(263, 54);
            btnPaymentCashiering.TabIndex = 9;
            btnPaymentCashiering.Text = "Payment/Cashiering";
            btnPaymentCashiering.UseVisualStyleBackColor = false;
            btnPaymentCashiering.Click += btnPaymentCashiering_Click;
            // 
            // btnAssessment
            // 
            btnAssessment.BackColor = Color.RoyalBlue;
            btnAssessment.FlatStyle = FlatStyle.Flat;
            btnAssessment.Font = new Font("Segoe UI Semibold", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAssessment.ForeColor = Color.Black;
            btnAssessment.Location = new Point(11, 304);
            btnAssessment.Margin = new Padding(2, 3, 2, 3);
            btnAssessment.Name = "btnAssessment";
            btnAssessment.Size = new Size(263, 54);
            btnAssessment.TabIndex = 6;
            btnAssessment.Text = "Student Assessment";
            btnAssessment.UseVisualStyleBackColor = false;
            btnAssessment.Click += btnAssessment_Click;
            // 
            // btnStudentEnrollment
            // 
            btnStudentEnrollment.BackColor = Color.RoyalBlue;
            btnStudentEnrollment.FlatStyle = FlatStyle.Flat;
            btnStudentEnrollment.Font = new Font("Segoe UI Semibold", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStudentEnrollment.ForeColor = Color.Black;
            btnStudentEnrollment.Location = new Point(11, 515);
            btnStudentEnrollment.Margin = new Padding(2, 3, 2, 3);
            btnStudentEnrollment.Name = "btnStudentEnrollment";
            btnStudentEnrollment.Size = new Size(263, 54);
            btnStudentEnrollment.TabIndex = 7;
            btnStudentEnrollment.Text = "Student Enrollment";
            btnStudentEnrollment.UseVisualStyleBackColor = false;
            btnStudentEnrollment.Click += btnStudentEnrollment_Click;
            // 
            // btnSectionManagement
            // 
            btnSectionManagement.BackColor = Color.RoyalBlue;
            btnSectionManagement.FlatStyle = FlatStyle.Flat;
            btnSectionManagement.Font = new Font("Segoe UI Semibold", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSectionManagement.ForeColor = Color.Black;
            btnSectionManagement.Location = new Point(11, 90);
            btnSectionManagement.Margin = new Padding(2, 3, 2, 3);
            btnSectionManagement.Name = "btnSectionManagement";
            btnSectionManagement.Size = new Size(263, 54);
            btnSectionManagement.TabIndex = 6;
            btnSectionManagement.Text = "Section Management";
            btnSectionManagement.UseVisualStyleBackColor = false;
            btnSectionManagement.Click += btnSectionManagement_Click;
            // 
            // btnStudentManagement
            // 
            btnStudentManagement.BackColor = Color.RoyalBlue;
            btnStudentManagement.FlatStyle = FlatStyle.Flat;
            btnStudentManagement.Font = new Font("Segoe UI Semibold", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStudentManagement.ForeColor = Color.Black;
            btnStudentManagement.Location = new Point(11, 162);
            btnStudentManagement.Margin = new Padding(2, 3, 2, 3);
            btnStudentManagement.Name = "btnStudentManagement";
            btnStudentManagement.Size = new Size(263, 54);
            btnStudentManagement.TabIndex = 5;
            btnStudentManagement.Text = "Student Management";
            btnStudentManagement.UseVisualStyleBackColor = false;
            btnStudentManagement.Click += btnStudentManagement_Click;
            // 
            // btnUserAccount
            // 
            btnUserAccount.BackColor = Color.RoyalBlue;
            btnUserAccount.FlatStyle = FlatStyle.Flat;
            btnUserAccount.Font = new Font("Segoe UI Semibold", 13.2000008F, FontStyle.Bold);
            btnUserAccount.ForeColor = Color.Black;
            btnUserAccount.Location = new Point(11, 234);
            btnUserAccount.Margin = new Padding(2, 3, 2, 3);
            btnUserAccount.Name = "btnUserAccount";
            btnUserAccount.Size = new Size(263, 54);
            btnUserAccount.TabIndex = 5;
            btnUserAccount.Text = "User Account Management";
            btnUserAccount.UseVisualStyleBackColor = false;
            btnUserAccount.Click += btnUserAccount_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.RoyalBlue;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI Semibold", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = Color.Black;
            btnSearch.Location = new Point(11, 584);
            btnSearch.Margin = new Padding(2, 3, 2, 3);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(263, 54);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Student Account Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.RoyalBlue;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI Semibold", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDashboard.ForeColor = Color.Black;
            btnDashboard.Location = new Point(11, 19);
            btnDashboard.Margin = new Padding(2, 3, 2, 3);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(263, 54);
            btnDashboard.TabIndex = 3;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.DeepSkyBlue;
            btnLogout.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(1398, 14);
            btnLogout.Margin = new Padding(2, 3, 2, 3);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(123, 46);
            btnLogout.TabIndex = 4;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.DeepSkyBlue;
            label6.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.Control;
            label6.Location = new Point(1582, 10);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(45, 45);
            label6.TabIndex = 4;
            label6.Text = " │";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.BackColor = Color.RoyalBlue;
            lblWelcome.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.Black;
            lblWelcome.Location = new Point(908, 27);
            lblWelcome.Margin = new Padding(2, 0, 2, 0);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(176, 37);
            lblWelcome.TabIndex = 4;
            lblWelcome.Text = "Welcome ---";
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel3.AutoScroll = true;
            panel3.AutoSize = true;
            panel3.BackColor = Color.White;
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Location = new Point(284, 88);
            panel3.Margin = new Padding(2, 3, 2, 3);
            panel3.Name = "panel3";
            panel3.Size = new Size(1608, 1182);
            panel3.TabIndex = 3;
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1326, 788);
            Controls.Add(panel3);
            Controls.Add(panel1);
            ForeColor = SystemColors.ControlLightLight;
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(2, 3, 2, 3);
            MaximizeBox = false;
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DashboardForm";
            WindowState = FormWindowState.Maximized;
            Load += DashboardForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private Label label6;
        private Panel panel2;
        private Button btnDashboard;
        private Button btnStudentEnrollment;
        private Button btnSectionManagement;
        private Button btnStudentManagement;
        private Button btnUserAccount;
        private Button btnSearch;
        private Button btnStudentInfoReport;
        private Button btnPaymentHistoryReceipts;
        private Button btnPaymentCashiering;
        private Button btnAssessment;
        private Button btnLogout;
        private Panel panel3;
        private Label lblWelcome;
        private PictureBox pictureBox1;
    }
}