
namespace RehabSystem
{
    partial class RequestReportFrm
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
            this.lblreport = new System.Windows.Forms.Label();
            this.dgvVictims = new System.Windows.Forms.DataGridView();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblstatus = new System.Windows.Forms.Label();
            this.btnPDF = new System.Windows.Forms.Button();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.gbxReportType = new System.Windows.Forms.GroupBox();
            this.rbnCaseReport = new System.Windows.Forms.RadioButton();
            this.rbnStatusReport = new System.Windows.Forms.RadioButton();
            this.cmbCaseReport = new System.Windows.Forms.ComboBox();
            this.lblCaseReport = new System.Windows.Forms.Label();
            this.lblTotalReport = new System.Windows.Forms.Label();
            this.lblTotalOut = new System.Windows.Forms.Label();
            this.lblSearchReport = new System.Windows.Forms.Label();
            this.txtFilterReport = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVictims)).BeginInit();
            this.gbxReportType.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblreport
            // 
            this.lblreport.AutoSize = true;
            this.lblreport.Font = new System.Drawing.Font("Microsoft Sans Serif", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblreport.Location = new System.Drawing.Point(198, 15);
            this.lblreport.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblreport.Name = "lblreport";
            this.lblreport.Size = new System.Drawing.Size(393, 44);
            this.lblreport.TabIndex = 0;
            this.lblreport.Text = "GBV Request Report";
            // 
            // dgvVictims
            // 
            this.dgvVictims.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVictims.Location = new System.Drawing.Point(15, 197);
            this.dgvVictims.Margin = new System.Windows.Forms.Padding(2);
            this.dgvVictims.Name = "dgvVictims";
            this.dgvVictims.RowHeadersWidth = 51;
            this.dgvVictims.RowTemplate.Height = 24;
            this.dgvVictims.Size = new System.Drawing.Size(622, 222);
            this.dgvVictims.TabIndex = 2;
            // 
            // cmbStatus
            // 
            this.cmbStatus.Enabled = false;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            "Crisis / Shock",
            "Denial / Avoidance",
            "Intrusion / Struggle",
            "Acknowledgement / Confrontation",
            "Processing / Working Through",
            "Reconstruction / Rebuilding",
            "Integration / Healing"});
            this.cmbStatus.Location = new System.Drawing.Point(626, 165);
            this.cmbStatus.Margin = new System.Windows.Forms.Padding(2);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(219, 21);
            this.cmbStatus.TabIndex = 4;
            this.cmbStatus.Visible = false;
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.cmbStatus_SelectedIndexChanged);
            // 
            // lblstatus
            // 
            this.lblstatus.AutoSize = true;
            this.lblstatus.Enabled = false;
            this.lblstatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblstatus.Location = new System.Drawing.Point(556, 165);
            this.lblstatus.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblstatus.Name = "lblstatus";
            this.lblstatus.Size = new System.Drawing.Size(61, 18);
            this.lblstatus.TabIndex = 5;
            this.lblstatus.Text = "Status:";
            this.lblstatus.Visible = false;
            // 
            // btnPDF
            // 
            this.btnPDF.Location = new System.Drawing.Point(352, 439);
            this.btnPDF.Margin = new System.Windows.Forms.Padding(2);
            this.btnPDF.Name = "btnPDF";
            this.btnPDF.Size = new System.Drawing.Size(98, 41);
            this.btnPDF.TabIndex = 6;
            this.btnPDF.Text = "Convert to PDF";
            this.btnPDF.UseVisualStyleBackColor = true;
            this.btnPDF.Click += new System.EventHandler(this.btnPDF_Click);
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.linkLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel1.ForeColor = System.Drawing.Color.Black;
            this.linkLabel1.Location = new System.Drawing.Point(12, 9);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(49, 16);
            this.linkLabel1.TabIndex = 10;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "H&ome";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // gbxReportType
            // 
            this.gbxReportType.Controls.Add(this.rbnCaseReport);
            this.gbxReportType.Controls.Add(this.rbnStatusReport);
            this.gbxReportType.Location = new System.Drawing.Point(15, 71);
            this.gbxReportType.Name = "gbxReportType";
            this.gbxReportType.Size = new System.Drawing.Size(200, 121);
            this.gbxReportType.TabIndex = 11;
            this.gbxReportType.TabStop = false;
            this.gbxReportType.Text = "Report Type";
            // 
            // rbnCaseReport
            // 
            this.rbnCaseReport.AutoSize = true;
            this.rbnCaseReport.Location = new System.Drawing.Point(7, 44);
            this.rbnCaseReport.Name = "rbnCaseReport";
            this.rbnCaseReport.Size = new System.Drawing.Size(74, 17);
            this.rbnCaseReport.TabIndex = 1;
            this.rbnCaseReport.TabStop = true;
            this.rbnCaseReport.Text = "GBV Case";
            this.rbnCaseReport.UseVisualStyleBackColor = true;
            this.rbnCaseReport.CheckedChanged += new System.EventHandler(this.rbnCaseReport_CheckedChanged);
            // 
            // rbnStatusReport
            // 
            this.rbnStatusReport.AutoSize = true;
            this.rbnStatusReport.Location = new System.Drawing.Point(7, 20);
            this.rbnStatusReport.Name = "rbnStatusReport";
            this.rbnStatusReport.Size = new System.Drawing.Size(55, 17);
            this.rbnStatusReport.TabIndex = 0;
            this.rbnStatusReport.TabStop = true;
            this.rbnStatusReport.Text = "Status";
            this.rbnStatusReport.UseVisualStyleBackColor = true;
            this.rbnStatusReport.CheckedChanged += new System.EventHandler(this.rbnStatusReport_CheckedChanged);
            // 
            // cmbCaseReport
            // 
            this.cmbCaseReport.Enabled = false;
            this.cmbCaseReport.FormattingEnabled = true;
            this.cmbCaseReport.Items.AddRange(new object[] {
            "Physical Violence",
            "Sexual Violence",
            "Psychological / Emotional Violence",
            "Economic / Financial Violence",
            "Harmful Traditional / Cultural Practices",
            "Digital / Online GBV (Cyberviolence)",
            "Structural / Institutional GBV"});
            this.cmbCaseReport.Location = new System.Drawing.Point(321, 162);
            this.cmbCaseReport.Name = "cmbCaseReport";
            this.cmbCaseReport.Size = new System.Drawing.Size(225, 21);
            this.cmbCaseReport.TabIndex = 12;
            this.cmbCaseReport.Visible = false;
            this.cmbCaseReport.SelectedIndexChanged += new System.EventHandler(this.cmbCaseReport_SelectedIndexChanged);
            // 
            // lblCaseReport
            // 
            this.lblCaseReport.AutoSize = true;
            this.lblCaseReport.Enabled = false;
            this.lblCaseReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCaseReport.Location = new System.Drawing.Point(224, 165);
            this.lblCaseReport.Name = "lblCaseReport";
            this.lblCaseReport.Size = new System.Drawing.Size(91, 18);
            this.lblCaseReport.TabIndex = 13;
            this.lblCaseReport.Text = "GBV Case:";
            this.lblCaseReport.Visible = false;
            // 
            // lblTotalReport
            // 
            this.lblTotalReport.AutoSize = true;
            this.lblTotalReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalReport.Location = new System.Drawing.Point(643, 197);
            this.lblTotalReport.Name = "lblTotalReport";
            this.lblTotalReport.Size = new System.Drawing.Size(51, 18);
            this.lblTotalReport.TabIndex = 14;
            this.lblTotalReport.Text = "Total:";
            // 
            // lblTotalOut
            // 
            this.lblTotalOut.AutoSize = true;
            this.lblTotalOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalOut.Location = new System.Drawing.Point(643, 227);
            this.lblTotalOut.Name = "lblTotalOut";
            this.lblTotalOut.Size = new System.Drawing.Size(0, 18);
            this.lblTotalOut.TabIndex = 15;
            // 
            // lblSearchReport
            // 
            this.lblSearchReport.AutoSize = true;
            this.lblSearchReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchReport.Location = new System.Drawing.Point(224, 127);
            this.lblSearchReport.Name = "lblSearchReport";
            this.lblSearchReport.Size = new System.Drawing.Size(66, 18);
            this.lblSearchReport.TabIndex = 16;
            this.lblSearchReport.Text = "Search:";
            this.lblSearchReport.Click += new System.EventHandler(this.lblSearchReport_Click);
            // 
            // txtFilterReport
            // 
            this.txtFilterReport.Location = new System.Drawing.Point(321, 127);
            this.txtFilterReport.Name = "txtFilterReport";
            this.txtFilterReport.Size = new System.Drawing.Size(225, 20);
            this.txtFilterReport.TabIndex = 17;
            this.txtFilterReport.TextChanged += new System.EventHandler(this.txtFilterReport_TextChanged);
            // 
            // RequestReportFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.ClientSize = new System.Drawing.Size(866, 496);
            this.Controls.Add(this.txtFilterReport);
            this.Controls.Add(this.lblSearchReport);
            this.Controls.Add(this.lblTotalOut);
            this.Controls.Add(this.lblTotalReport);
            this.Controls.Add(this.lblCaseReport);
            this.Controls.Add(this.cmbCaseReport);
            this.Controls.Add(this.gbxReportType);
            this.Controls.Add(this.linkLabel1);
            this.Controls.Add(this.btnPDF);
            this.Controls.Add(this.lblstatus);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.dgvVictims);
            this.Controls.Add(this.lblreport);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "RequestReportFrm";
            this.Text = "RequestReportFrm";
            this.Load += new System.EventHandler(this.RequestReportFrm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVictims)).EndInit();
            this.gbxReportType.ResumeLayout(false);
            this.gbxReportType.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblreport;
        private System.Windows.Forms.DataGridView dgvVictims;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblstatus;
        private System.Windows.Forms.Button btnPDF;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.GroupBox gbxReportType;
        private System.Windows.Forms.RadioButton rbnCaseReport;
        private System.Windows.Forms.RadioButton rbnStatusReport;
        private System.Windows.Forms.ComboBox cmbCaseReport;
        private System.Windows.Forms.Label lblCaseReport;
        private System.Windows.Forms.Label lblTotalReport;
        private System.Windows.Forms.Label lblTotalOut;
        private System.Windows.Forms.Label lblSearchReport;
        private System.Windows.Forms.TextBox txtFilterReport;
    }
}