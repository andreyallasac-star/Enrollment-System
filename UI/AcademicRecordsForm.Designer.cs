namespace UI
{
    partial class AcademicRecordsForm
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
            txtStudentId = new TextBox();
            labelStudentId = new Label();
            btnSearch = new Button();
            lblStudentName = new Label();
            lblStudentType = new Label();
            cmbGradeCompleted = new ComboBox();
            cmbSchoolYear = new ComboBox();
            btnLoadSubjects = new Button();
            labelGrades = new Label();
            labelSchoolYear = new Label();
            dgvGrades = new DataGridView();
            colSubjectId = new DataGridViewTextBoxColumn();
            colSubjectCode = new DataGridViewTextBoxColumn();
            colSubjectName = new DataGridViewTextBoxColumn();
            colFinalRating = new DataGridViewTextBoxColumn();
            colRemedialRating = new DataGridViewTextBoxColumn();
            colRemarks = new DataGridViewTextBoxColumn();
            lblGeneralAverage = new Label();
            lblPromotionStatus = new Label();
            btnSaveGrades = new Button();
            btnClear = new Button();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvGrades).BeginInit();
            SuspendLayout();
            // 
            // txtStudentId
            // 
            txtStudentId.Font = new Font("Segoe UI", 15F);
            txtStudentId.Location = new Point(168, 36);
            txtStudentId.Name = "txtStudentId";
            txtStudentId.Size = new Size(382, 34);
            txtStudentId.TabIndex = 0;
            // 
            // labelStudentId
            // 
            labelStudentId.AutoSize = true;
            labelStudentId.Font = new Font("Segoe UI", 15F);
            labelStudentId.Location = new Point(54, 37);
            labelStudentId.Name = "labelStudentId";
            labelStudentId.Size = new Size(108, 28);
            labelStudentId.TabIndex = 1;
            labelStudentId.Text = "Student ID:";
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.Gainsboro;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 13F);
            btnSearch.ForeColor = Color.Black;
            btnSearch.Location = new Point(463, 36);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(87, 34);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // lblStudentName
            // 
            lblStudentName.AutoSize = true;
            lblStudentName.Font = new Font("Segoe UI", 15F);
            lblStudentName.Location = new Point(54, 93);
            lblStudentName.Name = "lblStudentName";
            lblStudentName.Size = new Size(36, 28);
            lblStudentName.TabIndex = 3;
            lblStudentName.Text = "---";
            // 
            // lblStudentType
            // 
            lblStudentType.AutoSize = true;
            lblStudentType.Font = new Font("Segoe UI", 15F);
            lblStudentType.Location = new Point(54, 136);
            lblStudentType.Name = "lblStudentType";
            lblStudentType.Size = new Size(36, 28);
            lblStudentType.TabIndex = 4;
            lblStudentType.Text = "---";
            // 
            // cmbGradeCompleted
            // 
            cmbGradeCompleted.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGradeCompleted.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbGradeCompleted.FormattingEnabled = true;
            cmbGradeCompleted.Location = new Point(184, 311);
            cmbGradeCompleted.Margin = new Padding(3, 2, 3, 2);
            cmbGradeCompleted.Name = "cmbGradeCompleted";
            cmbGradeCompleted.Size = new Size(245, 36);
            cmbGradeCompleted.TabIndex = 34;
            // 
            // cmbSchoolYear
            // 
            cmbSchoolYear.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSchoolYear.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbSchoolYear.FormattingEnabled = true;
            cmbSchoolYear.Location = new Point(184, 264);
            cmbSchoolYear.Margin = new Padding(3, 2, 3, 2);
            cmbSchoolYear.Name = "cmbSchoolYear";
            cmbSchoolYear.Size = new Size(245, 36);
            cmbSchoolYear.TabIndex = 35;
            // 
            // btnLoadSubjects
            // 
            btnLoadSubjects.BackColor = Color.Gainsboro;
            btnLoadSubjects.FlatStyle = FlatStyle.Flat;
            btnLoadSubjects.Font = new Font("Segoe UI", 13F);
            btnLoadSubjects.ForeColor = Color.Black;
            btnLoadSubjects.Location = new Point(652, 313);
            btnLoadSubjects.Name = "btnLoadSubjects";
            btnLoadSubjects.Size = new Size(135, 34);
            btnLoadSubjects.TabIndex = 36;
            btnLoadSubjects.Text = "Load Subjects";
            btnLoadSubjects.UseVisualStyleBackColor = false;
            btnLoadSubjects.Click += btnLoadSubjects_Click;
            // 
            // labelGrades
            // 
            labelGrades.AutoSize = true;
            labelGrades.Font = new Font("Segoe UI", 15F);
            labelGrades.Location = new Point(54, 315);
            labelGrades.Name = "labelGrades";
            labelGrades.Size = new Size(77, 28);
            labelGrades.TabIndex = 37;
            labelGrades.Text = "Grades:";
            // 
            // labelSchoolYear
            // 
            labelSchoolYear.AutoSize = true;
            labelSchoolYear.Font = new Font("Segoe UI", 15F);
            labelSchoolYear.Location = new Point(54, 267);
            labelSchoolYear.Name = "labelSchoolYear";
            labelSchoolYear.Size = new Size(117, 28);
            labelSchoolYear.TabIndex = 38;
            labelSchoolYear.Text = "School Year:";
            // 
            // dgvGrades
            // 
            dgvGrades.AllowUserToAddRows = false;
            dgvGrades.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGrades.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGrades.Columns.AddRange(new DataGridViewColumn[] { colSubjectId, colSubjectCode, colSubjectName, colFinalRating, colRemedialRating, colRemarks });
            dgvGrades.Location = new Point(12, 365);
            dgvGrades.Name = "dgvGrades";
            dgvGrades.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGrades.Size = new Size(902, 224);
            dgvGrades.TabIndex = 39;
            // 
            // colSubjectId
            // 
            colSubjectId.HeaderText = "";
            colSubjectId.Name = "colSubjectId";
            colSubjectId.Visible = false;
            // 
            // colSubjectCode
            // 
            colSubjectCode.HeaderText = "Code";
            colSubjectCode.Name = "colSubjectCode";
            colSubjectCode.ReadOnly = true;
            // 
            // colSubjectName
            // 
            colSubjectName.HeaderText = "Subject";
            colSubjectName.Name = "colSubjectName";
            colSubjectName.ReadOnly = true;
            // 
            // colFinalRating
            // 
            colFinalRating.HeaderText = "Final Rating";
            colFinalRating.Name = "colFinalRating";
            // 
            // colRemedialRating
            // 
            colRemedialRating.HeaderText = "Remedial Rating";
            colRemedialRating.Name = "colRemedialRating";
            // 
            // colRemarks
            // 
            colRemarks.HeaderText = "Remarks";
            colRemarks.Name = "colRemarks";
            colRemarks.ReadOnly = true;
            // 
            // lblGeneralAverage
            // 
            lblGeneralAverage.AutoSize = true;
            lblGeneralAverage.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGeneralAverage.Location = new Point(54, 174);
            lblGeneralAverage.Name = "lblGeneralAverage";
            lblGeneralAverage.Size = new Size(204, 28);
            lblGeneralAverage.TabIndex = 40;
            lblGeneralAverage.Text = "General Average: ---";
            // 
            // lblPromotionStatus
            // 
            lblPromotionStatus.AutoSize = true;
            lblPromotionStatus.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPromotionStatus.Location = new Point(54, 218);
            lblPromotionStatus.Name = "lblPromotionStatus";
            lblPromotionStatus.Size = new Size(212, 28);
            lblPromotionStatus.TabIndex = 41;
            lblPromotionStatus.Text = "Promotion Status: ---";
            // 
            // btnSaveGrades
            // 
            btnSaveGrades.BackColor = Color.Gainsboro;
            btnSaveGrades.FlatStyle = FlatStyle.Flat;
            btnSaveGrades.Font = new Font("Segoe UI", 13F);
            btnSaveGrades.ForeColor = Color.Black;
            btnSaveGrades.Location = new Point(793, 313);
            btnSaveGrades.Name = "btnSaveGrades";
            btnSaveGrades.Size = new Size(121, 34);
            btnSaveGrades.TabIndex = 42;
            btnSaveGrades.Text = "Save Grades";
            btnSaveGrades.UseVisualStyleBackColor = false;
            btnSaveGrades.Click += btnSaveGrades_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Gainsboro;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 13F);
            btnClear.ForeColor = Color.Black;
            btnClear.Location = new Point(556, 36);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(89, 34);
            btnClear.TabIndex = 43;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.Red;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI Black", 15F, FontStyle.Bold);
            btnBack.ForeColor = Color.Black;
            btnBack.Location = new Point(889, 2);
            btnBack.Margin = new Padding(3, 2, 3, 2);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(35, 38);
            btnBack.TabIndex = 47;
            btnBack.Text = "X";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // AcademicRecordsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(926, 601);
            Controls.Add(btnBack);
            Controls.Add(btnClear);
            Controls.Add(btnSaveGrades);
            Controls.Add(lblPromotionStatus);
            Controls.Add(lblGeneralAverage);
            Controls.Add(dgvGrades);
            Controls.Add(labelSchoolYear);
            Controls.Add(labelGrades);
            Controls.Add(btnLoadSubjects);
            Controls.Add(cmbSchoolYear);
            Controls.Add(cmbGradeCompleted);
            Controls.Add(lblStudentType);
            Controls.Add(lblStudentName);
            Controls.Add(btnSearch);
            Controls.Add(labelStudentId);
            Controls.Add(txtStudentId);
            FormBorderStyle = FormBorderStyle.None;
            Name = "AcademicRecordsForm";
            Text = "AcademicRecordsForm";
            ((System.ComponentModel.ISupportInitialize)dgvGrades).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtStudentId;
        private Label labelStudentId;
        private Button btnSearch;
        private Label lblStudentName;
        private Label lblStudentType;
        private ComboBox cmbGradeCompleted;
        private ComboBox cmbSchoolYear;
        private Button btnLoadSubjects;
        private Label labelGrades;
        private Label labelSchoolYear;
        private DataGridView dgvGrades;
        private DataGridViewTextBoxColumn colSubjectId;
        private DataGridViewTextBoxColumn colSubjectCode;
        private DataGridViewTextBoxColumn colSubjectName;
        private DataGridViewTextBoxColumn colFinalRating;
        private DataGridViewTextBoxColumn colRemedialRating;
        private DataGridViewTextBoxColumn colRemarks;
        private Label lblGeneralAverage;
        private Label lblPromotionStatus;
        private Button btnSaveGrades;
        private Button btnClear;
        private Button btnBack;
    }
}