
namespace RehabSystem
{
    partial class frmStatuses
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
            this.components = new System.ComponentModel.Container();
            this.tcStatuses = new System.Windows.Forms.TabControl();
            this.tpAdd = new System.Windows.Forms.TabPage();
            this.gbPrescription = new System.Windows.Forms.GroupBox();
            this.rdoResolvedClosed = new System.Windows.Forms.RadioButton();
            this.rdoEscalatedUrgent = new System.Windows.Forms.RadioButton();
            this.rdoPendingFollowup = new System.Windows.Forms.RadioButton();
            this.rdoReferred = new System.Windows.Forms.RadioButton();
            this.rdoUnderInves = new System.Windows.Forms.RadioButton();
            this.rdoOpen = new System.Windows.Forms.RadioButton();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.dgvInformation = new System.Windows.Forms.DataGridView();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbStageProg = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbVictimID = new System.Windows.Forms.ComboBox();
            this.btnAddStatus = new System.Windows.Forms.Button();
            this.lnkHomeAdd = new System.Windows.Forms.LinkLabel();
            this.tpUpdate = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rdoResolvedClosed2 = new System.Windows.Forms.RadioButton();
            this.rdoEscalatedUrgent2 = new System.Windows.Forms.RadioButton();
            this.rdoPendingFollowup2 = new System.Windows.Forms.RadioButton();
            this.rdoReferred2 = new System.Windows.Forms.RadioButton();
            this.rdoUnderInves2 = new System.Windows.Forms.RadioButton();
            this.rdoOpen2 = new System.Windows.Forms.RadioButton();
            this.label15 = new System.Windows.Forms.Label();
            this.cmbStatusID_Update = new System.Windows.Forms.ComboBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txtSearchCaseStatus = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.lnkHomeUpdate = new System.Windows.Forms.LinkLabel();
            this.label9 = new System.Windows.Forms.Label();
            this.cmbProgress_Update = new System.Windows.Forms.ComboBox();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.dgvViewUpdatedStatus = new System.Windows.Forms.DataGridView();
            this.tpDelete = new System.Windows.Forms.TabPage();
            this.txtSearchCase_Delete = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.btnStatusDelete = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.dgvDisplayDelete = new System.Windows.Forms.DataGridView();
            this.label11 = new System.Windows.Forms.Label();
            this.cmbStatusId = new System.Windows.Forms.ComboBox();
            this.lnkHopeDelete = new System.Windows.Forms.LinkLabel();
            this.tltHomePage = new System.Windows.Forms.ToolTip(this.components);
            this.tltAddStatus = new System.Windows.Forms.ToolTip(this.components);
            this.tltViewInfo = new System.Windows.Forms.ToolTip(this.components);
            this.tcStatuses.SuspendLayout();
            this.tpAdd.SuspendLayout();
            this.gbPrescription.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInformation)).BeginInit();
            this.tpUpdate.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvViewUpdatedStatus)).BeginInit();
            this.tpDelete.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDisplayDelete)).BeginInit();
            this.SuspendLayout();
            // 
            // tcStatuses
            // 
            this.tcStatuses.Controls.Add(this.tpAdd);
            this.tcStatuses.Controls.Add(this.tpUpdate);
            this.tcStatuses.Controls.Add(this.tpDelete);
            this.tcStatuses.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tcStatuses.Location = new System.Drawing.Point(1, 0);
            this.tcStatuses.Name = "tcStatuses";
            this.tcStatuses.SelectedIndex = 0;
            this.tcStatuses.Size = new System.Drawing.Size(967, 648);
            this.tcStatuses.TabIndex = 0;
            this.tltHomePage.SetToolTip(this.tcStatuses, "CLICK ALT + H:\r\n\r\nTo go to the home page;\r\nPLEASE NOTE! Clicking the home page, u" +
        "nsaved information\r\nmay be lost\r\n");
            // 
            // tpAdd
            // 
            this.tpAdd.AutoScroll = true;
            this.tpAdd.BackColor = System.Drawing.Color.Silver;
            this.tpAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tpAdd.Controls.Add(this.gbPrescription);
            this.tpAdd.Controls.Add(this.txtSearch);
            this.tpAdd.Controls.Add(this.lblSearch);
            this.tpAdd.Controls.Add(this.label5);
            this.tpAdd.Controls.Add(this.dgvInformation);
            this.tpAdd.Controls.Add(this.label4);
            this.tpAdd.Controls.Add(this.cmbStageProg);
            this.tpAdd.Controls.Add(this.label1);
            this.tpAdd.Controls.Add(this.cmbVictimID);
            this.tpAdd.Controls.Add(this.btnAddStatus);
            this.tpAdd.Controls.Add(this.lnkHomeAdd);
            this.tpAdd.Location = new System.Drawing.Point(4, 22);
            this.tpAdd.Name = "tpAdd";
            this.tpAdd.Padding = new System.Windows.Forms.Padding(3);
            this.tpAdd.Size = new System.Drawing.Size(959, 622);
            this.tpAdd.TabIndex = 0;
            this.tpAdd.Text = "Add Status";
            this.tpAdd.Click += new System.EventHandler(this.tpAdd_Click);
            // 
            // gbPrescription
            // 
            this.gbPrescription.Controls.Add(this.rdoResolvedClosed);
            this.gbPrescription.Controls.Add(this.rdoEscalatedUrgent);
            this.gbPrescription.Controls.Add(this.rdoPendingFollowup);
            this.gbPrescription.Controls.Add(this.rdoReferred);
            this.gbPrescription.Controls.Add(this.rdoUnderInves);
            this.gbPrescription.Controls.Add(this.rdoOpen);
            this.gbPrescription.Location = new System.Drawing.Point(10, 432);
            this.gbPrescription.Margin = new System.Windows.Forms.Padding(2);
            this.gbPrescription.Name = "gbPrescription";
            this.gbPrescription.Padding = new System.Windows.Forms.Padding(2);
            this.gbPrescription.Size = new System.Drawing.Size(150, 163);
            this.gbPrescription.TabIndex = 61;
            this.gbPrescription.TabStop = false;
            this.gbPrescription.Text = "Prescription";
            // 
            // rdoResolvedClosed
            // 
            this.rdoResolvedClosed.AutoSize = true;
            this.rdoResolvedClosed.Location = new System.Drawing.Point(4, 130);
            this.rdoResolvedClosed.Margin = new System.Windows.Forms.Padding(2);
            this.rdoResolvedClosed.Name = "rdoResolvedClosed";
            this.rdoResolvedClosed.Size = new System.Drawing.Size(130, 17);
            this.rdoResolvedClosed.TabIndex = 5;
            this.rdoResolvedClosed.TabStop = true;
            this.rdoResolvedClosed.Text = "Resolved / Closed";
            this.rdoResolvedClosed.UseVisualStyleBackColor = true;
            // 
            // rdoEscalatedUrgent
            // 
            this.rdoEscalatedUrgent.AutoSize = true;
            this.rdoEscalatedUrgent.Location = new System.Drawing.Point(5, 106);
            this.rdoEscalatedUrgent.Margin = new System.Windows.Forms.Padding(2);
            this.rdoEscalatedUrgent.Name = "rdoEscalatedUrgent";
            this.rdoEscalatedUrgent.Size = new System.Drawing.Size(133, 17);
            this.rdoEscalatedUrgent.TabIndex = 4;
            this.rdoEscalatedUrgent.TabStop = true;
            this.rdoEscalatedUrgent.Text = "Escalated / Urgent";
            this.rdoEscalatedUrgent.UseVisualStyleBackColor = true;
            // 
            // rdoPendingFollowup
            // 
            this.rdoPendingFollowup.AutoSize = true;
            this.rdoPendingFollowup.Location = new System.Drawing.Point(4, 84);
            this.rdoPendingFollowup.Margin = new System.Windows.Forms.Padding(2);
            this.rdoPendingFollowup.Name = "rdoPendingFollowup";
            this.rdoPendingFollowup.Size = new System.Drawing.Size(129, 17);
            this.rdoPendingFollowup.TabIndex = 3;
            this.rdoPendingFollowup.TabStop = true;
            this.rdoPendingFollowup.Text = "Pending Follow-up";
            this.rdoPendingFollowup.UseVisualStyleBackColor = true;
            this.rdoPendingFollowup.CheckedChanged += new System.EventHandler(this.rdoPendingFollowup_CheckedChanged);
            // 
            // rdoReferred
            // 
            this.rdoReferred.AutoSize = true;
            this.rdoReferred.Location = new System.Drawing.Point(5, 63);
            this.rdoReferred.Margin = new System.Windows.Forms.Padding(2);
            this.rdoReferred.Name = "rdoReferred";
            this.rdoReferred.Size = new System.Drawing.Size(74, 17);
            this.rdoReferred.TabIndex = 2;
            this.rdoReferred.TabStop = true;
            this.rdoReferred.Text = "Referred";
            this.rdoReferred.UseVisualStyleBackColor = true;
            // 
            // rdoUnderInves
            // 
            this.rdoUnderInves.AutoSize = true;
            this.rdoUnderInves.Location = new System.Drawing.Point(5, 41);
            this.rdoUnderInves.Margin = new System.Windows.Forms.Padding(2);
            this.rdoUnderInves.Name = "rdoUnderInves";
            this.rdoUnderInves.Size = new System.Drawing.Size(136, 17);
            this.rdoUnderInves.TabIndex = 1;
            this.rdoUnderInves.TabStop = true;
            this.rdoUnderInves.Text = "Under Investigation";
            this.rdoUnderInves.UseVisualStyleBackColor = true;
            // 
            // rdoOpen
            // 
            this.rdoOpen.AutoSize = true;
            this.rdoOpen.Location = new System.Drawing.Point(5, 19);
            this.rdoOpen.Margin = new System.Windows.Forms.Padding(2);
            this.rdoOpen.Name = "rdoOpen";
            this.rdoOpen.Size = new System.Drawing.Size(55, 17);
            this.rdoOpen.TabIndex = 0;
            this.rdoOpen.TabStop = true;
            this.rdoOpen.Text = "Open";
            this.rdoOpen.UseVisualStyleBackColor = true;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(799, 35);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(148, 20);
            this.txtSearch.TabIndex = 60;
            this.tltViewInfo.SetToolTip(this.txtSearch, "Search case by Progress Stage");
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.lblSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearch.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblSearch.Location = new System.Drawing.Point(796, 16);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(116, 16);
            this.lblSearch.TabIndex = 59;
            this.lblSearch.Text = "Search Case ID";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(7, 48);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(145, 16);
            this.label5.TabIndex = 55;
            this.label5.Text = "Information Display:";
            // 
            // dgvInformation
            // 
            this.dgvInformation.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInformation.Location = new System.Drawing.Point(7, 64);
            this.dgvInformation.Name = "dgvInformation";
            this.dgvInformation.RowHeadersWidth = 51;
            this.dgvInformation.Size = new System.Drawing.Size(940, 169);
            this.dgvInformation.TabIndex = 53;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(6, 379);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(152, 24);
            this.label4.TabIndex = 51;
            this.label4.Text = "Progress Stage";
            // 
            // cmbStageProg
            // 
            this.cmbStageProg.FormattingEnabled = true;
            this.cmbStageProg.Items.AddRange(new object[] {
            "Crisis / Shock",
            "Denial / Avoidance",
            "Intrusion / Struggle",
            "Acknowledgement / Confrontation",
            "Processing / Working Through",
            "Reconstruction / Rebuilding",
            "Integration / Healing"});
            this.cmbStageProg.Location = new System.Drawing.Point(10, 406);
            this.cmbStageProg.Name = "cmbStageProg";
            this.cmbStageProg.Size = new System.Drawing.Size(161, 21);
            this.cmbStageProg.TabIndex = 49;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(6, 252);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 24);
            this.label1.TabIndex = 47;
            this.label1.Text = "Victim ID";
            // 
            // cmbVictimID
            // 
            this.cmbVictimID.FormattingEnabled = true;
            this.cmbVictimID.Location = new System.Drawing.Point(10, 279);
            this.cmbVictimID.Name = "cmbVictimID";
            this.cmbVictimID.Size = new System.Drawing.Size(65, 21);
            this.cmbVictimID.TabIndex = 45;
            this.cmbVictimID.SelectedIndexChanged += new System.EventHandler(this.cmbVictimID_SelectedIndexChanged);
            // 
            // btnAddStatus
            // 
            this.btnAddStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnAddStatus.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnAddStatus.Font = new System.Drawing.Font("Arial Black", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddStatus.Location = new System.Drawing.Point(679, 539);
            this.btnAddStatus.Name = "btnAddStatus";
            this.btnAddStatus.Size = new System.Drawing.Size(115, 45);
            this.btnAddStatus.TabIndex = 44;
            this.btnAddStatus.Text = "Add Status";
            this.btnAddStatus.UseVisualStyleBackColor = false;
            this.btnAddStatus.Click += new System.EventHandler(this.btnAddStatus_Click);
            // 
            // lnkHomeAdd
            // 
            this.lnkHomeAdd.AutoSize = true;
            this.lnkHomeAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.lnkHomeAdd.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lnkHomeAdd.DisabledLinkColor = System.Drawing.Color.Silver;
            this.lnkHomeAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lnkHomeAdd.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.lnkHomeAdd.LinkColor = System.Drawing.Color.Black;
            this.lnkHomeAdd.Location = new System.Drawing.Point(6, 14);
            this.lnkHomeAdd.Name = "lnkHomeAdd";
            this.lnkHomeAdd.Size = new System.Drawing.Size(51, 18);
            this.lnkHomeAdd.TabIndex = 8;
            this.lnkHomeAdd.TabStop = true;
            this.lnkHomeAdd.Text = "&Home";
            this.tltHomePage.SetToolTip(this.lnkHomeAdd, "CLICK ALT + H:\r\n\r\nTo go to the home page;\r\nPLEASE NOTE! Clicking the home page, u" +
        "nsaved information\r\nmay be lost");
            this.lnkHomeAdd.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkDeleteHome_LinkClicked);
            // 
            // tpUpdate
            // 
            this.tpUpdate.BackColor = System.Drawing.Color.Gainsboro;
            this.tpUpdate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tpUpdate.Controls.Add(this.groupBox1);
            this.tpUpdate.Controls.Add(this.label15);
            this.tpUpdate.Controls.Add(this.cmbStatusID_Update);
            this.tpUpdate.Controls.Add(this.label14);
            this.tpUpdate.Controls.Add(this.txtSearchCaseStatus);
            this.tpUpdate.Controls.Add(this.label12);
            this.tpUpdate.Controls.Add(this.lnkHomeUpdate);
            this.tpUpdate.Controls.Add(this.label9);
            this.tpUpdate.Controls.Add(this.cmbProgress_Update);
            this.tpUpdate.Controls.Add(this.btnUpdate);
            this.tpUpdate.Controls.Add(this.dgvViewUpdatedStatus);
            this.tpUpdate.Location = new System.Drawing.Point(4, 22);
            this.tpUpdate.Name = "tpUpdate";
            this.tpUpdate.Padding = new System.Windows.Forms.Padding(3);
            this.tpUpdate.Size = new System.Drawing.Size(959, 622);
            this.tpUpdate.TabIndex = 1;
            this.tpUpdate.Text = "Update Status";
            this.tpUpdate.Click += new System.EventHandler(this.tpUpdate_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rdoResolvedClosed2);
            this.groupBox1.Controls.Add(this.rdoEscalatedUrgent2);
            this.groupBox1.Controls.Add(this.rdoPendingFollowup2);
            this.groupBox1.Controls.Add(this.rdoReferred2);
            this.groupBox1.Controls.Add(this.rdoUnderInves2);
            this.groupBox1.Controls.Add(this.rdoOpen2);
            this.groupBox1.Location = new System.Drawing.Point(5, 418);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(204, 176);
            this.groupBox1.TabIndex = 73;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Prescription";
            // 
            // rdoResolvedClosed2
            // 
            this.rdoResolvedClosed2.AutoSize = true;
            this.rdoResolvedClosed2.Location = new System.Drawing.Point(4, 130);
            this.rdoResolvedClosed2.Margin = new System.Windows.Forms.Padding(2);
            this.rdoResolvedClosed2.Name = "rdoResolvedClosed2";
            this.rdoResolvedClosed2.Size = new System.Drawing.Size(130, 17);
            this.rdoResolvedClosed2.TabIndex = 5;
            this.rdoResolvedClosed2.TabStop = true;
            this.rdoResolvedClosed2.Text = "Resolved / Closed";
            this.rdoResolvedClosed2.UseVisualStyleBackColor = true;
            // 
            // rdoEscalatedUrgent2
            // 
            this.rdoEscalatedUrgent2.AutoSize = true;
            this.rdoEscalatedUrgent2.Location = new System.Drawing.Point(5, 106);
            this.rdoEscalatedUrgent2.Margin = new System.Windows.Forms.Padding(2);
            this.rdoEscalatedUrgent2.Name = "rdoEscalatedUrgent2";
            this.rdoEscalatedUrgent2.Size = new System.Drawing.Size(133, 17);
            this.rdoEscalatedUrgent2.TabIndex = 4;
            this.rdoEscalatedUrgent2.TabStop = true;
            this.rdoEscalatedUrgent2.Text = "Escalated / Urgent";
            this.rdoEscalatedUrgent2.UseVisualStyleBackColor = true;
            // 
            // rdoPendingFollowup2
            // 
            this.rdoPendingFollowup2.AutoSize = true;
            this.rdoPendingFollowup2.Location = new System.Drawing.Point(4, 84);
            this.rdoPendingFollowup2.Margin = new System.Windows.Forms.Padding(2);
            this.rdoPendingFollowup2.Name = "rdoPendingFollowup2";
            this.rdoPendingFollowup2.Size = new System.Drawing.Size(129, 17);
            this.rdoPendingFollowup2.TabIndex = 3;
            this.rdoPendingFollowup2.TabStop = true;
            this.rdoPendingFollowup2.Text = "Pending Follow-up";
            this.rdoPendingFollowup2.UseVisualStyleBackColor = true;
            // 
            // rdoReferred2
            // 
            this.rdoReferred2.AutoSize = true;
            this.rdoReferred2.Location = new System.Drawing.Point(5, 63);
            this.rdoReferred2.Margin = new System.Windows.Forms.Padding(2);
            this.rdoReferred2.Name = "rdoReferred2";
            this.rdoReferred2.Size = new System.Drawing.Size(74, 17);
            this.rdoReferred2.TabIndex = 2;
            this.rdoReferred2.TabStop = true;
            this.rdoReferred2.Text = "Referred";
            this.rdoReferred2.UseVisualStyleBackColor = true;
            // 
            // rdoUnderInves2
            // 
            this.rdoUnderInves2.AutoSize = true;
            this.rdoUnderInves2.Location = new System.Drawing.Point(5, 41);
            this.rdoUnderInves2.Margin = new System.Windows.Forms.Padding(2);
            this.rdoUnderInves2.Name = "rdoUnderInves2";
            this.rdoUnderInves2.Size = new System.Drawing.Size(136, 17);
            this.rdoUnderInves2.TabIndex = 1;
            this.rdoUnderInves2.TabStop = true;
            this.rdoUnderInves2.Text = "Under Investigation";
            this.rdoUnderInves2.UseVisualStyleBackColor = true;
            // 
            // rdoOpen2
            // 
            this.rdoOpen2.AutoSize = true;
            this.rdoOpen2.Location = new System.Drawing.Point(5, 19);
            this.rdoOpen2.Margin = new System.Windows.Forms.Padding(2);
            this.rdoOpen2.Name = "rdoOpen2";
            this.rdoOpen2.Size = new System.Drawing.Size(55, 17);
            this.rdoOpen2.TabIndex = 0;
            this.rdoOpen2.TabStop = true;
            this.rdoOpen2.Text = "Open";
            this.rdoOpen2.UseVisualStyleBackColor = true;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(7, 290);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(91, 24);
            this.label15.TabIndex = 72;
            this.label15.Text = "Status ID\r\n";
            // 
            // cmbStatusID_Update
            // 
            this.cmbStatusID_Update.FormattingEnabled = true;
            this.cmbStatusID_Update.Items.AddRange(new object[] {
            "Case Reported",
            "Statement Taken",
            "Counselling Scheduled",
            "Legal Action in Process",
            "Case Resolved"});
            this.cmbStatusID_Update.Location = new System.Drawing.Point(11, 316);
            this.cmbStatusID_Update.Name = "cmbStatusID_Update";
            this.cmbStatusID_Update.Size = new System.Drawing.Size(75, 21);
            this.cmbStatusID_Update.TabIndex = 71;
            this.cmbStatusID_Update.SelectedIndexChanged += new System.EventHandler(this.cmbStatusID_Update_SelectedIndexChanged);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(7, 58);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(141, 16);
            this.label14.TabIndex = 70;
            this.label14.Text = "Information Display";
            // 
            // txtSearchCaseStatus
            // 
            this.txtSearchCaseStatus.Location = new System.Drawing.Point(802, 58);
            this.txtSearchCaseStatus.Name = "txtSearchCaseStatus";
            this.txtSearchCaseStatus.Size = new System.Drawing.Size(148, 20);
            this.txtSearchCaseStatus.TabIndex = 69;
            this.tltViewInfo.SetToolTip(this.txtSearchCaseStatus, "Search Status by the progress stage\r\n");
            this.txtSearchCaseStatus.TextChanged += new System.EventHandler(this.txtSearchCaseStatus_TextChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label12.Location = new System.Drawing.Point(799, 39);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(116, 16);
            this.label12.TabIndex = 68;
            this.label12.Text = "Search Case ID";
            // 
            // lnkHomeUpdate
            // 
            this.lnkHomeUpdate.AutoSize = true;
            this.lnkHomeUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.lnkHomeUpdate.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lnkHomeUpdate.DisabledLinkColor = System.Drawing.Color.Silver;
            this.lnkHomeUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lnkHomeUpdate.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.lnkHomeUpdate.LinkColor = System.Drawing.Color.Black;
            this.lnkHomeUpdate.Location = new System.Drawing.Point(8, 15);
            this.lnkHomeUpdate.Name = "lnkHomeUpdate";
            this.lnkHomeUpdate.Size = new System.Drawing.Size(51, 18);
            this.lnkHomeUpdate.TabIndex = 67;
            this.lnkHomeUpdate.TabStop = true;
            this.lnkHomeUpdate.Text = "&Home";
            this.tltHomePage.SetToolTip(this.lnkHomeUpdate, "CLICK ALT + H:\r\n\r\nTo go to the home page;\r\nPLEASE NOTE! Clicking the home page, u" +
        "nsaved information\r\nmay be lost\r\n");
            this.lnkHomeUpdate.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(7, 357);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(152, 24);
            this.label9.TabIndex = 61;
            this.label9.Text = "Progress Stage";
            // 
            // cmbProgress_Update
            // 
            this.cmbProgress_Update.FormattingEnabled = true;
            this.cmbProgress_Update.Items.AddRange(new object[] {
            "Crisis / Shock",
            "Denial / Avoidance",
            "Intrusion / Struggle",
            "Acknowledgement / Confrontation",
            "Processing / Working Through",
            "Reconstruction / Rebuilding",
            "Integration / Healing"});
            this.cmbProgress_Update.Location = new System.Drawing.Point(11, 384);
            this.cmbProgress_Update.Name = "cmbProgress_Update";
            this.cmbProgress_Update.Size = new System.Drawing.Size(161, 21);
            this.cmbProgress_Update.TabIndex = 60;
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnUpdate.Font = new System.Drawing.Font("Arial Black", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Location = new System.Drawing.Point(817, 549);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(115, 45);
            this.btnUpdate.TabIndex = 59;
            this.btnUpdate.Text = "&Update";
            this.tltAddStatus.SetToolTip(this.btnUpdate, "CLICK ALT + U:\r\n\r\nTo Update the Status\r\n");
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // dgvViewUpdatedStatus
            // 
            this.dgvViewUpdatedStatus.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvViewUpdatedStatus.Location = new System.Drawing.Point(9, 79);
            this.dgvViewUpdatedStatus.Name = "dgvViewUpdatedStatus";
            this.dgvViewUpdatedStatus.RowHeadersWidth = 51;
            this.dgvViewUpdatedStatus.Size = new System.Drawing.Size(941, 198);
            this.dgvViewUpdatedStatus.TabIndex = 0;
            // 
            // tpDelete
            // 
            this.tpDelete.BackColor = System.Drawing.SystemColors.ControlLight;
            this.tpDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tpDelete.Controls.Add(this.txtSearchCase_Delete);
            this.tpDelete.Controls.Add(this.label13);
            this.tpDelete.Controls.Add(this.btnStatusDelete);
            this.tpDelete.Controls.Add(this.label10);
            this.tpDelete.Controls.Add(this.dgvDisplayDelete);
            this.tpDelete.Controls.Add(this.label11);
            this.tpDelete.Controls.Add(this.cmbStatusId);
            this.tpDelete.Controls.Add(this.lnkHopeDelete);
            this.tpDelete.Location = new System.Drawing.Point(4, 22);
            this.tpDelete.Name = "tpDelete";
            this.tpDelete.Size = new System.Drawing.Size(959, 622);
            this.tpDelete.TabIndex = 2;
            this.tpDelete.Text = "Delete Status";
            // 
            // txtSearchCase_Delete
            // 
            this.txtSearchCase_Delete.Location = new System.Drawing.Point(803, 46);
            this.txtSearchCase_Delete.Name = "txtSearchCase_Delete";
            this.txtSearchCase_Delete.Size = new System.Drawing.Size(148, 20);
            this.txtSearchCase_Delete.TabIndex = 63;
            this.tltViewInfo.SetToolTip(this.txtSearchCase_Delete, "Search case by progress stage");
            this.txtSearchCase_Delete.TextChanged += new System.EventHandler(this.txtSearchCase_Delete_TextChanged);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label13.Location = new System.Drawing.Point(800, 27);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(116, 16);
            this.label13.TabIndex = 62;
            this.label13.Text = "Search Case ID";
            // 
            // btnStatusDelete
            // 
            this.btnStatusDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnStatusDelete.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnStatusDelete.Font = new System.Drawing.Font("Arial Black", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStatusDelete.Location = new System.Drawing.Point(13, 397);
            this.btnStatusDelete.Name = "btnStatusDelete";
            this.btnStatusDelete.Size = new System.Drawing.Size(115, 45);
            this.btnStatusDelete.TabIndex = 61;
            this.btnStatusDelete.Text = "&Delete";
            this.tltAddStatus.SetToolTip(this.btnStatusDelete, "CLICK ALT + D:\r\n\r\nTo Delete the Status by its ID\r\nPLEASE NOTE! Clicking the Delet" +
        "e button will delete the\r\nthe Status of the selected ID");
            this.btnStatusDelete.UseVisualStyleBackColor = false;
            this.btnStatusDelete.Click += new System.EventHandler(this.btnStatusDelete_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(7, 50);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(145, 16);
            this.label10.TabIndex = 60;
            this.label10.Text = "Information Display:";
            // 
            // dgvDisplayDelete
            // 
            this.dgvDisplayDelete.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDisplayDelete.Location = new System.Drawing.Point(10, 69);
            this.dgvDisplayDelete.Name = "dgvDisplayDelete";
            this.dgvDisplayDelete.RowHeadersWidth = 51;
            this.dgvDisplayDelete.Size = new System.Drawing.Size(940, 169);
            this.dgvDisplayDelete.TabIndex = 59;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(9, 257);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(109, 24);
            this.label11.TabIndex = 58;
            this.label11.Text = "Statuse ID:";
            // 
            // cmbStatusId
            // 
            this.cmbStatusId.FormattingEnabled = true;
            this.cmbStatusId.Location = new System.Drawing.Point(13, 284);
            this.cmbStatusId.Name = "cmbStatusId";
            this.cmbStatusId.Size = new System.Drawing.Size(79, 21);
            this.cmbStatusId.TabIndex = 57;
            this.cmbStatusId.SelectedIndexChanged += new System.EventHandler(this.cmbStatusId_SelectedIndexChanged);
            // 
            // lnkHopeDelete
            // 
            this.lnkHopeDelete.AutoSize = true;
            this.lnkHopeDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.lnkHopeDelete.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lnkHopeDelete.DisabledLinkColor = System.Drawing.Color.Silver;
            this.lnkHopeDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lnkHopeDelete.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.lnkHopeDelete.LinkColor = System.Drawing.Color.Black;
            this.lnkHopeDelete.Location = new System.Drawing.Point(15, 15);
            this.lnkHopeDelete.Name = "lnkHopeDelete";
            this.lnkHopeDelete.Size = new System.Drawing.Size(51, 18);
            this.lnkHopeDelete.TabIndex = 9;
            this.lnkHopeDelete.TabStop = true;
            this.lnkHopeDelete.Text = "&Home";
            this.lnkHopeDelete.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel2_LinkClicked);
            // 
            // frmStatuses
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(967, 619);
            this.Controls.Add(this.tcStatuses);
            this.Name = "frmStatuses";
            this.Text = "Statuses";
            this.Load += new System.EventHandler(this.frmStatuses_Load);
            this.tcStatuses.ResumeLayout(false);
            this.tpAdd.ResumeLayout(false);
            this.tpAdd.PerformLayout();
            this.gbPrescription.ResumeLayout(false);
            this.gbPrescription.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInformation)).EndInit();
            this.tpUpdate.ResumeLayout(false);
            this.tpUpdate.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvViewUpdatedStatus)).EndInit();
            this.tpDelete.ResumeLayout(false);
            this.tpDelete.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDisplayDelete)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tcStatuses;
        private System.Windows.Forms.TabPage tpAdd;
        private System.Windows.Forms.TabPage tpUpdate;
        private System.Windows.Forms.TabPage tpDelete;
        private System.Windows.Forms.LinkLabel lnkHomeAdd;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView dgvInformation;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbStageProg;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbVictimID;
        private System.Windows.Forms.Button btnAddStatus;
        private System.Windows.Forms.LinkLabel lnkHomeUpdate;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cmbProgress_Update;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.DataGridView dgvViewUpdatedStatus;
        private System.Windows.Forms.LinkLabel lnkHopeDelete;
        private System.Windows.Forms.Button btnStatusDelete;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DataGridView dgvDisplayDelete;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cmbStatusId;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtSearchCaseStatus;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtSearchCase_Delete;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ToolTip tltHomePage;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.ComboBox cmbStatusID_Update;
        private System.Windows.Forms.ToolTip tltAddStatus;
        private System.Windows.Forms.ToolTip tltViewInfo;
        private System.Windows.Forms.GroupBox gbPrescription;
        private System.Windows.Forms.RadioButton rdoResolvedClosed;
        private System.Windows.Forms.RadioButton rdoEscalatedUrgent;
        private System.Windows.Forms.RadioButton rdoPendingFollowup;
        private System.Windows.Forms.RadioButton rdoReferred;
        private System.Windows.Forms.RadioButton rdoUnderInves;
        private System.Windows.Forms.RadioButton rdoOpen;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rdoResolvedClosed2;
        private System.Windows.Forms.RadioButton rdoEscalatedUrgent2;
        private System.Windows.Forms.RadioButton rdoPendingFollowup2;
        private System.Windows.Forms.RadioButton rdoReferred2;
        private System.Windows.Forms.RadioButton rdoUnderInves2;
        private System.Windows.Forms.RadioButton rdoOpen2;
    }
}