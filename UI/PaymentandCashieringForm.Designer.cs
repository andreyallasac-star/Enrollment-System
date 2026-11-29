namespace UI
{
    partial class PaymentandCashieringForm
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
            label12 = new Label();
            panel3 = new Panel();
            lblPaymentPlanInfo = new Label();
            lblCashTenderedLabel = new Label();
            label4 = new Label();
            label3 = new Label();
            lblReceipt = new Label();
            label2 = new Label();
            dataGridView1 = new DataGridView();
            lblSection = new Label();
            LabelSection = new Label();
            btnClear = new Button();
            dtpPayment = new DateTimePicker();
            lblPaid = new Label();
            label1 = new Label();
            btnConfirm = new Button();
            btnSearchID = new Button();
            txtSearchStudent = new TextBox();
            lblSearch = new Label();
            cmbPaymentMethod = new ComboBox();
            lblRemaining = new Label();
            txtPaymentAmount = new TextBox();
            lblBalance = new Label();
            lblAssessment = new Label();
            lblName = new Label();
            lblID = new Label();
            label6 = new Label();
            lblPaymentDate = new Label();
            lblPaymentMethod = new Label();
            lblPaymentAmount = new Label();
            lblCurrentBalance = new Label();
            lblTotalAssessment = new Label();
            lblStudentName = new Label();
            lblStudentID = new Label();
            txtCashTendered = new TextBox();
            labelChange = new Label();
            lblChange = new Label();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.Transparent;
            label12.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.Black;
            label12.Location = new Point(61, 12);
            label12.Name = "label12";
            label12.Size = new Size(339, 45);
            label12.TabIndex = 0;
            label12.Text = "Payment / Cashiering";
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(lblChange);
            panel3.Controls.Add(labelChange);
            panel3.Controls.Add(txtCashTendered);
            panel3.Controls.Add(lblPaymentPlanInfo);
            panel3.Controls.Add(lblCashTenderedLabel);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(lblReceipt);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(dataGridView1);
            panel3.Controls.Add(lblSection);
            panel3.Controls.Add(LabelSection);
            panel3.Controls.Add(btnClear);
            panel3.Controls.Add(dtpPayment);
            panel3.Controls.Add(lblPaid);
            panel3.Controls.Add(label1);
            panel3.Controls.Add(btnConfirm);
            panel3.Controls.Add(btnSearchID);
            panel3.Controls.Add(label12);
            panel3.Controls.Add(txtSearchStudent);
            panel3.Controls.Add(lblSearch);
            panel3.Controls.Add(cmbPaymentMethod);
            panel3.Controls.Add(lblRemaining);
            panel3.Controls.Add(txtPaymentAmount);
            panel3.Controls.Add(lblBalance);
            panel3.Controls.Add(lblAssessment);
            panel3.Controls.Add(lblName);
            panel3.Controls.Add(lblID);
            panel3.Controls.Add(label6);
            panel3.Controls.Add(lblPaymentDate);
            panel3.Controls.Add(lblPaymentMethod);
            panel3.Controls.Add(lblPaymentAmount);
            panel3.Controls.Add(lblCurrentBalance);
            panel3.Controls.Add(lblTotalAssessment);
            panel3.Controls.Add(lblStudentName);
            panel3.Controls.Add(lblStudentID);
            panel3.Location = new Point(2, 1);
            panel3.Margin = new Padding(3, 2, 3, 2);
            panel3.Name = "panel3";
            panel3.Size = new Size(1326, 688);
            panel3.TabIndex = 2;
            // 
            // lblPaymentPlanInfo
            // 
            lblPaymentPlanInfo.AutoSize = true;
            lblPaymentPlanInfo.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPaymentPlanInfo.ForeColor = Color.Black;
            lblPaymentPlanInfo.Location = new Point(530, 337);
            lblPaymentPlanInfo.Name = "lblPaymentPlanInfo";
            lblPaymentPlanInfo.Size = new Size(36, 28);
            lblPaymentPlanInfo.TabIndex = 31;
            lblPaymentPlanInfo.Text = "---";
            // 
            // lblCashTenderedLabel
            // 
            lblCashTenderedLabel.AutoSize = true;
            lblCashTenderedLabel.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCashTenderedLabel.ForeColor = Color.Black;
            lblCashTenderedLabel.Location = new Point(530, 248);
            lblCashTenderedLabel.Name = "lblCashTenderedLabel";
            lblCashTenderedLabel.Size = new Size(151, 28);
            lblCashTenderedLabel.TabIndex = 30;
            lblCashTenderedLabel.Text = "Cash Tendered:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(771, 66);
            label4.Name = "label4";
            label4.Size = new Size(55, 41);
            label4.TabIndex = 28;
            label4.Text = "\U0001f9fe";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(9, 10);
            label3.Name = "label3";
            label3.Size = new Size(61, 47);
            label3.TabIndex = 27;
            label3.Text = "💰";
            // 
            // lblReceipt
            // 
            lblReceipt.AutoSize = true;
            lblReceipt.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblReceipt.ForeColor = Color.Black;
            lblReceipt.Location = new Point(958, 76);
            lblReceipt.Name = "lblReceipt";
            lblReceipt.Size = new Size(36, 28);
            lblReceipt.TabIndex = 26;
            lblReceipt.Text = "---";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(832, 73);
            label2.Name = "label2";
            label2.Size = new Size(120, 30);
            label2.TabIndex = 25;
            label2.Text = "Receipt ID:";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6, Column7 });
            dataGridView1.GridColor = Color.DeepSkyBlue;
            dataGridView1.Location = new Point(29, 422);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1271, 256);
            dataGridView1.TabIndex = 24;
            // 
            // lblSection
            // 
            lblSection.AutoSize = true;
            lblSection.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSection.ForeColor = Color.Black;
            lblSection.Location = new Point(127, 204);
            lblSection.Name = "lblSection";
            lblSection.Size = new Size(36, 28);
            lblSection.TabIndex = 23;
            lblSection.Text = "---";
            // 
            // LabelSection
            // 
            LabelSection.AutoSize = true;
            LabelSection.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LabelSection.ForeColor = Color.Black;
            LabelSection.Location = new Point(29, 204);
            LabelSection.Name = "LabelSection";
            LabelSection.Size = new Size(84, 28);
            LabelSection.TabIndex = 22;
            LabelSection.Text = "Section:";
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.LightSkyBlue;
            btnClear.Font = new Font("Segoe UI Symbol", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.Black;
            btnClear.Location = new Point(1169, 376);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(131, 38);
            btnClear.TabIndex = 21;
            btnClear.Text = "CLEAR";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // dtpPayment
            // 
            dtpPayment.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpPayment.Location = new Point(680, 376);
            dtpPayment.Name = "dtpPayment";
            dtpPayment.Size = new Size(310, 34);
            dtpPayment.TabIndex = 20;
            // 
            // lblPaid
            // 
            lblPaid.AutoSize = true;
            lblPaid.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPaid.ForeColor = Color.Black;
            lblPaid.Location = new Point(640, 162);
            lblPaid.Name = "lblPaid";
            lblPaid.Size = new Size(36, 28);
            lblPaid.TabIndex = 19;
            lblPaid.Text = "---";
            lblPaid.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(530, 162);
            label1.Name = "label1";
            label1.Size = new Size(104, 28);
            label1.TabIndex = 18;
            label1.Text = "Total Paid:";
            // 
            // btnConfirm
            // 
            btnConfirm.BackColor = Color.Green;
            btnConfirm.Font = new Font("Segoe UI Symbol", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConfirm.ForeColor = Color.White;
            btnConfirm.Location = new Point(1002, 376);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(150, 38);
            btnConfirm.TabIndex = 17;
            btnConfirm.Text = "CONFIRM";
            btnConfirm.UseVisualStyleBackColor = false;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // btnSearchID
            // 
            btnSearchID.BackColor = Color.Gainsboro;
            btnSearchID.FlatStyle = FlatStyle.Flat;
            btnSearchID.Font = new Font("Segoe UI Symbol", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearchID.ForeColor = Color.Black;
            btnSearchID.Location = new Point(635, 70);
            btnSearchID.Name = "btnSearchID";
            btnSearchID.Size = new Size(116, 34);
            btnSearchID.TabIndex = 16;
            btnSearchID.Text = "SEARCH";
            btnSearchID.UseVisualStyleBackColor = false;
            btnSearchID.Click += btnSearchID_Click;
            // 
            // txtSearchStudent
            // 
            txtSearchStudent.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearchStudent.Location = new Point(231, 70);
            txtSearchStudent.Margin = new Padding(3, 2, 3, 2);
            txtSearchStudent.Name = "txtSearchStudent";
            txtSearchStudent.Size = new Size(520, 34);
            txtSearchStudent.TabIndex = 1;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSearch.ForeColor = Color.Black;
            lblSearch.Location = new Point(29, 74);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(180, 28);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Search Student ID:";
            // 
            // cmbPaymentMethod
            // 
            cmbPaymentMethod.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbPaymentMethod.FormattingEnabled = true;
            cmbPaymentMethod.Location = new Point(220, 298);
            cmbPaymentMethod.Margin = new Padding(3, 2, 3, 2);
            cmbPaymentMethod.Name = "cmbPaymentMethod";
            cmbPaymentMethod.Size = new Size(218, 36);
            cmbPaymentMethod.TabIndex = 13;
            cmbPaymentMethod.SelectedIndexChanged += cmbPaymentMethod_SelectedIndexChanged;
            // 
            // lblRemaining
            // 
            lblRemaining.AutoSize = true;
            lblRemaining.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRemaining.ForeColor = Color.Black;
            lblRemaining.Location = new Point(303, 376);
            lblRemaining.Name = "lblRemaining";
            lblRemaining.Size = new Size(36, 28);
            lblRemaining.TabIndex = 12;
            lblRemaining.Text = "---";
            lblRemaining.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtPaymentAmount
            // 
            txtPaymentAmount.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPaymentAmount.Location = new Point(220, 248);
            txtPaymentAmount.Margin = new Padding(3, 2, 3, 2);
            txtPaymentAmount.Name = "txtPaymentAmount";
            txtPaymentAmount.Size = new Size(218, 34);
            txtPaymentAmount.TabIndex = 2;
            txtPaymentAmount.TextAlign = HorizontalAlignment.Right;
            txtPaymentAmount.TextChanged += txtPaymentAmount_TextChanged;
            // 
            // lblBalance
            // 
            lblBalance.AutoSize = true;
            lblBalance.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBalance.ForeColor = Color.Black;
            lblBalance.Location = new Point(696, 204);
            lblBalance.Name = "lblBalance";
            lblBalance.Size = new Size(36, 28);
            lblBalance.TabIndex = 11;
            lblBalance.Text = "---";
            lblBalance.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblAssessment
            // 
            lblAssessment.AutoSize = true;
            lblAssessment.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAssessment.ForeColor = Color.Black;
            lblAssessment.Location = new Point(710, 124);
            lblAssessment.Name = "lblAssessment";
            lblAssessment.Size = new Size(36, 28);
            lblAssessment.TabIndex = 10;
            lblAssessment.Text = "---";
            lblAssessment.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblName.ForeColor = Color.Black;
            lblName.Location = new Point(195, 162);
            lblName.Name = "lblName";
            lblName.Size = new Size(36, 28);
            lblName.TabIndex = 9;
            lblName.Text = "---";
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblID.ForeColor = Color.Black;
            lblID.Location = new Point(158, 124);
            lblID.Name = "lblID";
            lblID.Size = new Size(36, 28);
            lblID.TabIndex = 8;
            lblID.Text = "---";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(29, 376);
            label6.Name = "label6";
            label6.Size = new Size(268, 28);
            label6.TabIndex = 7;
            label6.Text = "NEW REMAINING BALANCE:";
            // 
            // lblPaymentDate
            // 
            lblPaymentDate.AutoSize = true;
            lblPaymentDate.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPaymentDate.ForeColor = Color.Black;
            lblPaymentDate.Location = new Point(530, 376);
            lblPaymentDate.Name = "lblPaymentDate";
            lblPaymentDate.Size = new Size(144, 28);
            lblPaymentDate.TabIndex = 6;
            lblPaymentDate.Text = "Payment Date:";
            // 
            // lblPaymentMethod
            // 
            lblPaymentMethod.AutoSize = true;
            lblPaymentMethod.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPaymentMethod.ForeColor = Color.Black;
            lblPaymentMethod.Location = new Point(29, 298);
            lblPaymentMethod.Name = "lblPaymentMethod";
            lblPaymentMethod.Size = new Size(174, 28);
            lblPaymentMethod.TabIndex = 5;
            lblPaymentMethod.Text = "Payment Method:";
            // 
            // lblPaymentAmount
            // 
            lblPaymentAmount.AutoSize = true;
            lblPaymentAmount.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPaymentAmount.ForeColor = Color.Black;
            lblPaymentAmount.Location = new Point(29, 248);
            lblPaymentAmount.Name = "lblPaymentAmount";
            lblPaymentAmount.Size = new Size(176, 28);
            lblPaymentAmount.TabIndex = 4;
            lblPaymentAmount.Text = "Payment Amount:";
            // 
            // lblCurrentBalance
            // 
            lblCurrentBalance.AutoSize = true;
            lblCurrentBalance.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCurrentBalance.ForeColor = Color.Black;
            lblCurrentBalance.Location = new Point(530, 204);
            lblCurrentBalance.Name = "lblCurrentBalance";
            lblCurrentBalance.Size = new Size(160, 28);
            lblCurrentBalance.TabIndex = 3;
            lblCurrentBalance.Text = "Current Balance:";
            // 
            // lblTotalAssessment
            // 
            lblTotalAssessment.AutoSize = true;
            lblTotalAssessment.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalAssessment.ForeColor = Color.Black;
            lblTotalAssessment.Location = new Point(530, 124);
            lblTotalAssessment.Name = "lblTotalAssessment";
            lblTotalAssessment.Size = new Size(174, 28);
            lblTotalAssessment.TabIndex = 2;
            lblTotalAssessment.Text = "Total Assessment:";
            // 
            // lblStudentName
            // 
            lblStudentName.AutoSize = true;
            lblStudentName.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStudentName.ForeColor = Color.Black;
            lblStudentName.Location = new Point(29, 162);
            lblStudentName.Name = "lblStudentName";
            lblStudentName.Size = new Size(148, 28);
            lblStudentName.TabIndex = 1;
            lblStudentName.Text = "Student Name:";
            // 
            // lblStudentID
            // 
            lblStudentID.AutoSize = true;
            lblStudentID.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStudentID.ForeColor = Color.Black;
            lblStudentID.Location = new Point(29, 124);
            lblStudentID.Name = "lblStudentID";
            lblStudentID.Size = new Size(114, 28);
            lblStudentID.TabIndex = 0;
            lblStudentID.Text = "Student ID:";
            // 
            // txtCashTendered
            // 
            txtCashTendered.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCashTendered.Location = new Point(687, 245);
            txtCashTendered.Margin = new Padding(3, 2, 3, 2);
            txtCashTendered.Name = "txtCashTendered";
            txtCashTendered.Size = new Size(218, 34);
            txtCashTendered.TabIndex = 32;
            txtCashTendered.TextAlign = HorizontalAlignment.Right;
            txtCashTendered.TextChanged += txtCashTendered_TextChanged;
            // 
            // labelChange
            // 
            labelChange.AutoSize = true;
            labelChange.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelChange.ForeColor = Color.Black;
            labelChange.Location = new Point(530, 298);
            labelChange.Name = "labelChange";
            labelChange.Size = new Size(86, 28);
            labelChange.TabIndex = 33;
            labelChange.Text = "Change:";
            // 
            // lblChange
            // 
            lblChange.AutoSize = true;
            lblChange.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblChange.ForeColor = Color.Black;
            lblChange.Location = new Point(640, 298);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(62, 28);
            lblChange.TabIndex = 34;
            lblChange.Text = "₱0.00";
            lblChange.TextAlign = ContentAlignment.MiddleRight;
            // 
            // Column1
            // 
            Column1.HeaderText = "Name";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // Column2
            // 
            Column2.HeaderText = "Grade";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            // 
            // Column3
            // 
            Column3.HeaderText = "Section";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            // 
            // Column4
            // 
            Column4.HeaderText = "Date";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            // 
            // Column5
            // 
            Column5.HeaderText = "Payment Mode";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.ReadOnly = true;
            // 
            // Column6
            // 
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
            Column6.DefaultCellStyle = dataGridViewCellStyle2;
            Column6.HeaderText = "Amount Paid";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            Column6.ReadOnly = true;
            // 
            // Column7
            // 
            Column7.HeaderText = "Receipt ID";
            Column7.MinimumWidth = 6;
            Column7.Name = "Column7";
            Column7.ReadOnly = true;
            // 
            // PaymentandCashieringForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1199, 562);
            Controls.Add(panel3);
            ForeColor = Color.Black;
            Margin = new Padding(3, 2, 3, 2);
            Name = "PaymentandCashieringForm";
            Text = "PaymentandCashieringForm";
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel3;
        private Label lblStudentID;
        private Label lblCurrentBalance;
        private Label lblTotalAssessment;
        private Label lblStudentName;
        private Label label6;
        private Label lblPaymentDate;
        private Label lblPaymentMethod;
        private Label lblPaymentAmount;
        private ComboBox cmbPaymentMethod;
        private Label lblRemaining;
        private TextBox txtPaymentAmount;
        private Label lblBalance;
        private Label lblAssessment;
        private Label lblName;
        private Label lblID;
        private Label label12;
        private Button btnSearchID;
        private TextBox txtSearchStudent;
        private Label lblSearch;
        private Button btnConfirm;
        private Label lblSection;
        private Label LabelSection;
        private Button btnClear;
        private DateTimePicker dtpPayment;
        private Label lblPaid;
        private Label label1;
        private DataGridView dataGridView1;
        private Label lblReceipt;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label lblPaymentPlanInfo;
        private Label lblCashTenderedLabel;
        private TextBox txtCashTendered;
        private Label labelChange;
        private Label lblChange;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
    }
}