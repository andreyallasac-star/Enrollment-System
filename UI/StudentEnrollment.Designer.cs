namespace UI
{
    partial class StudentEnrollment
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
            panel1 = new Panel();
            btnPrintCOR = new Button();
            btnSearch = new Button();
            btnCancelEnrollment = new Button();
            label1 = new Label();
            label2 = new Label();
            txtStudentId = new TextBox();
            panelStudentDetails = new Panel();
            lblPaymentClearance = new Label();
            labelPaymentStatus = new Label();
            lblAssessmentStatus = new Label();
            labelAssessmentStatus = new Label();
            gbEnrollmentRequirements = new GroupBox();
            chkPSA = new CheckBox();
            chkConditional = new CheckBox();
            chkForm138 = new CheckBox();
            chkForm137 = new CheckBox();
            chkGoodMoral = new CheckBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            lblDetailsTitle = new Label();
            lblStudentId = new Label();
            lblStudentName = new Label();
            lblDateOfBirth = new Label();
            lblGender = new Label();
            lblGradeLevel = new Label();
            lblSection = new Label();
            btnClear = new Button();
            btnEnroll = new Button();
            panel1.SuspendLayout();
            panelStudentDetails.SuspendLayout();
            gbEnrollmentRequirements.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(btnPrintCOR);
            panel1.Controls.Add(btnSearch);
            panel1.Controls.Add(btnCancelEnrollment);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtStudentId);
            panel1.Controls.Add(panelStudentDetails);
            panel1.Controls.Add(btnClear);
            panel1.Controls.Add(btnEnroll);
            panel1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            panel1.Location = new Point(25, 25);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1584, 960);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // btnPrintCOR
            // 
            btnPrintCOR.BackColor = Color.Gainsboro;
            btnPrintCOR.FlatStyle = FlatStyle.Flat;
            btnPrintCOR.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrintCOR.ForeColor = Color.Black;
            btnPrintCOR.Location = new Point(35, 676);
            btnPrintCOR.Margin = new Padding(3, 4, 3, 4);
            btnPrintCOR.Name = "btnPrintCOR";
            btnPrintCOR.Size = new Size(294, 56);
            btnPrintCOR.TabIndex = 41;
            btnPrintCOR.Text = "Print Registration Form";
            btnPrintCOR.UseVisualStyleBackColor = false;
            btnPrintCOR.Click += btnPrintCOR_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.Gainsboro;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnSearch.ForeColor = Color.Black;
            btnSearch.Location = new Point(747, 141);
            btnSearch.Margin = new Padding(3, 4, 3, 4);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(154, 43);
            btnSearch.TabIndex = 25;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnCancelEnrollment
            // 
            btnCancelEnrollment.BackColor = Color.Maroon;
            btnCancelEnrollment.FlatStyle = FlatStyle.Flat;
            btnCancelEnrollment.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelEnrollment.ForeColor = Color.White;
            btnCancelEnrollment.Location = new Point(262, 767);
            btnCancelEnrollment.Margin = new Padding(3, 4, 3, 4);
            btnCancelEnrollment.Name = "btnCancelEnrollment";
            btnCancelEnrollment.Size = new Size(289, 67);
            btnCancelEnrollment.TabIndex = 40;
            btnCancelEnrollment.Text = "Cancel Enrollment";
            btnCancelEnrollment.UseVisualStyleBackColor = false;
            btnCancelEnrollment.Click += btnCancelEnrollment_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(30, 41, 59);
            label1.Location = new Point(35, 29);
            label1.Name = "label1";
            label1.Size = new Size(434, 50);
            label1.TabIndex = 0;
            label1.Text = "Enrollment Information";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(51, 65, 85);
            label2.Location = new Point(35, 104);
            label2.Name = "label2";
            label2.Size = new Size(208, 31);
            label2.TabIndex = 1;
            label2.Tag = "";
            label2.Text = "Student ID / Name:";
            // 
            // txtStudentId
            // 
            txtStudentId.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtStudentId.Location = new Point(35, 141);
            txtStudentId.Margin = new Padding(3, 4, 3, 4);
            txtStudentId.Name = "txtStudentId";
            txtStudentId.Size = new Size(866, 38);
            txtStudentId.TabIndex = 2;
            // 
            // panelStudentDetails
            // 
            panelStudentDetails.BackColor = Color.Gainsboro;
            panelStudentDetails.BorderStyle = BorderStyle.FixedSingle;
            panelStudentDetails.Controls.Add(lblPaymentClearance);
            panelStudentDetails.Controls.Add(labelPaymentStatus);
            panelStudentDetails.Controls.Add(lblAssessmentStatus);
            panelStudentDetails.Controls.Add(labelAssessmentStatus);
            panelStudentDetails.Controls.Add(gbEnrollmentRequirements);
            panelStudentDetails.Controls.Add(label3);
            panelStudentDetails.Controls.Add(label4);
            panelStudentDetails.Controls.Add(label5);
            panelStudentDetails.Controls.Add(label6);
            panelStudentDetails.Controls.Add(label7);
            panelStudentDetails.Controls.Add(label8);
            panelStudentDetails.Controls.Add(lblDetailsTitle);
            panelStudentDetails.Controls.Add(lblStudentId);
            panelStudentDetails.Controls.Add(lblStudentName);
            panelStudentDetails.Controls.Add(lblDateOfBirth);
            panelStudentDetails.Controls.Add(lblGender);
            panelStudentDetails.Controls.Add(lblGradeLevel);
            panelStudentDetails.Controls.Add(lblSection);
            panelStudentDetails.Location = new Point(35, 200);
            panelStudentDetails.Name = "panelStudentDetails";
            panelStudentDetails.Size = new Size(1488, 469);
            panelStudentDetails.TabIndex = 26;
            // 
            // lblPaymentClearance
            // 
            lblPaymentClearance.AutoSize = true;
            lblPaymentClearance.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPaymentClearance.ForeColor = Color.FromArgb(51, 65, 85);
            lblPaymentClearance.Location = new Point(628, 385);
            lblPaymentClearance.Name = "lblPaymentClearance";
            lblPaymentClearance.Size = new Size(41, 31);
            lblPaymentClearance.TabIndex = 23;
            lblPaymentClearance.Text = "---";
            // 
            // labelPaymentStatus
            // 
            labelPaymentStatus.AutoSize = true;
            labelPaymentStatus.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold);
            labelPaymentStatus.ForeColor = Color.FromArgb(51, 65, 85);
            labelPaymentStatus.Location = new Point(403, 380);
            labelPaymentStatus.Name = "labelPaymentStatus";
            labelPaymentStatus.Size = new Size(219, 38);
            labelPaymentStatus.TabIndex = 22;
            labelPaymentStatus.Text = "Payment Status:";
            // 
            // lblAssessmentStatus
            // 
            lblAssessmentStatus.AutoSize = true;
            lblAssessmentStatus.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAssessmentStatus.ForeColor = Color.FromArgb(51, 65, 85);
            lblAssessmentStatus.Location = new Point(628, 255);
            lblAssessmentStatus.Name = "lblAssessmentStatus";
            lblAssessmentStatus.Size = new Size(41, 31);
            lblAssessmentStatus.TabIndex = 21;
            lblAssessmentStatus.Text = "---";
            // 
            // labelAssessmentStatus
            // 
            labelAssessmentStatus.AutoSize = true;
            labelAssessmentStatus.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold);
            labelAssessmentStatus.ForeColor = Color.FromArgb(51, 65, 85);
            labelAssessmentStatus.Location = new Point(365, 250);
            labelAssessmentStatus.Name = "labelAssessmentStatus";
            labelAssessmentStatus.Size = new Size(257, 38);
            labelAssessmentStatus.TabIndex = 20;
            labelAssessmentStatus.Text = "Assessment Status:";
            // 
            // gbEnrollmentRequirements
            // 
            gbEnrollmentRequirements.BackColor = Color.Gainsboro;
            gbEnrollmentRequirements.Controls.Add(chkPSA);
            gbEnrollmentRequirements.Controls.Add(chkConditional);
            gbEnrollmentRequirements.Controls.Add(chkForm138);
            gbEnrollmentRequirements.Controls.Add(chkForm137);
            gbEnrollmentRequirements.Controls.Add(chkGoodMoral);
            gbEnrollmentRequirements.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            gbEnrollmentRequirements.Location = new Point(1019, 15);
            gbEnrollmentRequirements.Margin = new Padding(3, 4, 3, 4);
            gbEnrollmentRequirements.Name = "gbEnrollmentRequirements";
            gbEnrollmentRequirements.Padding = new Padding(3, 4, 3, 4);
            gbEnrollmentRequirements.Size = new Size(461, 403);
            gbEnrollmentRequirements.TabIndex = 19;
            gbEnrollmentRequirements.TabStop = false;
            gbEnrollmentRequirements.Text = "Enrollment Requirements";
            // 
            // chkPSA
            // 
            chkPSA.AutoSize = true;
            chkPSA.Location = new Point(7, 61);
            chkPSA.Margin = new Padding(3, 4, 3, 4);
            chkPSA.Name = "chkPSA";
            chkPSA.Size = new Size(269, 36);
            chkPSA.TabIndex = 14;
            chkPSA.Text = "PSA Birth Certificate";
            chkPSA.UseVisualStyleBackColor = true;
            // 
            // chkConditional
            // 
            chkConditional.AutoSize = true;
            chkConditional.Location = new Point(7, 293);
            chkConditional.Margin = new Padding(3, 4, 3, 4);
            chkConditional.Name = "chkConditional";
            chkConditional.Size = new Size(438, 36);
            chkConditional.TabIndex = 18;
            chkConditional.Text = "Allow Conditional (Docs To Follow)";
            chkConditional.UseVisualStyleBackColor = true;
            // 
            // chkForm138
            // 
            chkForm138.AutoSize = true;
            chkForm138.Location = new Point(7, 117);
            chkForm138.Margin = new Padding(3, 4, 3, 4);
            chkForm138.Name = "chkForm138";
            chkForm138.Size = new Size(307, 36);
            chkForm138.TabIndex = 15;
            chkForm138.Text = "Report Card (Form 138)";
            chkForm138.UseVisualStyleBackColor = true;
            // 
            // chkForm137
            // 
            chkForm137.AutoSize = true;
            chkForm137.Location = new Point(8, 235);
            chkForm137.Margin = new Padding(3, 4, 3, 4);
            chkForm137.Name = "chkForm137";
            chkForm137.Size = new Size(397, 36);
            chkForm137.TabIndex = 17;
            chkForm137.Text = "Form 137 / Transfer Credentials";
            chkForm137.UseVisualStyleBackColor = true;
            // 
            // chkGoodMoral
            // 
            chkGoodMoral.AutoSize = true;
            chkGoodMoral.Location = new Point(7, 179);
            chkGoodMoral.Margin = new Padding(3, 4, 3, 4);
            chkGoodMoral.Name = "chkGoodMoral";
            chkGoodMoral.Size = new Size(329, 36);
            chkGoodMoral.TabIndex = 16;
            chkGoodMoral.Text = "Certificate of Good Moral";
            chkGoodMoral.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(51, 65, 85);
            label3.Location = new Point(5, 63);
            label3.Name = "label3";
            label3.Size = new Size(166, 38);
            label3.TabIndex = 8;
            label3.Text = "Student ID: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(51, 65, 85);
            label4.Location = new Point(5, 147);
            label4.Name = "label4";
            label4.Size = new Size(152, 38);
            label4.TabIndex = 9;
            label4.Text = "Full Name:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(51, 65, 85);
            label5.Location = new Point(8, 303);
            label5.Name = "label5";
            label5.Size = new Size(196, 38);
            label5.TabIndex = 10;
            label5.Text = "Date of Birth: ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(51, 65, 85);
            label6.Location = new Point(5, 220);
            label6.Name = "label6";
            label6.Size = new Size(118, 38);
            label6.TabIndex = 11;
            label6.Text = "Gender:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold);
            label7.ForeColor = Color.FromArgb(51, 65, 85);
            label7.Location = new Point(520, 63);
            label7.Name = "label7";
            label7.Size = new Size(174, 38);
            label7.TabIndex = 12;
            label7.Text = "Grade Level:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold);
            label8.ForeColor = Color.FromArgb(51, 65, 85);
            label8.Location = new Point(569, 147);
            label8.Name = "label8";
            label8.Size = new Size(125, 38);
            label8.TabIndex = 13;
            label8.Text = "Section: ";
            // 
            // lblDetailsTitle
            // 
            lblDetailsTitle.AutoSize = true;
            lblDetailsTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDetailsTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblDetailsTitle.Location = new Point(5, 15);
            lblDetailsTitle.Name = "lblDetailsTitle";
            lblDetailsTitle.Size = new Size(158, 28);
            lblDetailsTitle.TabIndex = 0;
            lblDetailsTitle.Text = "Student Details";
            // 
            // lblStudentId
            // 
            lblStudentId.AutoSize = true;
            lblStudentId.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold);
            lblStudentId.ForeColor = Color.FromArgb(51, 65, 85);
            lblStudentId.Location = new Point(167, 63);
            lblStudentId.Name = "lblStudentId";
            lblStudentId.Size = new Size(50, 38);
            lblStudentId.TabIndex = 2;
            lblStudentId.Text = "---";
            // 
            // lblStudentName
            // 
            lblStudentName.AutoSize = true;
            lblStudentName.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold);
            lblStudentName.ForeColor = Color.FromArgb(51, 65, 85);
            lblStudentName.Location = new Point(154, 147);
            lblStudentName.Name = "lblStudentName";
            lblStudentName.Size = new Size(50, 38);
            lblStudentName.TabIndex = 3;
            lblStudentName.Text = "---";
            // 
            // lblDateOfBirth
            // 
            lblDateOfBirth.AutoSize = true;
            lblDateOfBirth.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold);
            lblDateOfBirth.ForeColor = Color.FromArgb(51, 65, 85);
            lblDateOfBirth.Location = new Point(199, 303);
            lblDateOfBirth.Name = "lblDateOfBirth";
            lblDateOfBirth.Size = new Size(50, 38);
            lblDateOfBirth.TabIndex = 4;
            lblDateOfBirth.Text = "---";
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold);
            lblGender.ForeColor = Color.FromArgb(51, 65, 85);
            lblGender.Location = new Point(129, 220);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(50, 38);
            lblGender.TabIndex = 5;
            lblGender.Text = "---";
            // 
            // lblGradeLevel
            // 
            lblGradeLevel.AutoSize = true;
            lblGradeLevel.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold);
            lblGradeLevel.ForeColor = Color.FromArgb(51, 65, 85);
            lblGradeLevel.Location = new Point(700, 63);
            lblGradeLevel.Name = "lblGradeLevel";
            lblGradeLevel.Size = new Size(50, 38);
            lblGradeLevel.TabIndex = 6;
            lblGradeLevel.Text = "---";
            // 
            // lblSection
            // 
            lblSection.AutoSize = true;
            lblSection.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold);
            lblSection.ForeColor = Color.FromArgb(51, 65, 85);
            lblSection.Location = new Point(700, 147);
            lblSection.Name = "lblSection";
            lblSection.Size = new Size(50, 38);
            lblSection.TabIndex = 7;
            lblSection.Text = "---";
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Gainsboro;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnClear.ForeColor = Color.Black;
            btnClear.Location = new Point(909, 141);
            btnClear.Margin = new Padding(3, 4, 3, 4);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(118, 43);
            btnClear.TabIndex = 23;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnEnroll
            // 
            btnEnroll.BackColor = Color.FromArgb(0, 102, 204);
            btnEnroll.FlatStyle = FlatStyle.Flat;
            btnEnroll.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEnroll.ForeColor = Color.White;
            btnEnroll.Location = new Point(35, 767);
            btnEnroll.Margin = new Padding(3, 4, 3, 4);
            btnEnroll.Name = "btnEnroll";
            btnEnroll.Size = new Size(205, 67);
            btnEnroll.TabIndex = 22;
            btnEnroll.Text = "ENROLL";
            btnEnroll.UseVisualStyleBackColor = false;
            btnEnroll.Click += btnEnroll_Click;
            // 
            // StudentEnrollment
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1600, 788);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 4, 3, 4);
            Name = "StudentEnrollment";
            Text = "School Enrollment System - Enroll Student";
            Load += StudentEnrollment_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelStudentDetails.ResumeLayout(false);
            panelStudentDetails.PerformLayout();
            gbEnrollmentRequirements.ResumeLayout(false);
            gbEnrollmentRequirements.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private TextBox txtStudentId;
        private Button btnSearch;
        private Panel panelStudentDetails;
        private Label lblDetailsTitle;
        private Label lblStudentId;
        private Label lblStudentName;
        private Label lblDateOfBirth;
        private Label lblGender;
        private Label lblGradeLevel;
        private Label lblSection;
        private Button btnClear;
        private Button btnEnroll;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label lblPhotoPlaceholder;
        private Label label10;
        private CheckBox chkPSA;
        private CheckBox chkConditional;
        private CheckBox chkForm137;
        private CheckBox chkGoodMoral;
        private CheckBox checkBox1;
        private Button btnCancelEnrollment;
        private CheckBox chkForm138;
        private GroupBox gbEnrollmentRequirements;
        private Label lblPaymentClearance;
        private Label labelPaymentStatus;
        private Label lblAssessmentStatus;
        private Label labelAssessmentStatus;
        private Button btnPrintCOR;
    }
}