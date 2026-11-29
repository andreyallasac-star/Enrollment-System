namespace UI
{
    partial class AssessmentForm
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
            label6 = new Label();
            panel2 = new Panel();
            gbSection = new GroupBox();
            btnEncodeGrades = new Button();
            lblPrereqStatus = new Label();
            label2 = new Label();
            lblSectionCapacity = new Label();
            cmbSchoolYear = new ComboBox();
            cmbGradeLevel = new ComboBox();
            cmbSection = new ComboBox();
            lableSection = new Label();
            labelSchoolYear = new Label();
            labelGradeLevel = new Label();
            gbFinance = new GroupBox();
            lblInstallmentSummary = new Label();
            cmbPaymentPlan = new ComboBox();
            labelPaymentPlan = new Label();
            txtOtherFee = new TextBox();
            lblTuitionFee = new Label();
            lblOtherFee = new Label();
            txtTuitionFee = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            lblDiscount = new Label();
            cmbDiscount = new ComboBox();
            labelDiscountAmount = new Label();
            lblDate = new Label();
            lblDiscountAmount = new Label();
            lblTotalAssessment = new Label();
            labelTotalAssessment = new Label();
            gbStudentInfo = new GroupBox();
            lblStudent = new Label();
            labelgrade = new Label();
            labelsection = new Label();
            labelstatus = new Label();
            lblStudentName = new Label();
            lblGrade = new Label();
            lblSection = new Label();
            lblStudentType = new Label();
            lblStatus = new Label();
            LabelStudentType = new Label();
            btnSearch = new Button();
            txtStudentId = new TextBox();
            btnSave = new Button();
            btnCompute = new Button();
            lblStudentId = new Label();
            lstFailedSubjects = new ListBox();
            panel2.SuspendLayout();
            gbSection.SuspendLayout();
            gbFinance.SuspendLayout();
            gbStudentInfo.SuspendLayout();
            SuspendLayout();
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(25, 22);
            label6.Name = "label6";
            label6.Size = new Size(318, 45);
            label6.TabIndex = 0;
            label6.Text = "Student Assessment";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(gbSection);
            panel2.Controls.Add(gbFinance);
            panel2.Controls.Add(gbStudentInfo);
            panel2.Controls.Add(btnSearch);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(txtStudentId);
            panel2.Controls.Add(btnSave);
            panel2.Controls.Add(btnCompute);
            panel2.Controls.Add(lblStudentId);
            panel2.Dock = DockStyle.Fill;
            panel2.ForeColor = Color.White;
            panel2.Location = new Point(0, 0);
            panel2.Margin = new Padding(3, 2, 3, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(1386, 737);
            panel2.TabIndex = 1;
            panel2.Paint += panel2_Paint;
            // 
            // gbSection
            // 
            gbSection.BackColor = Color.Gainsboro;
            gbSection.Controls.Add(lstFailedSubjects);
            gbSection.Controls.Add(btnEncodeGrades);
            gbSection.Controls.Add(lblPrereqStatus);
            gbSection.Controls.Add(label2);
            gbSection.Controls.Add(lblSectionCapacity);
            gbSection.Controls.Add(cmbSchoolYear);
            gbSection.Controls.Add(cmbGradeLevel);
            gbSection.Controls.Add(cmbSection);
            gbSection.Controls.Add(lableSection);
            gbSection.Controls.Add(labelSchoolYear);
            gbSection.Controls.Add(labelGradeLevel);
            gbSection.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbSection.Location = new Point(993, 140);
            gbSection.Name = "gbSection";
            gbSection.Size = new Size(400, 530);
            gbSection.TabIndex = 42;
            gbSection.TabStop = false;
            gbSection.Text = "Section";
            // 
            // btnEncodeGrades
            // 
            btnEncodeGrades.BackColor = Color.Gainsboro;
            btnEncodeGrades.FlatStyle = FlatStyle.Flat;
            btnEncodeGrades.Font = new Font("Segoe UI", 17.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEncodeGrades.ForeColor = Color.Black;
            btnEncodeGrades.Location = new Point(198, 481);
            btnEncodeGrades.Margin = new Padding(3, 2, 3, 2);
            btnEncodeGrades.Name = "btnEncodeGrades";
            btnEncodeGrades.Size = new Size(183, 44);
            btnEncodeGrades.TabIndex = 43;
            btnEncodeGrades.Text = "Encode Grades";
            btnEncodeGrades.UseVisualStyleBackColor = false;
            btnEncodeGrades.Click += btnEncodeGrades_Click;
            // 
            // lblPrereqStatus
            // 
            lblPrereqStatus.AutoSize = true;
            lblPrereqStatus.BackColor = Color.Transparent;
            lblPrereqStatus.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPrereqStatus.ForeColor = Color.Black;
            lblPrereqStatus.Location = new Point(19, 397);
            lblPrereqStatus.Name = "lblPrereqStatus";
            lblPrereqStatus.Size = new Size(180, 30);
            lblPrereqStatus.TabIndex = 45;
            lblPrereqStatus.Text = "Prerequisites: ---";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(19, 229);
            label2.Name = "label2";
            label2.Size = new Size(303, 30);
            label2.TabIndex = 44;
            label2.Text = "Academic / Subject Standing:";
            // 
            // lblSectionCapacity
            // 
            lblSectionCapacity.AutoSize = true;
            lblSectionCapacity.BackColor = Color.Transparent;
            lblSectionCapacity.Font = new Font("Segoe UI Semibold", 12.2F, FontStyle.Bold);
            lblSectionCapacity.ForeColor = Color.Black;
            lblSectionCapacity.Location = new Point(155, 157);
            lblSectionCapacity.Name = "lblSectionCapacity";
            lblSectionCapacity.Size = new Size(106, 23);
            lblSectionCapacity.TabIndex = 40;
            lblSectionCapacity.Text = "Capacity: ---";
            // 
            // cmbSchoolYear
            // 
            cmbSchoolYear.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSchoolYear.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbSchoolYear.FormattingEnabled = true;
            cmbSchoolYear.Location = new Point(155, 42);
            cmbSchoolYear.Margin = new Padding(3, 2, 3, 2);
            cmbSchoolYear.Name = "cmbSchoolYear";
            cmbSchoolYear.Size = new Size(226, 36);
            cmbSchoolYear.TabIndex = 34;
            // 
            // cmbGradeLevel
            // 
            cmbGradeLevel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGradeLevel.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbGradeLevel.FormattingEnabled = true;
            cmbGradeLevel.Location = new Point(155, 109);
            cmbGradeLevel.Margin = new Padding(3, 2, 3, 2);
            cmbGradeLevel.Name = "cmbGradeLevel";
            cmbGradeLevel.Size = new Size(226, 36);
            cmbGradeLevel.TabIndex = 35;
            // 
            // cmbSection
            // 
            cmbSection.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSection.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbSection.FormattingEnabled = true;
            cmbSection.Location = new Point(155, 182);
            cmbSection.Margin = new Padding(3, 2, 3, 2);
            cmbSection.Name = "cmbSection";
            cmbSection.Size = new Size(226, 36);
            cmbSection.TabIndex = 36;
            // 
            // lableSection
            // 
            lableSection.AutoSize = true;
            lableSection.BackColor = Color.Transparent;
            lableSection.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lableSection.ForeColor = Color.Black;
            lableSection.Location = new Point(19, 184);
            lableSection.Name = "lableSection";
            lableSection.Size = new Size(92, 30);
            lableSection.TabIndex = 39;
            lableSection.Text = "Section:";
            // 
            // labelSchoolYear
            // 
            labelSchoolYear.AutoSize = true;
            labelSchoolYear.BackColor = Color.Transparent;
            labelSchoolYear.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSchoolYear.ForeColor = Color.Black;
            labelSchoolYear.Location = new Point(19, 44);
            labelSchoolYear.Name = "labelSchoolYear";
            labelSchoolYear.Size = new Size(134, 30);
            labelSchoolYear.TabIndex = 37;
            labelSchoolYear.Text = "School Year:";
            // 
            // labelGradeLevel
            // 
            labelGradeLevel.AutoSize = true;
            labelGradeLevel.BackColor = Color.Transparent;
            labelGradeLevel.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelGradeLevel.ForeColor = Color.Black;
            labelGradeLevel.Location = new Point(19, 109);
            labelGradeLevel.Name = "labelGradeLevel";
            labelGradeLevel.Size = new Size(135, 30);
            labelGradeLevel.TabIndex = 38;
            labelGradeLevel.Text = "Grade Level:";
            // 
            // gbFinance
            // 
            gbFinance.BackColor = Color.Gainsboro;
            gbFinance.Controls.Add(lblInstallmentSummary);
            gbFinance.Controls.Add(cmbPaymentPlan);
            gbFinance.Controls.Add(labelPaymentPlan);
            gbFinance.Controls.Add(txtOtherFee);
            gbFinance.Controls.Add(lblTuitionFee);
            gbFinance.Controls.Add(lblOtherFee);
            gbFinance.Controls.Add(txtTuitionFee);
            gbFinance.Controls.Add(dateTimePicker1);
            gbFinance.Controls.Add(lblDiscount);
            gbFinance.Controls.Add(cmbDiscount);
            gbFinance.Controls.Add(labelDiscountAmount);
            gbFinance.Controls.Add(lblDate);
            gbFinance.Controls.Add(lblDiscountAmount);
            gbFinance.Controls.Add(lblTotalAssessment);
            gbFinance.Controls.Add(labelTotalAssessment);
            gbFinance.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbFinance.Location = new Point(525, 140);
            gbFinance.Name = "gbFinance";
            gbFinance.Size = new Size(462, 530);
            gbFinance.TabIndex = 41;
            gbFinance.TabStop = false;
            gbFinance.Text = "Financial Information";
            // 
            // lblInstallmentSummary
            // 
            lblInstallmentSummary.AutoSize = true;
            lblInstallmentSummary.BackColor = Color.Transparent;
            lblInstallmentSummary.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblInstallmentSummary.ForeColor = Color.Black;
            lblInstallmentSummary.Location = new Point(6, 240);
            lblInstallmentSummary.Name = "lblInstallmentSummary";
            lblInstallmentSummary.Size = new Size(40, 30);
            lblInstallmentSummary.TabIndex = 35;
            lblInstallmentSummary.Text = "---";
            // 
            // cmbPaymentPlan
            // 
            cmbPaymentPlan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaymentPlan.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbPaymentPlan.FormattingEnabled = true;
            cmbPaymentPlan.Location = new Point(164, 184);
            cmbPaymentPlan.Margin = new Padding(3, 2, 3, 2);
            cmbPaymentPlan.Name = "cmbPaymentPlan";
            cmbPaymentPlan.Size = new Size(245, 36);
            cmbPaymentPlan.TabIndex = 33;
            // 
            // labelPaymentPlan
            // 
            labelPaymentPlan.AutoSize = true;
            labelPaymentPlan.BackColor = Color.Transparent;
            labelPaymentPlan.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelPaymentPlan.ForeColor = Color.Black;
            labelPaymentPlan.Location = new Point(6, 188);
            labelPaymentPlan.Name = "labelPaymentPlan";
            labelPaymentPlan.Size = new Size(153, 30);
            labelPaymentPlan.TabIndex = 32;
            labelPaymentPlan.Text = "Payment Plan:";
            // 
            // txtOtherFee
            // 
            txtOtherFee.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtOtherFee.Location = new Point(164, 87);
            txtOtherFee.Margin = new Padding(3, 2, 3, 2);
            txtOtherFee.Name = "txtOtherFee";
            txtOtherFee.ReadOnly = true;
            txtOtherFee.Size = new Size(245, 36);
            txtOtherFee.TabIndex = 15;
            txtOtherFee.TextAlign = HorizontalAlignment.Right;
            // 
            // lblTuitionFee
            // 
            lblTuitionFee.AutoSize = true;
            lblTuitionFee.BackColor = Color.Transparent;
            lblTuitionFee.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTuitionFee.ForeColor = Color.Black;
            lblTuitionFee.Location = new Point(6, 44);
            lblTuitionFee.Name = "lblTuitionFee";
            lblTuitionFee.Size = new Size(128, 30);
            lblTuitionFee.TabIndex = 5;
            lblTuitionFee.Text = "Tuition Fee:";
            // 
            // lblOtherFee
            // 
            lblOtherFee.AutoSize = true;
            lblOtherFee.BackColor = Color.Transparent;
            lblOtherFee.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOtherFee.ForeColor = Color.Black;
            lblOtherFee.Location = new Point(6, 90);
            lblOtherFee.Name = "lblOtherFee";
            lblOtherFee.Size = new Size(109, 30);
            lblOtherFee.TabIndex = 7;
            lblOtherFee.Text = "Misc. Fee:";
            // 
            // txtTuitionFee
            // 
            txtTuitionFee.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTuitionFee.Location = new Point(164, 41);
            txtTuitionFee.Margin = new Padding(3, 2, 3, 2);
            txtTuitionFee.Name = "txtTuitionFee";
            txtTuitionFee.ReadOnly = true;
            txtTuitionFee.Size = new Size(245, 36);
            txtTuitionFee.TabIndex = 13;
            txtTuitionFee.TextAlign = HorizontalAlignment.Right;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePicker1.Location = new Point(77, 369);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(353, 36);
            dateTimePicker1.TabIndex = 23;
            // 
            // lblDiscount
            // 
            lblDiscount.AutoSize = true;
            lblDiscount.BackColor = Color.Transparent;
            lblDiscount.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDiscount.ForeColor = Color.Black;
            lblDiscount.Location = new Point(6, 136);
            lblDiscount.Name = "lblDiscount";
            lblDiscount.Size = new Size(106, 30);
            lblDiscount.TabIndex = 28;
            lblDiscount.Text = "Discount:";
            // 
            // cmbDiscount
            // 
            cmbDiscount.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDiscount.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbDiscount.FormattingEnabled = true;
            cmbDiscount.Location = new Point(164, 134);
            cmbDiscount.Margin = new Padding(3, 2, 3, 2);
            cmbDiscount.Name = "cmbDiscount";
            cmbDiscount.Size = new Size(245, 36);
            cmbDiscount.TabIndex = 29;
            // 
            // labelDiscountAmount
            // 
            labelDiscountAmount.AutoSize = true;
            labelDiscountAmount.BackColor = Color.Transparent;
            labelDiscountAmount.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelDiscountAmount.ForeColor = Color.Black;
            labelDiscountAmount.Location = new Point(6, 286);
            labelDiscountAmount.Name = "labelDiscountAmount";
            labelDiscountAmount.Size = new Size(193, 30);
            labelDiscountAmount.TabIndex = 30;
            labelDiscountAmount.Text = "Discount Amount:";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.BackColor = Color.Transparent;
            lblDate.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDate.ForeColor = Color.Black;
            lblDate.Location = new Point(6, 369);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(65, 30);
            lblDate.TabIndex = 8;
            lblDate.Text = "Date:";
            // 
            // lblDiscountAmount
            // 
            lblDiscountAmount.BackColor = Color.Transparent;
            lblDiscountAmount.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDiscountAmount.ForeColor = Color.Black;
            lblDiscountAmount.Location = new Point(219, 285);
            lblDiscountAmount.Name = "lblDiscountAmount";
            lblDiscountAmount.Size = new Size(190, 30);
            lblDiscountAmount.TabIndex = 31;
            lblDiscountAmount.Text = "---";
            lblDiscountAmount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTotalAssessment
            // 
            lblTotalAssessment.BackColor = Color.Transparent;
            lblTotalAssessment.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalAssessment.ForeColor = Color.Black;
            lblTotalAssessment.Location = new Point(219, 326);
            lblTotalAssessment.Name = "lblTotalAssessment";
            lblTotalAssessment.Size = new Size(190, 30);
            lblTotalAssessment.TabIndex = 27;
            lblTotalAssessment.Text = "---";
            lblTotalAssessment.TextAlign = ContentAlignment.MiddleRight;
            // 
            // labelTotalAssessment
            // 
            labelTotalAssessment.AutoSize = true;
            labelTotalAssessment.BackColor = Color.Transparent;
            labelTotalAssessment.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTotalAssessment.ForeColor = Color.Black;
            labelTotalAssessment.Location = new Point(6, 327);
            labelTotalAssessment.Name = "labelTotalAssessment";
            labelTotalAssessment.Size = new Size(187, 30);
            labelTotalAssessment.TabIndex = 9;
            labelTotalAssessment.Text = "Total Assessment:";
            // 
            // gbStudentInfo
            // 
            gbStudentInfo.BackColor = Color.Gainsboro;
            gbStudentInfo.Controls.Add(lblStudent);
            gbStudentInfo.Controls.Add(labelgrade);
            gbStudentInfo.Controls.Add(labelsection);
            gbStudentInfo.Controls.Add(labelstatus);
            gbStudentInfo.Controls.Add(lblStudentName);
            gbStudentInfo.Controls.Add(lblGrade);
            gbStudentInfo.Controls.Add(lblSection);
            gbStudentInfo.Controls.Add(lblStudentType);
            gbStudentInfo.Controls.Add(lblStatus);
            gbStudentInfo.Controls.Add(LabelStudentType);
            gbStudentInfo.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbStudentInfo.Location = new Point(25, 140);
            gbStudentInfo.Name = "gbStudentInfo";
            gbStudentInfo.Size = new Size(494, 530);
            gbStudentInfo.TabIndex = 40;
            gbStudentInfo.TabStop = false;
            gbStudentInfo.Text = "Student Information";
            // 
            // lblStudent
            // 
            lblStudent.AutoSize = true;
            lblStudent.BackColor = Color.Transparent;
            lblStudent.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStudent.ForeColor = Color.Black;
            lblStudent.Location = new Point(22, 44);
            lblStudent.Name = "lblStudent";
            lblStudent.Size = new Size(161, 30);
            lblStudent.TabIndex = 1;
            lblStudent.Text = "Student Name:";
            // 
            // labelgrade
            // 
            labelgrade.AutoSize = true;
            labelgrade.BackColor = Color.Transparent;
            labelgrade.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelgrade.ForeColor = Color.Black;
            labelgrade.Location = new Point(22, 90);
            labelgrade.Name = "labelgrade";
            labelgrade.Size = new Size(77, 30);
            labelgrade.TabIndex = 2;
            labelgrade.Text = "Grade:";
            // 
            // labelsection
            // 
            labelsection.AutoSize = true;
            labelsection.BackColor = Color.Transparent;
            labelsection.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelsection.ForeColor = Color.Black;
            labelsection.Location = new Point(22, 142);
            labelsection.Name = "labelsection";
            labelsection.Size = new Size(92, 30);
            labelsection.TabIndex = 3;
            labelsection.Text = "Section:";
            // 
            // labelstatus
            // 
            labelstatus.AutoSize = true;
            labelstatus.BackColor = Color.Transparent;
            labelstatus.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelstatus.ForeColor = Color.Black;
            labelstatus.Location = new Point(22, 193);
            labelstatus.Name = "labelstatus";
            labelstatus.Size = new Size(78, 30);
            labelstatus.TabIndex = 4;
            labelstatus.Text = "Status:";
            // 
            // lblStudentName
            // 
            lblStudentName.AutoSize = true;
            lblStudentName.BackColor = Color.Transparent;
            lblStudentName.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStudentName.ForeColor = Color.Black;
            lblStudentName.Location = new Point(192, 44);
            lblStudentName.Name = "lblStudentName";
            lblStudentName.Size = new Size(40, 30);
            lblStudentName.TabIndex = 17;
            lblStudentName.Text = "---";
            // 
            // lblGrade
            // 
            lblGrade.AutoSize = true;
            lblGrade.BackColor = Color.Transparent;
            lblGrade.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGrade.ForeColor = Color.Black;
            lblGrade.Location = new Point(115, 90);
            lblGrade.Name = "lblGrade";
            lblGrade.Size = new Size(40, 30);
            lblGrade.TabIndex = 18;
            lblGrade.Text = "---";
            // 
            // lblSection
            // 
            lblSection.AutoSize = true;
            lblSection.BackColor = Color.Transparent;
            lblSection.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSection.ForeColor = Color.Black;
            lblSection.Location = new Point(120, 142);
            lblSection.Name = "lblSection";
            lblSection.Size = new Size(40, 30);
            lblSection.TabIndex = 19;
            lblSection.Text = "---";
            // 
            // lblStudentType
            // 
            lblStudentType.AutoSize = true;
            lblStudentType.BackColor = Color.Transparent;
            lblStudentType.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStudentType.ForeColor = Color.Black;
            lblStudentType.Location = new Point(192, 240);
            lblStudentType.Name = "lblStudentType";
            lblStudentType.Size = new Size(40, 30);
            lblStudentType.TabIndex = 33;
            lblStudentType.Text = "---";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.BackColor = Color.Transparent;
            lblStatus.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatus.ForeColor = Color.Black;
            lblStatus.Location = new Point(106, 193);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(40, 30);
            lblStatus.TabIndex = 20;
            lblStatus.Text = "---";
            // 
            // LabelStudentType
            // 
            LabelStudentType.AutoSize = true;
            LabelStudentType.BackColor = Color.Transparent;
            LabelStudentType.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LabelStudentType.ForeColor = Color.Black;
            LabelStudentType.Location = new Point(22, 240);
            LabelStudentType.Name = "LabelStudentType";
            LabelStudentType.Size = new Size(149, 30);
            LabelStudentType.TabIndex = 32;
            LabelStudentType.Text = "Student Type:";
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.Gainsboro;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 17.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = Color.Black;
            btnSearch.Location = new Point(673, 84);
            btnSearch.Margin = new Padding(3, 2, 3, 2);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(99, 36);
            btnSearch.TabIndex = 26;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtStudentId
            // 
            txtStudentId.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtStudentId.Location = new Point(155, 84);
            txtStudentId.Margin = new Padding(3, 2, 3, 2);
            txtStudentId.Name = "txtStudentId";
            txtStudentId.Size = new Size(617, 36);
            txtStudentId.TabIndex = 12;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Green;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(228, 681);
            btnSave.Margin = new Padding(3, 2, 3, 2);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(133, 45);
            btnSave.TabIndex = 11;
            btnSave.Text = "SAVE";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCompute
            // 
            btnCompute.BackColor = Color.Red;
            btnCompute.FlatStyle = FlatStyle.Flat;
            btnCompute.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCompute.ForeColor = Color.White;
            btnCompute.Location = new Point(23, 681);
            btnCompute.Margin = new Padding(3, 2, 3, 2);
            btnCompute.Name = "btnCompute";
            btnCompute.Size = new Size(162, 45);
            btnCompute.TabIndex = 10;
            btnCompute.Text = "COMPUTE";
            btnCompute.UseVisualStyleBackColor = false;
            btnCompute.Click += btnCompute_Click;
            // 
            // lblStudentId
            // 
            lblStudentId.AutoSize = true;
            lblStudentId.BackColor = Color.Transparent;
            lblStudentId.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStudentId.ForeColor = Color.Black;
            lblStudentId.Location = new Point(25, 84);
            lblStudentId.Name = "lblStudentId";
            lblStudentId.Size = new Size(124, 30);
            lblStudentId.TabIndex = 0;
            lblStudentId.Text = "Student ID:";
            // 
            // lstFailedSubjects
            // 
            lstFailedSubjects.FormattingEnabled = true;
            lstFailedSubjects.Location = new Point(19, 262);
            lstFailedSubjects.Name = "lstFailedSubjects";
            lstFailedSubjects.Size = new Size(362, 132);
            lstFailedSubjects.TabIndex = 46;
            // 
            // AssessmentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(1386, 737);
            Controls.Add(panel2);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 2, 3, 2);
            Name = "AssessmentForm";
            Text = "AssessmentForm";
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            gbSection.ResumeLayout(false);
            gbSection.PerformLayout();
            gbFinance.ResumeLayout(false);
            gbFinance.PerformLayout();
            gbStudentInfo.ResumeLayout(false);
            gbStudentInfo.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel2;
        private Label lblStudentId;
        private Label labelstatus;
        private Label labelsection;
        private Label labelgrade;
        private Label lblStudent;
        private Label lblOtherFee;
        private Label lblTuitionFee;
        private Button btnCompute;
        private Label labelTotalAssessment;
        private Label lblDate;
        private Button btnSave;
        private TextBox txtOtherFee;
        private TextBox txtTuitionFee;
        private TextBox txtStudentId;
        private Label label6;
        private Label lblStatus;
        private Label lblSection;
        private Label lblGrade;
        private Label lblStudentName;
        private DateTimePicker dateTimePicker1;
        private Button btnSearch;
        private Label lblTotalAssessment;
        private ComboBox cmbDiscount;
        private Label lblDiscount;
        private Label lblDiscountAmount;
        private Label labelDiscountAmount;
        private Label lblStudentType;
        private Label LabelStudentType;
        private ComboBox cmbSchoolYear;
        private GroupBox gbStudentInfo;
        private Label lableSection;
        private Label labelGradeLevel;
        private Label labelSchoolYear;
        private ComboBox cmbSection;
        private ComboBox cmbGradeLevel;
        private GroupBox gbSection;
        private GroupBox gbFinance;
        private Label lblSectionCapacity;
        private Label label2;
        private Label lblPrereqStatus;
        private Label lblInstallmentSummary;
        private ComboBox cmbPaymentPlan;
        private Label labelPaymentPlan;
        private Button btnEncodeGrades;
        private ListBox lstFailedSubjects;
    }
}