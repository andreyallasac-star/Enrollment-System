namespace UI
{
    partial class SectionManagement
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
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            panel1 = new Panel();
            btnClear = new Button();
            txtCapacity = new TextBox();
            lblCap = new Label();
            dgvInfo = new DataGridView();
            btnActivate = new Button();
            txtSchoolYear = new TextBox();
            cmbGradeLevel = new ComboBox();
            btnDeactivate = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            txtSectionName = new TextBox();
            txtSectionCode = new TextBox();
            lblSchoolYear = new Label();
            lblGradeLevel = new Label();
            lblSectionName = new Label();
            lblSectionCode = new Label();
            lblSectionManagement = new Label();
            btnFeesAndSettings = new Button();
            labelAdviser = new Label();
            txtAdviser = new TextBox();
            dgvCode = new DataGridViewTextBoxColumn();
            dgvName = new DataGridViewTextBoxColumn();
            dgvGrade = new DataGridViewTextBoxColumn();
            dgvYear = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            dgvCapacity = new DataGridViewTextBoxColumn();
            dgvAdviser = new DataGridViewTextBoxColumn();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInfo).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(txtAdviser);
            panel1.Controls.Add(labelAdviser);
            panel1.Controls.Add(btnFeesAndSettings);
            panel1.Controls.Add(btnClear);
            panel1.Controls.Add(txtCapacity);
            panel1.Controls.Add(lblCap);
            panel1.Controls.Add(dgvInfo);
            panel1.Controls.Add(btnActivate);
            panel1.Controls.Add(txtSchoolYear);
            panel1.Controls.Add(cmbGradeLevel);
            panel1.Controls.Add(btnDeactivate);
            panel1.Controls.Add(btnUpdate);
            panel1.Controls.Add(btnAdd);
            panel1.Controls.Add(txtSectionName);
            panel1.Controls.Add(txtSectionCode);
            panel1.Controls.Add(lblSchoolYear);
            panel1.Controls.Add(lblGradeLevel);
            panel1.Controls.Add(lblSectionName);
            panel1.Controls.Add(lblSectionCode);
            panel1.Controls.Add(lblSectionManagement);
            panel1.Location = new Point(-2, 0);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1357, 777);
            panel1.TabIndex = 0;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Maroon;
            btnClear.FlatAppearance.BorderColor = Color.Maroon;
            btnClear.FlatAppearance.BorderSize = 3;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(1157, 287);
            btnClear.Margin = new Padding(3, 2, 3, 2);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(186, 49);
            btnClear.TabIndex = 19;
            btnClear.Text = "CLEAR / NEW";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // txtCapacity
            // 
            txtCapacity.BorderStyle = BorderStyle.FixedSingle;
            txtCapacity.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCapacity.ForeColor = SystemColors.WindowText;
            txtCapacity.Location = new Point(220, 262);
            txtCapacity.Margin = new Padding(3, 2, 3, 2);
            txtCapacity.Name = "txtCapacity";
            txtCapacity.Size = new Size(251, 39);
            txtCapacity.TabIndex = 18;
            txtCapacity.Text = "40";
            // 
            // lblCap
            // 
            lblCap.AutoSize = true;
            lblCap.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCap.ForeColor = Color.Black;
            lblCap.Location = new Point(24, 264);
            lblCap.Name = "lblCap";
            lblCap.Size = new Size(113, 32);
            lblCap.TabIndex = 17;
            lblCap.Text = "Capacity:";
            // 
            // dgvInfo
            // 
            dgvInfo.AllowUserToAddRows = false;
            dgvInfo.BackgroundColor = Color.FromArgb(224, 224, 224);
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvInfo.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvInfo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInfo.Columns.AddRange(new DataGridViewColumn[] { dgvCode, dgvName, dgvGrade, dgvYear, Column1, dgvCapacity, dgvAdviser });
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.White;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            dgvInfo.DefaultCellStyle = dataGridViewCellStyle5;
            dgvInfo.Location = new Point(3, 429);
            dgvInfo.Margin = new Padding(3, 2, 3, 2);
            dgvInfo.Name = "dgvInfo";
            dgvInfo.ReadOnly = true;
            dgvInfo.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Sunken;
            dgvInfo.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(224, 224, 224);
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 10F);
            dgvInfo.RowsDefaultCellStyle = dataGridViewCellStyle6;
            dgvInfo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInfo.Size = new Size(1340, 311);
            dgvInfo.TabIndex = 12;
            dgvInfo.CellClick += dgvInfo_CellClick;
            // 
            // btnActivate
            // 
            btnActivate.BackColor = Color.ForestGreen;
            btnActivate.BackgroundImageLayout = ImageLayout.Stretch;
            btnActivate.FlatAppearance.BorderColor = Color.Green;
            btnActivate.FlatAppearance.BorderSize = 3;
            btnActivate.FlatStyle = FlatStyle.Flat;
            btnActivate.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnActivate.ForeColor = Color.White;
            btnActivate.Location = new Point(1157, 219);
            btnActivate.Margin = new Padding(3, 2, 3, 2);
            btnActivate.Name = "btnActivate";
            btnActivate.Size = new Size(186, 49);
            btnActivate.TabIndex = 15;
            btnActivate.Text = "ACTIVATE";
            btnActivate.UseVisualStyleBackColor = false;
            btnActivate.Click += btnActivate_Click;
            // 
            // txtSchoolYear
            // 
            txtSchoolYear.BorderStyle = BorderStyle.FixedSingle;
            txtSchoolYear.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSchoolYear.Location = new Point(794, 196);
            txtSchoolYear.Name = "txtSchoolYear";
            txtSchoolYear.Size = new Size(265, 39);
            txtSchoolYear.TabIndex = 14;
            // 
            // cmbGradeLevel
            // 
            cmbGradeLevel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGradeLevel.FlatStyle = FlatStyle.System;
            cmbGradeLevel.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbGradeLevel.FormattingEnabled = true;
            cmbGradeLevel.Location = new Point(220, 196);
            cmbGradeLevel.Name = "cmbGradeLevel";
            cmbGradeLevel.Size = new Size(252, 40);
            cmbGradeLevel.TabIndex = 13;
            // 
            // btnDeactivate
            // 
            btnDeactivate.BackColor = Color.Red;
            btnDeactivate.FlatAppearance.BorderColor = Color.Maroon;
            btnDeactivate.FlatAppearance.BorderSize = 3;
            btnDeactivate.FlatStyle = FlatStyle.Flat;
            btnDeactivate.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeactivate.ForeColor = Color.White;
            btnDeactivate.Location = new Point(1157, 150);
            btnDeactivate.Margin = new Padding(3, 2, 3, 2);
            btnDeactivate.Name = "btnDeactivate";
            btnDeactivate.Size = new Size(186, 49);
            btnDeactivate.TabIndex = 11;
            btnDeactivate.Text = "DEACTIVATE";
            btnDeactivate.UseVisualStyleBackColor = false;
            btnDeactivate.Click += btnDeactivate_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.DeepSkyBlue;
            btnUpdate.FlatAppearance.BorderColor = Color.DodgerBlue;
            btnUpdate.FlatAppearance.BorderSize = 3;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(1157, 81);
            btnUpdate.Margin = new Padding(3, 2, 3, 2);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(186, 49);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Green;
            btnAdd.BackgroundImageLayout = ImageLayout.Stretch;
            btnAdd.FlatAppearance.BorderColor = Color.Green;
            btnAdd.FlatAppearance.BorderSize = 3;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(1157, 11);
            btnAdd.Margin = new Padding(3, 2, 3, 2);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(186, 49);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "ADD";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtSectionName
            // 
            txtSectionName.BorderStyle = BorderStyle.FixedSingle;
            txtSectionName.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSectionName.Location = new Point(794, 128);
            txtSectionName.Margin = new Padding(3, 2, 3, 2);
            txtSectionName.Name = "txtSectionName";
            txtSectionName.Size = new Size(265, 39);
            txtSectionName.TabIndex = 6;
            // 
            // txtSectionCode
            // 
            txtSectionCode.BorderStyle = BorderStyle.FixedSingle;
            txtSectionCode.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSectionCode.ForeColor = SystemColors.WindowText;
            txtSectionCode.Location = new Point(220, 128);
            txtSectionCode.Margin = new Padding(3, 2, 3, 2);
            txtSectionCode.Name = "txtSectionCode";
            txtSectionCode.Size = new Size(251, 39);
            txtSectionCode.TabIndex = 5;
            // 
            // lblSchoolYear
            // 
            lblSchoolYear.AutoSize = true;
            lblSchoolYear.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSchoolYear.ForeColor = Color.Black;
            lblSchoolYear.Location = new Point(584, 196);
            lblSchoolYear.Name = "lblSchoolYear";
            lblSchoolYear.Size = new Size(147, 32);
            lblSchoolYear.TabIndex = 4;
            lblSchoolYear.Text = "School Year:";
            // 
            // lblGradeLevel
            // 
            lblGradeLevel.AutoSize = true;
            lblGradeLevel.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGradeLevel.ForeColor = Color.Black;
            lblGradeLevel.Location = new Point(24, 201);
            lblGradeLevel.Name = "lblGradeLevel";
            lblGradeLevel.Size = new Size(149, 32);
            lblGradeLevel.TabIndex = 3;
            lblGradeLevel.Text = "Grade Level:";
            // 
            // lblSectionName
            // 
            lblSectionName.AutoSize = true;
            lblSectionName.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSectionName.ForeColor = Color.Black;
            lblSectionName.Location = new Point(584, 133);
            lblSectionName.Name = "lblSectionName";
            lblSectionName.Size = new Size(172, 32);
            lblSectionName.TabIndex = 2;
            lblSectionName.Text = "Section Name:";
            // 
            // lblSectionCode
            // 
            lblSectionCode.AutoSize = true;
            lblSectionCode.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSectionCode.ForeColor = Color.Black;
            lblSectionCode.Location = new Point(24, 133);
            lblSectionCode.Name = "lblSectionCode";
            lblSectionCode.Size = new Size(163, 32);
            lblSectionCode.TabIndex = 1;
            lblSectionCode.Text = "Section Code:";
            // 
            // lblSectionManagement
            // 
            lblSectionManagement.AutoSize = true;
            lblSectionManagement.BackColor = Color.Transparent;
            lblSectionManagement.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSectionManagement.ForeColor = Color.Black;
            lblSectionManagement.Location = new Point(24, 33);
            lblSectionManagement.Name = "lblSectionManagement";
            lblSectionManagement.Size = new Size(317, 41);
            lblSectionManagement.TabIndex = 0;
            lblSectionManagement.Text = "Section Management";
            // 
            // btnFeesAndSettings
            // 
            btnFeesAndSettings.BackColor = Color.Gainsboro;
            btnFeesAndSettings.FlatStyle = FlatStyle.Flat;
            btnFeesAndSettings.Font = new Font("Segoe UI", 15F);
            btnFeesAndSettings.ForeColor = Color.Black;
            btnFeesAndSettings.Location = new Point(24, 370);
            btnFeesAndSettings.Margin = new Padding(3, 2, 3, 2);
            btnFeesAndSettings.Name = "btnFeesAndSettings";
            btnFeesAndSettings.Size = new Size(184, 40);
            btnFeesAndSettings.TabIndex = 44;
            btnFeesAndSettings.Text = "Fees / SY Settings";
            btnFeesAndSettings.UseVisualStyleBackColor = false;
            btnFeesAndSettings.Click += btnFeesAndSettings_Click;
            // 
            // labelAdviser
            // 
            labelAdviser.AutoSize = true;
            labelAdviser.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAdviser.ForeColor = Color.Black;
            labelAdviser.Location = new Point(584, 264);
            labelAdviser.Name = "labelAdviser";
            labelAdviser.Size = new Size(101, 32);
            labelAdviser.TabIndex = 45;
            labelAdviser.Text = "Adviser:";
            // 
            // txtAdviser
            // 
            txtAdviser.BorderStyle = BorderStyle.FixedSingle;
            txtAdviser.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAdviser.ForeColor = SystemColors.WindowText;
            txtAdviser.Location = new Point(794, 262);
            txtAdviser.Margin = new Padding(3, 2, 3, 2);
            txtAdviser.Name = "txtAdviser";
            txtAdviser.Size = new Size(265, 39);
            txtAdviser.TabIndex = 46;
            // 
            // dgvCode
            // 
            dgvCode.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvCode.HeaderText = "Code";
            dgvCode.MinimumWidth = 6;
            dgvCode.Name = "dgvCode";
            dgvCode.ReadOnly = true;
            // 
            // dgvName
            // 
            dgvName.HeaderText = "Name";
            dgvName.MinimumWidth = 6;
            dgvName.Name = "dgvName";
            dgvName.ReadOnly = true;
            dgvName.Width = 300;
            // 
            // dgvGrade
            // 
            dgvGrade.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvGrade.HeaderText = "Grade";
            dgvGrade.MinimumWidth = 6;
            dgvGrade.Name = "dgvGrade";
            dgvGrade.ReadOnly = true;
            // 
            // dgvYear
            // 
            dgvYear.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvYear.HeaderText = "Year";
            dgvYear.MinimumWidth = 6;
            dgvYear.Name = "dgvYear";
            dgvYear.ReadOnly = true;
            // 
            // Column1
            // 
            Column1.HeaderText = "Status";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // dgvCapacity
            // 
            dgvCapacity.HeaderText = "Capacity";
            dgvCapacity.MinimumWidth = 6;
            dgvCapacity.Name = "dgvCapacity";
            dgvCapacity.ReadOnly = true;
            dgvCapacity.Width = 80;
            // 
            // dgvAdviser
            // 
            dgvAdviser.HeaderText = "Adviser";
            dgvAdviser.Name = "dgvAdviser";
            dgvAdviser.ReadOnly = true;
            dgvAdviser.Width = 300;
            // 
            // SectionManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1382, 788);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 2, 3, 2);
            Name = "SectionManagement";
            Text = "SectionManagement";
            Load += SectionManagement_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInfo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblSectionManagement;
        private TextBox txtSectionName;
        private TextBox txtSectionCode;
        private Label lblSchoolYear;
        private Label lblGradeLevel;
        private Label lblSectionName;
        private Label lblSectionCode;
        private DataGridView dgvInfo;
        private Button btnDeactivate;
        private Button btnUpdate;
        private Button btnAdd;
        private ComboBox cmbGradeLevel;
        private TextBox txtSchoolYear;
        private Button btnActivate;
        private Label lblCap;
        private TextBox txtCapacity;
        private Button btnClear;
        private Button btnFeesAndSettings;
        private TextBox txtAdviser;
        private Label labelAdviser;
        private DataGridViewTextBoxColumn dgvCode;
        private DataGridViewTextBoxColumn dgvName;
        private DataGridViewTextBoxColumn dgvGrade;
        private DataGridViewTextBoxColumn dgvYear;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn dgvCapacity;
        private DataGridViewTextBoxColumn dgvAdviser;
    }
}