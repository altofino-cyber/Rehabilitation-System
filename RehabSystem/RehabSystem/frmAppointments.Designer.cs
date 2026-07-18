
namespace RehabSystem
{
    partial class frmAppointments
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
            this.tbcAppointments = new System.Windows.Forms.TabControl();
            this.tpAddAppoin = new System.Windows.Forms.TabPage();
            this.label15 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.btnDisplay_Add = new System.Windows.Forms.Button();
            this.cmbCousellorID = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnBookings = new System.Windows.Forms.Button();
            this.cmbVictimId2 = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.txtSearch_Add = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.lnkHome_Delete = new System.Windows.Forms.LinkLabel();
            this.label1 = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.dgvAppointment = new System.Windows.Forms.DataGridView();
            this.tpUpdateAppoin = new System.Windows.Forms.TabPage();
            this.label17 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.cmbAppointment_Update = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.btnDisplay_Update = new System.Windows.Forms.Button();
            this.cmbCounsellor_Update = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.txtSearch_Update = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.lnkHome_Update = new System.Windows.Forms.LinkLabel();
            this.label8 = new System.Windows.Forms.Label();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.dgvDisplay_Update = new System.Windows.Forms.DataGridView();
            this.tpDeleteAppoin = new System.Windows.Forms.TabPage();
            this.cmbAppointmentId_Delete = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnDisplay_Delete = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.txtSearch_Delete = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.dgvDisplay_Delete = new System.Windows.Forms.DataGridView();
            this.tltHomeButton = new System.Windows.Forms.ToolTip(this.components);
            this.tltDisplayButton = new System.Windows.Forms.ToolTip(this.components);
            this.tltBookButton = new System.Windows.Forms.ToolTip(this.components);
            this.tbcAppointments.SuspendLayout();
            this.tpAddAppoin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointment)).BeginInit();
            this.tpUpdateAppoin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDisplay_Update)).BeginInit();
            this.tpDeleteAppoin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDisplay_Delete)).BeginInit();
            this.SuspendLayout();
            // 
            // tbcAppointments
            // 
            this.tbcAppointments.Controls.Add(this.tpAddAppoin);
            this.tbcAppointments.Controls.Add(this.tpUpdateAppoin);
            this.tbcAppointments.Controls.Add(this.tpDeleteAppoin);
            this.tbcAppointments.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbcAppointments.Location = new System.Drawing.Point(0, 1);
            this.tbcAppointments.Name = "tbcAppointments";
            this.tbcAppointments.SelectedIndex = 0;
            this.tbcAppointments.Size = new System.Drawing.Size(803, 688);
            this.tbcAppointments.TabIndex = 0;
            // 
            // tpAddAppoin
            // 
            this.tpAddAppoin.BackColor = System.Drawing.Color.Gainsboro;
            this.tpAddAppoin.Controls.Add(this.label15);
            this.tpAddAppoin.Controls.Add(this.label13);
            this.tpAddAppoin.Controls.Add(this.btnDisplay_Add);
            this.tpAddAppoin.Controls.Add(this.cmbCousellorID);
            this.tpAddAppoin.Controls.Add(this.label3);
            this.tpAddAppoin.Controls.Add(this.btnBookings);
            this.tpAddAppoin.Controls.Add(this.cmbVictimId2);
            this.tpAddAppoin.Controls.Add(this.label2);
            this.tpAddAppoin.Controls.Add(this.label14);
            this.tpAddAppoin.Controls.Add(this.txtSearch_Add);
            this.tpAddAppoin.Controls.Add(this.label12);
            this.tpAddAppoin.Controls.Add(this.lnkHome_Delete);
            this.tpAddAppoin.Controls.Add(this.label1);
            this.tpAddAppoin.Controls.Add(this.dateTimePicker1);
            this.tpAddAppoin.Controls.Add(this.dgvAppointment);
            this.tpAddAppoin.Location = new System.Drawing.Point(4, 22);
            this.tpAddAppoin.Name = "tpAddAppoin";
            this.tpAddAppoin.Padding = new System.Windows.Forms.Padding(3);
            this.tpAddAppoin.Size = new System.Drawing.Size(795, 662);
            this.tpAddAppoin.TabIndex = 0;
            this.tpAddAppoin.Text = "Add Appointment";
            this.tpAddAppoin.Click += new System.EventHandler(this.tpAddAppoin_Click);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.Red;
            this.label15.Location = new System.Drawing.Point(86, 290);
            this.label15.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(17, 24);
            this.label15.TabIndex = 82;
            this.label15.Text = "*";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.Red;
            this.label13.Location = new System.Drawing.Point(121, 350);
            this.label13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(17, 24);
            this.label13.TabIndex = 81;
            this.label13.Text = "*";
            // 
            // btnDisplay_Add
            // 
            this.btnDisplay_Add.BackColor = System.Drawing.Color.LightGray;
            this.btnDisplay_Add.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDisplay_Add.Location = new System.Drawing.Point(618, 243);
            this.btnDisplay_Add.Name = "btnDisplay_Add";
            this.btnDisplay_Add.Size = new System.Drawing.Size(169, 38);
            this.btnDisplay_Add.TabIndex = 80;
            this.btnDisplay_Add.Text = "Display &Information";
            this.tltDisplayButton.SetToolTip(this.btnDisplay_Add, "CLICK ALT + I:\r\n\r\nTo Display the Appointments\r\n");
            this.btnDisplay_Add.UseVisualStyleBackColor = false;
            this.btnDisplay_Add.Click += new System.EventHandler(this.btnDisplayInfo_Click);
            // 
            // cmbCousellorID
            // 
            this.cmbCousellorID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCousellorID.FormattingEnabled = true;
            this.cmbCousellorID.Items.AddRange(new object[] {
            "1"});
            this.cmbCousellorID.Location = new System.Drawing.Point(15, 377);
            this.cmbCousellorID.Name = "cmbCousellorID";
            this.cmbCousellorID.Size = new System.Drawing.Size(70, 24);
            this.cmbCousellorID.TabIndex = 79;
            this.cmbCousellorID.SelectedIndexChanged += new System.EventHandler(this.cmbCousellorID_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.PowderBlue;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(15, 350);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(101, 16);
            this.label3.TabIndex = 78;
            this.label3.Text = "Counsellor ID\r\n";
            // 
            // btnBookings
            // 
            this.btnBookings.Location = new System.Drawing.Point(15, 492);
            this.btnBookings.Name = "btnBookings";
            this.btnBookings.Size = new System.Drawing.Size(126, 37);
            this.btnBookings.TabIndex = 77;
            this.btnBookings.Text = "&Book";
            this.tltBookButton.SetToolTip(this.btnBookings, "CLICK ALT + B:\r\n\r\nTo Book for the Appointmment\r\n");
            this.btnBookings.UseVisualStyleBackColor = true;
            this.btnBookings.Click += new System.EventHandler(this.btnBookings_Click);
            // 
            // cmbVictimId2
            // 
            this.cmbVictimId2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbVictimId2.FormattingEnabled = true;
            this.cmbVictimId2.Items.AddRange(new object[] {
            "1"});
            this.cmbVictimId2.Location = new System.Drawing.Point(15, 309);
            this.cmbVictimId2.Name = "cmbVictimId2";
            this.cmbVictimId2.Size = new System.Drawing.Size(70, 24);
            this.cmbVictimId2.TabIndex = 76;
            this.cmbVictimId2.SelectedIndexChanged += new System.EventHandler(this.cmbVictimId2_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.PowderBlue;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 290);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 16);
            this.label2.TabIndex = 75;
            this.label2.Text = "Victim ID\r\n";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(5, 68);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(141, 16);
            this.label14.TabIndex = 74;
            this.label14.Text = "Information Display";
            // 
            // txtSearch_Add
            // 
            this.txtSearch_Add.Location = new System.Drawing.Point(639, 63);
            this.txtSearch_Add.Name = "txtSearch_Add";
            this.txtSearch_Add.Size = new System.Drawing.Size(148, 20);
            this.txtSearch_Add.TabIndex = 73;
            this.txtSearch_Add.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label12.Location = new System.Drawing.Point(636, 44);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(147, 16);
            this.label12.TabIndex = 72;
            this.label12.Text = "Search Appointment";
            // 
            // lnkHome_Delete
            // 
            this.lnkHome_Delete.AutoSize = true;
            this.lnkHome_Delete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.lnkHome_Delete.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lnkHome_Delete.DisabledLinkColor = System.Drawing.Color.Silver;
            this.lnkHome_Delete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lnkHome_Delete.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.lnkHome_Delete.LinkColor = System.Drawing.Color.Black;
            this.lnkHome_Delete.Location = new System.Drawing.Point(6, 25);
            this.lnkHome_Delete.Name = "lnkHome_Delete";
            this.lnkHome_Delete.Size = new System.Drawing.Size(51, 18);
            this.lnkHome_Delete.TabIndex = 71;
            this.lnkHome_Delete.TabStop = true;
            this.lnkHome_Delete.Text = "&Home";
            this.tltHomeButton.SetToolTip(this.lnkHome_Delete, "CLICK ALT + H:\r\n\r\nTo go to the Home page;\r\nNOTE: Clicking the Home button may los" +
        "e\r\nthe unsaved work\r\n");
            this.lnkHome_Delete.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkHome_Delete_LinkClicked);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(15, 424);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(141, 18);
            this.label1.TabIndex = 2;
            this.label1.Text = "Appointment Date";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePicker1.Location = new System.Drawing.Point(15, 445);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(292, 24);
            this.dateTimePicker1.TabIndex = 1;
            this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // dgvAppointment
            // 
            this.dgvAppointment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAppointment.Location = new System.Drawing.Point(8, 87);
            this.dgvAppointment.Name = "dgvAppointment";
            this.dgvAppointment.RowHeadersWidth = 51;
            this.dgvAppointment.Size = new System.Drawing.Size(781, 150);
            this.dgvAppointment.TabIndex = 0;
            // 
            // tpUpdateAppoin
            // 
            this.tpUpdateAppoin.BackColor = System.Drawing.Color.LightGray;
            this.tpUpdateAppoin.Controls.Add(this.label17);
            this.tpUpdateAppoin.Controls.Add(this.label16);
            this.tpUpdateAppoin.Controls.Add(this.cmbAppointment_Update);
            this.tpUpdateAppoin.Controls.Add(this.label9);
            this.tpUpdateAppoin.Controls.Add(this.btnDisplay_Update);
            this.tpUpdateAppoin.Controls.Add(this.cmbCounsellor_Update);
            this.tpUpdateAppoin.Controls.Add(this.label4);
            this.tpUpdateAppoin.Controls.Add(this.btnUpdate);
            this.tpUpdateAppoin.Controls.Add(this.label6);
            this.tpUpdateAppoin.Controls.Add(this.txtSearch_Update);
            this.tpUpdateAppoin.Controls.Add(this.label7);
            this.tpUpdateAppoin.Controls.Add(this.lnkHome_Update);
            this.tpUpdateAppoin.Controls.Add(this.label8);
            this.tpUpdateAppoin.Controls.Add(this.dateTimePicker2);
            this.tpUpdateAppoin.Controls.Add(this.dgvDisplay_Update);
            this.tpUpdateAppoin.Location = new System.Drawing.Point(4, 22);
            this.tpUpdateAppoin.Name = "tpUpdateAppoin";
            this.tpUpdateAppoin.Padding = new System.Windows.Forms.Padding(3);
            this.tpUpdateAppoin.Size = new System.Drawing.Size(795, 662);
            this.tpUpdateAppoin.TabIndex = 1;
            this.tpUpdateAppoin.Text = "Update  Appointment";
            this.tpUpdateAppoin.Click += new System.EventHandler(this.tpUpdateAppoin_Click);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.Color.Red;
            this.label17.Location = new System.Drawing.Point(114, 310);
            this.label17.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(17, 24);
            this.label17.TabIndex = 99;
            this.label17.Text = "*";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.Red;
            this.label16.Location = new System.Drawing.Point(135, 257);
            this.label16.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(17, 24);
            this.label16.TabIndex = 98;
            this.label16.Text = "*";
            // 
            // cmbAppointment_Update
            // 
            this.cmbAppointment_Update.FormattingEnabled = true;
            this.cmbAppointment_Update.Location = new System.Drawing.Point(19, 274);
            this.cmbAppointment_Update.Name = "cmbAppointment_Update";
            this.cmbAppointment_Update.Size = new System.Drawing.Size(70, 21);
            this.cmbAppointment_Update.TabIndex = 97;
            this.cmbAppointment_Update.SelectedIndexChanged += new System.EventHandler(this.cmbAppointment_Update_SelectedIndexChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.PowderBlue;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(17, 257);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(113, 16);
            this.label9.TabIndex = 96;
            this.label9.Text = "Appointment ID";
            // 
            // btnDisplay_Update
            // 
            this.btnDisplay_Update.BackColor = System.Drawing.Color.LightGray;
            this.btnDisplay_Update.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDisplay_Update.Location = new System.Drawing.Point(618, 235);
            this.btnDisplay_Update.Name = "btnDisplay_Update";
            this.btnDisplay_Update.Size = new System.Drawing.Size(169, 38);
            this.btnDisplay_Update.TabIndex = 93;
            this.btnDisplay_Update.Text = "Display &Information";
            this.tltDisplayButton.SetToolTip(this.btnDisplay_Update, "CLICK ALT + I:\r\n\r\nTo display the information\r\n");
            this.btnDisplay_Update.UseVisualStyleBackColor = false;
            this.btnDisplay_Update.Click += new System.EventHandler(this.btnDisplayInformation_Click);
            // 
            // cmbCounsellor_Update
            // 
            this.cmbCounsellor_Update.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCounsellor_Update.FormattingEnabled = true;
            this.cmbCounsellor_Update.Location = new System.Drawing.Point(20, 329);
            this.cmbCounsellor_Update.Name = "cmbCounsellor_Update";
            this.cmbCounsellor_Update.Size = new System.Drawing.Size(70, 24);
            this.cmbCounsellor_Update.TabIndex = 92;
            this.cmbCounsellor_Update.SelectedIndexChanged += new System.EventHandler(this.cmbCounsellor_Update_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.PowderBlue;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(16, 310);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(101, 16);
            this.label4.TabIndex = 91;
            this.label4.Text = "Counsellor ID\r\n";
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnUpdate.Location = new System.Drawing.Point(20, 436);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(126, 37);
            this.btnUpdate.TabIndex = 90;
            this.btnUpdate.Text = "&Update";
            this.tltBookButton.SetToolTip(this.btnUpdate, "CLICK ALT + U:\r\n\r\nTo update the information\r\n");
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(5, 60);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(141, 16);
            this.label6.TabIndex = 87;
            this.label6.Text = "Information Display";
            // 
            // txtSearch_Update
            // 
            this.txtSearch_Update.Location = new System.Drawing.Point(639, 55);
            this.txtSearch_Update.Name = "txtSearch_Update";
            this.txtSearch_Update.Size = new System.Drawing.Size(148, 20);
            this.txtSearch_Update.TabIndex = 86;
            this.txtSearch_Update.TextChanged += new System.EventHandler(this.txtSearch_Update_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label7.Location = new System.Drawing.Point(636, 36);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(147, 16);
            this.label7.TabIndex = 85;
            this.label7.Text = "Search Appointment";
            // 
            // lnkHome_Update
            // 
            this.lnkHome_Update.AutoSize = true;
            this.lnkHome_Update.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.lnkHome_Update.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lnkHome_Update.DisabledLinkColor = System.Drawing.Color.Silver;
            this.lnkHome_Update.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lnkHome_Update.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.lnkHome_Update.LinkColor = System.Drawing.Color.Black;
            this.lnkHome_Update.Location = new System.Drawing.Point(6, 17);
            this.lnkHome_Update.Name = "lnkHome_Update";
            this.lnkHome_Update.Size = new System.Drawing.Size(51, 18);
            this.lnkHome_Update.TabIndex = 84;
            this.lnkHome_Update.TabStop = true;
            this.lnkHome_Update.Text = "&Home";
            this.tltHomeButton.SetToolTip(this.lnkHome_Update, "CLICK ALT + H:");
            this.lnkHome_Update.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkHome_Update_LinkClicked);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(19, 356);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(141, 18);
            this.label8.TabIndex = 83;
            this.label8.Text = "Appointment Date";
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePicker2.Location = new System.Drawing.Point(19, 381);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(292, 24);
            this.dateTimePicker2.TabIndex = 82;
            // 
            // dgvDisplay_Update
            // 
            this.dgvDisplay_Update.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDisplay_Update.Location = new System.Drawing.Point(8, 79);
            this.dgvDisplay_Update.Name = "dgvDisplay_Update";
            this.dgvDisplay_Update.RowHeadersWidth = 51;
            this.dgvDisplay_Update.Size = new System.Drawing.Size(781, 150);
            this.dgvDisplay_Update.TabIndex = 81;
            // 
            // tpDeleteAppoin
            // 
            this.tpDeleteAppoin.BackColor = System.Drawing.Color.LightGray;
            this.tpDeleteAppoin.Controls.Add(this.cmbAppointmentId_Delete);
            this.tpDeleteAppoin.Controls.Add(this.label5);
            this.tpDeleteAppoin.Controls.Add(this.btnDisplay_Delete);
            this.tpDeleteAppoin.Controls.Add(this.btnDelete);
            this.tpDeleteAppoin.Controls.Add(this.label10);
            this.tpDeleteAppoin.Controls.Add(this.txtSearch_Delete);
            this.tpDeleteAppoin.Controls.Add(this.label11);
            this.tpDeleteAppoin.Controls.Add(this.linkLabel1);
            this.tpDeleteAppoin.Controls.Add(this.dgvDisplay_Delete);
            this.tpDeleteAppoin.Location = new System.Drawing.Point(4, 22);
            this.tpDeleteAppoin.Name = "tpDeleteAppoin";
            this.tpDeleteAppoin.Size = new System.Drawing.Size(795, 662);
            this.tpDeleteAppoin.TabIndex = 2;
            this.tpDeleteAppoin.Text = "Delete Appointment";
            // 
            // cmbAppointmentId_Delete
            // 
            this.cmbAppointmentId_Delete.FormattingEnabled = true;
            this.cmbAppointmentId_Delete.Location = new System.Drawing.Point(14, 274);
            this.cmbAppointmentId_Delete.Name = "cmbAppointmentId_Delete";
            this.cmbAppointmentId_Delete.Size = new System.Drawing.Size(70, 21);
            this.cmbAppointmentId_Delete.TabIndex = 95;
            this.cmbAppointmentId_Delete.SelectedIndexChanged += new System.EventHandler(this.cmbAppointmentId_Delete_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.PowderBlue;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(17, 257);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(113, 16);
            this.label5.TabIndex = 94;
            this.label5.Text = "Appointment ID";
            // 
            // btnDisplay_Delete
            // 
            this.btnDisplay_Delete.BackColor = System.Drawing.Color.Silver;
            this.btnDisplay_Delete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDisplay_Delete.Location = new System.Drawing.Point(618, 235);
            this.btnDisplay_Delete.Name = "btnDisplay_Delete";
            this.btnDisplay_Delete.Size = new System.Drawing.Size(169, 38);
            this.btnDisplay_Delete.TabIndex = 93;
            this.btnDisplay_Delete.Text = "Display &Information";
            this.tltDisplayButton.SetToolTip(this.btnDisplay_Delete, "CLICK ALT + I:\r\n\r\nTo View/Display the information\r\n");
            this.btnDisplay_Delete.UseVisualStyleBackColor = false;
            this.btnDisplay_Delete.Click += new System.EventHandler(this.btnDispaly_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnDelete.Location = new System.Drawing.Point(20, 436);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(126, 37);
            this.btnDelete.TabIndex = 90;
            this.btnDelete.Text = "&Delete";
            this.tltBookButton.SetToolTip(this.btnDelete, "CLICK ALT + D:\r\n\r\nTo delete the details:\r\nPlease Note: Clicking the Delete Button" +
        " will\r\ndelete the information of the selected Appointment\r\nID permanently");
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(5, 60);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(141, 16);
            this.label10.TabIndex = 87;
            this.label10.Text = "Information Display";
            // 
            // txtSearch_Delete
            // 
            this.txtSearch_Delete.Location = new System.Drawing.Point(639, 55);
            this.txtSearch_Delete.Name = "txtSearch_Delete";
            this.txtSearch_Delete.Size = new System.Drawing.Size(148, 20);
            this.txtSearch_Delete.TabIndex = 86;
            this.txtSearch_Delete.TextChanged += new System.EventHandler(this.txtSearch_Delete_TextChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label11.Location = new System.Drawing.Point(636, 36);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(147, 16);
            this.label11.TabIndex = 85;
            this.label11.Text = "Search Appointment";
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.linkLabel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.linkLabel1.DisabledLinkColor = System.Drawing.Color.Silver;
            this.linkLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel1.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.linkLabel1.LinkColor = System.Drawing.Color.Black;
            this.linkLabel1.Location = new System.Drawing.Point(6, 17);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(51, 18);
            this.linkLabel1.TabIndex = 84;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "&Home";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // dgvDisplay_Delete
            // 
            this.dgvDisplay_Delete.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDisplay_Delete.Location = new System.Drawing.Point(8, 79);
            this.dgvDisplay_Delete.Name = "dgvDisplay_Delete";
            this.dgvDisplay_Delete.RowHeadersWidth = 51;
            this.dgvDisplay_Delete.Size = new System.Drawing.Size(781, 150);
            this.dgvDisplay_Delete.TabIndex = 81;
            // 
            // frmAppointments
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(803, 686);
            this.Controls.Add(this.tbcAppointments);
            this.Name = "frmAppointments";
            this.Text = "Appointments";
            this.Load += new System.EventHandler(this.frmAppointments_Load);
            this.tbcAppointments.ResumeLayout(false);
            this.tpAddAppoin.ResumeLayout(false);
            this.tpAddAppoin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointment)).EndInit();
            this.tpUpdateAppoin.ResumeLayout(false);
            this.tpUpdateAppoin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDisplay_Update)).EndInit();
            this.tpDeleteAppoin.ResumeLayout(false);
            this.tpDeleteAppoin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDisplay_Delete)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tbcAppointments;
        private System.Windows.Forms.TabPage tpAddAppoin;
        private System.Windows.Forms.TabPage tpUpdateAppoin;
        private System.Windows.Forms.TabPage tpDeleteAppoin;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.DataGridView dgvAppointment;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtSearch_Add;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.LinkLabel lnkHome_Delete;
        private System.Windows.Forms.Button btnBookings;
        private System.Windows.Forms.ComboBox cmbVictimId2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbCousellorID;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnDisplay_Add;
        private System.Windows.Forms.Button btnDisplay_Update;
        private System.Windows.Forms.ComboBox cmbCounsellor_Update;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtSearch_Update;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.LinkLabel lnkHome_Update;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.DataGridView dgvDisplay_Update;
        private System.Windows.Forms.Button btnDisplay_Delete;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtSearch_Delete;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.DataGridView dgvDisplay_Delete;
        private System.Windows.Forms.ComboBox cmbAppointment_Update;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cmbAppointmentId_Delete;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ToolTip tltHomeButton;
        private System.Windows.Forms.ToolTip tltDisplayButton;
        private System.Windows.Forms.ToolTip tltBookButton;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label16;
    }
}