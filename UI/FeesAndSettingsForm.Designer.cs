namespace UI
{
    partial class FeesAndSettingsForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            gbCurrentSchoolYear = new GroupBox();
            btnSaveEnrollmentFee = new Button();
            txtEnrollmentFee = new TextBox();
            lblEnrollmentFee = new Label();
            btnSaveSchoolYear = new Button();
            labelCurrentSchoolYear = new Label();
            txtCurrentSchoolYear = new TextBox();
            gbTuitionMiscFees = new GroupBox();
            labelMiscFee = new Label();
            labelTuition = new Label();
            labelFeeSY = new Label();
            labelGradeCompleted = new Label();
            btnSaveFee = new Button();
            txtMiscFee = new TextBox();
            txtTuition = new TextBox();
            txtFeeSchoolYear = new TextBox();
            cmbGradeCompleted = new ComboBox();
            gbDiscounts = new GroupBox();
            labelDiscountPercent = new Label();
            labelDiscountName = new Label();
            btnSaveDiscount = new Button();
            chkDiscountActive = new CheckBox();
            txtDiscountPercent = new TextBox();
            txtDiscountName = new TextBox();
            dgvFees = new DataGridView();
            colFeeId = new DataGridViewTextBoxColumn();
            colGrade = new DataGridViewTextBoxColumn();
            colSY = new DataGridViewTextBoxColumn();
            colTuition = new DataGridViewTextBoxColumn();
            colMisc = new DataGridViewTextBoxColumn();
            dgvDiscounts = new DataGridView();
            colDiscId = new DataGridViewTextBoxColumn();
            colDiscName = new DataGridViewTextBoxColumn();
            colDiscPercent = new DataGridViewTextBoxColumn();
            colDiscActive = new DataGridViewTextBoxColumn();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnBack = new Button();
            gbCurrentSchoolYear.SuspendLayout();
            gbTuitionMiscFees.SuspendLayout();
            gbDiscounts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFees).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDiscounts).BeginInit();
            SuspendLayout();
            // 
            // gbCurrentSchoolYear
            // 
            gbCurrentSchoolYear.BackColor = Color.Gainsboro;
            gbCurrentSchoolYear.Controls.Add(btnSaveEnrollmentFee);
            gbCurrentSchoolYear.Controls.Add(txtEnrollmentFee);
            gbCurrentSchoolYear.Controls.Add(lblEnrollmentFee);
            gbCurrentSchoolYear.Controls.Add(btnSaveSchoolYear);
            gbCurrentSchoolYear.Controls.Add(labelCurrentSchoolYear);
            gbCurrentSchoolYear.Controls.Add(txtCurrentSchoolYear);
            gbCurrentSchoolYear.FlatStyle = FlatStyle.Flat;
            gbCurrentSchoolYear.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbCurrentSchoolYear.Location = new Point(14, 87);
            gbCurrentSchoolYear.Margin = new Padding(3, 4, 3, 4);
            gbCurrentSchoolYear.Name = "gbCurrentSchoolYear";
            gbCurrentSchoolYear.Padding = new Padding(3, 4, 3, 4);
            gbCurrentSchoolYear.Size = new Size(458, 349);
            gbCurrentSchoolYear.TabIndex = 0;
            gbCurrentSchoolYear.TabStop = false;
            gbCurrentSchoolYear.Text = "School Year / Enrollment Fee";
            // 
            // btnSaveEnrollmentFee
            // 
            btnSaveEnrollmentFee.BackColor = Color.Gainsboro;
            btnSaveEnrollmentFee.FlatStyle = FlatStyle.Flat;
            btnSaveEnrollmentFee.Font = new Font("Segoe UI", 13F);
            btnSaveEnrollmentFee.ForeColor = Color.Black;
            btnSaveEnrollmentFee.Location = new Point(229, 241);
            btnSaveEnrollmentFee.Margin = new Padding(3, 4, 3, 4);
            btnSaveEnrollmentFee.Name = "btnSaveEnrollmentFee";
            btnSaveEnrollmentFee.Size = new Size(171, 45);
            btnSaveEnrollmentFee.TabIndex = 47;
            btnSaveEnrollmentFee.Text = "Save Enroll. Fee";
            btnSaveEnrollmentFee.UseVisualStyleBackColor = false;
            btnSaveEnrollmentFee.Click += btnSaveEnrollmentFee_Click;
            // 
            // txtEnrollmentFee
            // 
            txtEnrollmentFee.Font = new Font("Segoe UI", 15F);
            txtEnrollmentFee.Location = new Point(149, 188);
            txtEnrollmentFee.Margin = new Padding(3, 4, 3, 4);
            txtEnrollmentFee.Name = "txtEnrollmentFee";
            txtEnrollmentFee.Size = new Size(251, 41);
            txtEnrollmentFee.TabIndex = 46;
            txtEnrollmentFee.TextAlign = HorizontalAlignment.Right;
            // 
            // lblEnrollmentFee
            // 
            lblEnrollmentFee.AutoSize = true;
            lblEnrollmentFee.Font = new Font("Segoe UI", 15F);
            lblEnrollmentFee.Location = new Point(17, 188);
            lblEnrollmentFee.Name = "lblEnrollmentFee";
            lblEnrollmentFee.Size = new Size(133, 35);
            lblEnrollmentFee.TabIndex = 45;
            lblEnrollmentFee.Text = "Enroll. Fee:";
            // 
            // btnSaveSchoolYear
            // 
            btnSaveSchoolYear.BackColor = Color.Gainsboro;
            btnSaveSchoolYear.FlatStyle = FlatStyle.Flat;
            btnSaveSchoolYear.Font = new Font("Segoe UI", 13F);
            btnSaveSchoolYear.ForeColor = Color.Black;
            btnSaveSchoolYear.Location = new Point(229, 119);
            btnSaveSchoolYear.Margin = new Padding(3, 4, 3, 4);
            btnSaveSchoolYear.Name = "btnSaveSchoolYear";
            btnSaveSchoolYear.Size = new Size(171, 45);
            btnSaveSchoolYear.TabIndex = 44;
            btnSaveSchoolYear.Text = "Set Current SY";
            btnSaveSchoolYear.UseVisualStyleBackColor = false;
            btnSaveSchoolYear.Click += btnSaveSchoolYear_Click;
            // 
            // labelCurrentSchoolYear
            // 
            labelCurrentSchoolYear.AutoSize = true;
            labelCurrentSchoolYear.Font = new Font("Segoe UI", 15F);
            labelCurrentSchoolYear.Location = new Point(17, 65);
            labelCurrentSchoolYear.Name = "labelCurrentSchoolYear";
            labelCurrentSchoolYear.Size = new Size(136, 35);
            labelCurrentSchoolYear.TabIndex = 2;
            labelCurrentSchoolYear.Text = "Current SY:";
            // 
            // txtCurrentSchoolYear
            // 
            txtCurrentSchoolYear.Font = new Font("Segoe UI", 15F);
            txtCurrentSchoolYear.Location = new Point(147, 65);
            txtCurrentSchoolYear.Margin = new Padding(3, 4, 3, 4);
            txtCurrentSchoolYear.Name = "txtCurrentSchoolYear";
            txtCurrentSchoolYear.Size = new Size(251, 41);
            txtCurrentSchoolYear.TabIndex = 1;
            // 
            // gbTuitionMiscFees
            // 
            gbTuitionMiscFees.BackColor = Color.Gainsboro;
            gbTuitionMiscFees.Controls.Add(labelMiscFee);
            gbTuitionMiscFees.Controls.Add(labelTuition);
            gbTuitionMiscFees.Controls.Add(labelFeeSY);
            gbTuitionMiscFees.Controls.Add(labelGradeCompleted);
            gbTuitionMiscFees.Controls.Add(btnSaveFee);
            gbTuitionMiscFees.Controls.Add(txtMiscFee);
            gbTuitionMiscFees.Controls.Add(txtTuition);
            gbTuitionMiscFees.Controls.Add(txtFeeSchoolYear);
            gbTuitionMiscFees.Controls.Add(cmbGradeCompleted);
            gbTuitionMiscFees.FlatStyle = FlatStyle.Flat;
            gbTuitionMiscFees.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbTuitionMiscFees.Location = new Point(479, 87);
            gbTuitionMiscFees.Margin = new Padding(3, 4, 3, 4);
            gbTuitionMiscFees.Name = "gbTuitionMiscFees";
            gbTuitionMiscFees.Padding = new Padding(3, 4, 3, 4);
            gbTuitionMiscFees.Size = new Size(458, 349);
            gbTuitionMiscFees.TabIndex = 1;
            gbTuitionMiscFees.TabStop = false;
            gbTuitionMiscFees.Text = "Tuition / Miscellaneous Fees";
            // 
            // labelMiscFee
            // 
            labelMiscFee.AutoSize = true;
            labelMiscFee.Font = new Font("Segoe UI", 15F);
            labelMiscFee.Location = new Point(7, 220);
            labelMiscFee.Name = "labelMiscFee";
            labelMiscFee.Size = new Size(121, 35);
            labelMiscFee.TabIndex = 50;
            labelMiscFee.Text = "Misc. Fee:";
            // 
            // labelTuition
            // 
            labelTuition.AutoSize = true;
            labelTuition.Font = new Font("Segoe UI", 15F);
            labelTuition.Location = new Point(7, 163);
            labelTuition.Name = "labelTuition";
            labelTuition.Size = new Size(96, 35);
            labelTuition.TabIndex = 49;
            labelTuition.Text = "Tuition:";
            // 
            // labelFeeSY
            // 
            labelFeeSY.AutoSize = true;
            labelFeeSY.Font = new Font("Segoe UI", 15F);
            labelFeeSY.Location = new Point(7, 113);
            labelFeeSY.Name = "labelFeeSY";
            labelFeeSY.Size = new Size(92, 35);
            labelFeeSY.TabIndex = 48;
            labelFeeSY.Text = "Fee SY:";
            // 
            // labelGradeCompleted
            // 
            labelGradeCompleted.AutoSize = true;
            labelGradeCompleted.Font = new Font("Segoe UI", 15F);
            labelGradeCompleted.Location = new Point(7, 59);
            labelGradeCompleted.Name = "labelGradeCompleted";
            labelGradeCompleted.Size = new Size(150, 35);
            labelGradeCompleted.TabIndex = 45;
            labelGradeCompleted.Text = "Grade Level:";
            // 
            // btnSaveFee
            // 
            btnSaveFee.BackColor = Color.Gainsboro;
            btnSaveFee.FlatStyle = FlatStyle.Flat;
            btnSaveFee.Font = new Font("Segoe UI", 13F);
            btnSaveFee.ForeColor = Color.Black;
            btnSaveFee.Location = new Point(253, 281);
            btnSaveFee.Margin = new Padding(3, 4, 3, 4);
            btnSaveFee.Name = "btnSaveFee";
            btnSaveFee.Size = new Size(171, 45);
            btnSaveFee.TabIndex = 45;
            btnSaveFee.Text = "Save Fee";
            btnSaveFee.UseVisualStyleBackColor = false;
            btnSaveFee.Click += btnSaveFee_Click;
            // 
            // txtMiscFee
            // 
            txtMiscFee.Font = new Font("Segoe UI", 15F);
            txtMiscFee.Location = new Point(202, 216);
            txtMiscFee.Margin = new Padding(3, 4, 3, 4);
            txtMiscFee.Name = "txtMiscFee";
            txtMiscFee.Size = new Size(221, 41);
            txtMiscFee.TabIndex = 47;
            txtMiscFee.TextAlign = HorizontalAlignment.Right;
            // 
            // txtTuition
            // 
            txtTuition.Font = new Font("Segoe UI", 15F);
            txtTuition.Location = new Point(202, 163);
            txtTuition.Margin = new Padding(3, 4, 3, 4);
            txtTuition.Name = "txtTuition";
            txtTuition.Size = new Size(221, 41);
            txtTuition.TabIndex = 46;
            txtTuition.TextAlign = HorizontalAlignment.Right;
            // 
            // txtFeeSchoolYear
            // 
            txtFeeSchoolYear.Font = new Font("Segoe UI", 15F);
            txtFeeSchoolYear.Location = new Point(202, 109);
            txtFeeSchoolYear.Margin = new Padding(3, 4, 3, 4);
            txtFeeSchoolYear.Name = "txtFeeSchoolYear";
            txtFeeSchoolYear.Size = new Size(221, 41);
            txtFeeSchoolYear.TabIndex = 45;
            // 
            // cmbGradeCompleted
            // 
            cmbGradeCompleted.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGradeCompleted.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbGradeCompleted.FormattingEnabled = true;
            cmbGradeCompleted.Location = new Point(202, 55);
            cmbGradeCompleted.Name = "cmbGradeCompleted";
            cmbGradeCompleted.Size = new Size(221, 43);
            cmbGradeCompleted.TabIndex = 35;
            // 
            // gbDiscounts
            // 
            gbDiscounts.BackColor = Color.Gainsboro;
            gbDiscounts.Controls.Add(labelDiscountPercent);
            gbDiscounts.Controls.Add(labelDiscountName);
            gbDiscounts.Controls.Add(btnSaveDiscount);
            gbDiscounts.Controls.Add(chkDiscountActive);
            gbDiscounts.Controls.Add(txtDiscountPercent);
            gbDiscounts.Controls.Add(txtDiscountName);
            gbDiscounts.FlatStyle = FlatStyle.Flat;
            gbDiscounts.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbDiscounts.Location = new Point(944, 87);
            gbDiscounts.Margin = new Padding(3, 4, 3, 4);
            gbDiscounts.Name = "gbDiscounts";
            gbDiscounts.Padding = new Padding(3, 4, 3, 4);
            gbDiscounts.Size = new Size(458, 349);
            gbDiscounts.TabIndex = 2;
            gbDiscounts.TabStop = false;
            gbDiscounts.Text = "Discounts";
            // 
            // labelDiscountPercent
            // 
            labelDiscountPercent.AutoSize = true;
            labelDiscountPercent.Font = new Font("Segoe UI", 15F);
            labelDiscountPercent.Location = new Point(17, 140);
            labelDiscountPercent.Name = "labelDiscountPercent";
            labelDiscountPercent.Size = new Size(207, 35);
            labelDiscountPercent.TabIndex = 54;
            labelDiscountPercent.Text = "Discount Percent:";
            // 
            // labelDiscountName
            // 
            labelDiscountName.AutoSize = true;
            labelDiscountName.Font = new Font("Segoe UI", 15F);
            labelDiscountName.Location = new Point(17, 69);
            labelDiscountName.Name = "labelDiscountName";
            labelDiscountName.Size = new Size(192, 35);
            labelDiscountName.TabIndex = 51;
            labelDiscountName.Text = "Discount Name:";
            // 
            // btnSaveDiscount
            // 
            btnSaveDiscount.BackColor = Color.Gainsboro;
            btnSaveDiscount.FlatStyle = FlatStyle.Flat;
            btnSaveDiscount.Font = new Font("Segoe UI", 13F);
            btnSaveDiscount.ForeColor = Color.Black;
            btnSaveDiscount.Location = new Point(259, 195);
            btnSaveDiscount.Margin = new Padding(3, 4, 3, 4);
            btnSaveDiscount.Name = "btnSaveDiscount";
            btnSaveDiscount.Size = new Size(171, 45);
            btnSaveDiscount.TabIndex = 51;
            btnSaveDiscount.Text = "Save Discount";
            btnSaveDiscount.UseVisualStyleBackColor = false;
            btnSaveDiscount.Click += btnSaveDiscount_Click;
            // 
            // chkDiscountActive
            // 
            chkDiscountActive.AutoSize = true;
            chkDiscountActive.Checked = true;
            chkDiscountActive.CheckState = CheckState.Checked;
            chkDiscountActive.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            chkDiscountActive.Location = new Point(327, 267);
            chkDiscountActive.Margin = new Padding(3, 4, 3, 4);
            chkDiscountActive.Name = "chkDiscountActive";
            chkDiscountActive.Size = new Size(112, 39);
            chkDiscountActive.TabIndex = 53;
            chkDiscountActive.Text = "Active";
            chkDiscountActive.UseVisualStyleBackColor = true;
            // 
            // txtDiscountPercent
            // 
            txtDiscountPercent.Font = new Font("Segoe UI", 15F);
            txtDiscountPercent.Location = new Point(209, 140);
            txtDiscountPercent.Margin = new Padding(3, 4, 3, 4);
            txtDiscountPercent.Name = "txtDiscountPercent";
            txtDiscountPercent.Size = new Size(221, 41);
            txtDiscountPercent.TabIndex = 52;
            txtDiscountPercent.TextAlign = HorizontalAlignment.Right;
            // 
            // txtDiscountName
            // 
            txtDiscountName.Font = new Font("Segoe UI", 15F);
            txtDiscountName.Location = new Point(209, 65);
            txtDiscountName.Margin = new Padding(3, 4, 3, 4);
            txtDiscountName.Name = "txtDiscountName";
            txtDiscountName.Size = new Size(221, 41);
            txtDiscountName.TabIndex = 51;
            // 
            // dgvFees
            // 
            dgvFees.AllowUserToAddRows = false;
            dgvFees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFees.Columns.AddRange(new DataGridViewColumn[] { colFeeId, colGrade, colSY, colTuition, colMisc });
            dgvFees.Location = new Point(14, 531);
            dgvFees.Margin = new Padding(3, 4, 3, 4);
            dgvFees.Name = "dgvFees";
            dgvFees.ReadOnly = true;
            dgvFees.RowHeadersWidth = 51;
            dgvFees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFees.Size = new Size(923, 371);
            dgvFees.TabIndex = 3;
            dgvFees.CellClick += dgvFees_CellClick;
            dgvFees.CellContentClick += dgvFees_CellContentClick;
            // 
            // colFeeId
            // 
            colFeeId.HeaderText = "Fee ID";
            colFeeId.MinimumWidth = 6;
            colFeeId.Name = "colFeeId";
            colFeeId.ReadOnly = true;
            colFeeId.Visible = false;
            // 
            // colGrade
            // 
            colGrade.HeaderText = "Grade";
            colGrade.MinimumWidth = 6;
            colGrade.Name = "colGrade";
            colGrade.ReadOnly = true;
            // 
            // colSY
            // 
            colSY.HeaderText = "School Year";
            colSY.MinimumWidth = 6;
            colSY.Name = "colSY";
            colSY.ReadOnly = true;
            // 
            // colTuition
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTuition.DefaultCellStyle = dataGridViewCellStyle1;
            colTuition.HeaderText = "Tuition";
            colTuition.MinimumWidth = 6;
            colTuition.Name = "colTuition";
            colTuition.ReadOnly = true;
            // 
            // colMisc
            // 
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
            colMisc.DefaultCellStyle = dataGridViewCellStyle2;
            colMisc.HeaderText = "Misc. Fee";
            colMisc.MinimumWidth = 6;
            colMisc.Name = "colMisc";
            colMisc.ReadOnly = true;
            // 
            // dgvDiscounts
            // 
            dgvDiscounts.AllowUserToAddRows = false;
            dgvDiscounts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDiscounts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDiscounts.Columns.AddRange(new DataGridViewColumn[] { colDiscId, colDiscName, colDiscPercent, colDiscActive });
            dgvDiscounts.Location = new Point(944, 531);
            dgvDiscounts.Margin = new Padding(3, 4, 3, 4);
            dgvDiscounts.Name = "dgvDiscounts";
            dgvDiscounts.ReadOnly = true;
            dgvDiscounts.RowHeadersWidth = 51;
            dgvDiscounts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDiscounts.Size = new Size(458, 371);
            dgvDiscounts.TabIndex = 4;
            dgvDiscounts.CellClick += dgvDiscounts_CellClick;
            dgvDiscounts.CellContentClick += dgvDiscounts_CellContentClick;
            // 
            // colDiscId
            // 
            colDiscId.HeaderText = "Discount ID";
            colDiscId.MinimumWidth = 6;
            colDiscId.Name = "colDiscId";
            colDiscId.ReadOnly = true;
            colDiscId.Visible = false;
            // 
            // colDiscName
            // 
            colDiscName.HeaderText = "Discount Name";
            colDiscName.MinimumWidth = 6;
            colDiscName.Name = "colDiscName";
            colDiscName.ReadOnly = true;
            // 
            // colDiscPercent
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
            colDiscPercent.DefaultCellStyle = dataGridViewCellStyle3;
            colDiscPercent.HeaderText = "Discount Percent";
            colDiscPercent.MinimumWidth = 6;
            colDiscPercent.Name = "colDiscPercent";
            colDiscPercent.ReadOnly = true;
            // 
            // colDiscActive
            // 
            colDiscActive.HeaderText = "Discount Status";
            colDiscActive.MinimumWidth = 6;
            colDiscActive.Name = "colDiscActive";
            colDiscActive.ReadOnly = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(14, 12);
            label1.Name = "label1";
            label1.Size = new Size(323, 50);
            label1.TabIndex = 5;
            label1.Text = "Fees and Settings";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(14, 472);
            label2.Name = "label2";
            label2.Size = new Size(438, 46);
            label2.TabIndex = 6;
            label2.Text = "Tuition and Miscellaneous";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(944, 472);
            label3.Name = "label3";
            label3.Size = new Size(177, 46);
            label3.TabIndex = 7;
            label3.Text = "Discounts";
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.Red;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI Black", 15F, FontStyle.Bold);
            btnBack.ForeColor = Color.Black;
            btnBack.Location = new Point(1409, 4);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(40, 51);
            btnBack.TabIndex = 46;
            btnBack.Text = "X";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // FeesAndSettingsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1453, 917);
            Controls.Add(btnBack);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvDiscounts);
            Controls.Add(dgvFees);
            Controls.Add(gbDiscounts);
            Controls.Add(gbTuitionMiscFees);
            Controls.Add(gbCurrentSchoolYear);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 4, 3, 4);
            Name = "FeesAndSettingsForm";
            Text = "FeesAndSettingsForm";
            gbCurrentSchoolYear.ResumeLayout(false);
            gbCurrentSchoolYear.PerformLayout();
            gbTuitionMiscFees.ResumeLayout(false);
            gbTuitionMiscFees.PerformLayout();
            gbDiscounts.ResumeLayout(false);
            gbDiscounts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFees).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDiscounts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox gbCurrentSchoolYear;
        private GroupBox gbTuitionMiscFees;
        private GroupBox gbDiscounts;
        private TextBox txtCurrentSchoolYear;
        private Label labelCurrentSchoolYear;
        private Button btnSaveSchoolYear;
        private TextBox txtMiscFee;
        private TextBox txtTuition;
        private TextBox txtFeeSchoolYear;
        private ComboBox cmbGradeCompleted;
        private Button btnSaveFee;
        private Label labelMiscFee;
        private Label labelTuition;
        private Label labelFeeSY;
        private Label labelGradeCompleted;
        private DataGridView dgvFees;
        private DataGridViewTextBoxColumn colFeeId;
        private DataGridViewTextBoxColumn colGrade;
        private DataGridViewTextBoxColumn colSY;
        private DataGridViewTextBoxColumn colTuition;
        private DataGridViewTextBoxColumn colMisc;
        private DataGridView dgvDiscounts;
        private DataGridViewTextBoxColumn colDiscId;
        private DataGridViewTextBoxColumn colDiscName;
        private DataGridViewTextBoxColumn colDiscPercent;
        private DataGridViewTextBoxColumn colDiscActive;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label labelDiscountPercent;
        private Label labelDiscountName;
        private Button btnSaveDiscount;
        private CheckBox chkDiscountActive;
        private TextBox txtDiscountPercent;
        private TextBox txtDiscountName;
        private Button btnBack;
        private Button btnSaveEnrollmentFee;
        private TextBox txtEnrollmentFee;
        private Label lblEnrollmentFee;
    }
}