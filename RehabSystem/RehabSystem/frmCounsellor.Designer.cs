
namespace RehabSystem
{
    partial class frmCounsellor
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
            this.tbcCounsellors = new System.Windows.Forms.TabControl();
            this.tbcAdd = new System.Windows.Forms.TabPage();
            this.label20 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.lblSelectGender = new System.Windows.Forms.Label();
            this.lblRequiredSurname = new System.Windows.Forms.Label();
            this.lblRequiredname = new System.Windows.Forms.Label();
            this.lblRequiredId = new System.Windows.Forms.Label();
            this.lblRequiredContact = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnRegister = new System.Windows.Forms.Button();
            this.lblSearch = new System.Windows.Forms.Label();
            this.btnDisplay_Add = new System.Windows.Forms.Button();
            this.dgvInformation = new System.Windows.Forms.DataGridView();
            this.gbxGender = new System.Windows.Forms.GroupBox();
            this.label18 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.rdoOther = new System.Windows.Forms.RadioButton();
            this.rdoFemale = new System.Windows.Forms.RadioButton();
            this.rdoMale = new System.Windows.Forms.RadioButton();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.txtIdNumber = new System.Windows.Forms.TextBox();
            this.txtLname = new System.Windows.Forms.TextBox();
            this.txtFname = new System.Windows.Forms.TextBox();
            this.lblDisplayed = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblLname = new System.Windows.Forms.Label();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lnkHomePage = new System.Windows.Forms.LinkLabel();
            this.tbcUpdate = new System.Windows.Forms.TabPage();
            this.label21 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.txtSearchGender = new System.Windows.Forms.TextBox();
            this.btnDisplayInfo_Update = new System.Windows.Forms.Button();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.txtSurname = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.cmbCounsellorId_Update = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvDisplayUpdate = new System.Windows.Forms.DataGridView();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lnkHomePageUpdate = new System.Windows.Forms.LinkLabel();
            this.tbcCounsellor = new System.Windows.Forms.TabPage();
            this.label14 = new System.Windows.Forms.Label();
            this.txtSearchGender_Delete = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.btnDeleteCounsellor = new System.Windows.Forms.Button();
            this.btnDisplayInfo_Delete = new System.Windows.Forms.Button();
            this.cmbCounsellorId_Dalete = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.dgvDisplayDelete = new System.Windows.Forms.DataGridView();
            this.lblInformation = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lnkHomePageDelete = new System.Windows.Forms.LinkLabel();
            this.tltHome = new System.Windows.Forms.ToolTip(this.components);
            this.tltDisplay = new System.Windows.Forms.ToolTip(this.components);
            this.tltRegister = new System.Windows.Forms.ToolTip(this.components);
            this.tbcCounsellors.SuspendLayout();
            this.tbcAdd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInformation)).BeginInit();
            this.gbxGender.SuspendLayout();
            this.tbcUpdate.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDisplayUpdate)).BeginInit();
            this.tbcCounsellor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDisplayDelete)).BeginInit();
            this.SuspendLayout();
            // 
            // tbcCounsellors
            // 
            this.tbcCounsellors.Controls.Add(this.tbcAdd);
            this.tbcCounsellors.Controls.Add(this.tbcUpdate);
            this.tbcCounsellors.Controls.Add(this.tbcCounsellor);
            this.tbcCounsellors.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbcCounsellors.Location = new System.Drawing.Point(1, 1);
            this.tbcCounsellors.Name = "tbcCounsellors";
            this.tbcCounsellors.SelectedIndex = 0;
            this.tbcCounsellors.Size = new System.Drawing.Size(974, 601);
            this.tbcCounsellors.TabIndex = 1;
            this.tltHome.SetToolTip(this.tbcCounsellors, "CLICK ALT + H:\r\n\r\nTo go to the Home page;\r\nPlease Save your work before clicking " +
        "the\r\nHome Button, as it may be not saved\r\nand may be lost\r\n");
            // 
            // tbcAdd
            // 
            this.tbcAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tbcAdd.Controls.Add(this.label20);
            this.tbcAdd.Controls.Add(this.label19);
            this.tbcAdd.Controls.Add(this.label16);
            this.tbcAdd.Controls.Add(this.label15);
            this.tbcAdd.Controls.Add(this.lblSelectGender);
            this.tbcAdd.Controls.Add(this.lblRequiredSurname);
            this.tbcAdd.Controls.Add(this.lblRequiredname);
            this.tbcAdd.Controls.Add(this.lblRequiredId);
            this.tbcAdd.Controls.Add(this.lblRequiredContact);
            this.tbcAdd.Controls.Add(this.btnExit);
            this.tbcAdd.Controls.Add(this.btnRegister);
            this.tbcAdd.Controls.Add(this.lblSearch);
            this.tbcAdd.Controls.Add(this.btnDisplay_Add);
            this.tbcAdd.Controls.Add(this.dgvInformation);
            this.tbcAdd.Controls.Add(this.gbxGender);
            this.tbcAdd.Controls.Add(this.txtSearch);
            this.tbcAdd.Controls.Add(this.txtEmail);
            this.tbcAdd.Controls.Add(this.txtContact);
            this.tbcAdd.Controls.Add(this.txtIdNumber);
            this.tbcAdd.Controls.Add(this.txtLname);
            this.tbcAdd.Controls.Add(this.txtFname);
            this.tbcAdd.Controls.Add(this.lblDisplayed);
            this.tbcAdd.Controls.Add(this.label5);
            this.tbcAdd.Controls.Add(this.label4);
            this.tbcAdd.Controls.Add(this.label3);
            this.tbcAdd.Controls.Add(this.lblLname);
            this.tbcAdd.Controls.Add(this.lblFirstName);
            this.tbcAdd.Controls.Add(this.lblTitle);
            this.tbcAdd.Controls.Add(this.lnkHomePage);
            this.tbcAdd.Location = new System.Drawing.Point(4, 22);
            this.tbcAdd.Name = "tbcAdd";
            this.tbcAdd.Padding = new System.Windows.Forms.Padding(3);
            this.tbcAdd.Size = new System.Drawing.Size(966, 575);
            this.tbcAdd.TabIndex = 0;
            this.tbcAdd.Text = "Add Counsellor";
            this.tbcAdd.UseVisualStyleBackColor = true;
            this.tbcAdd.Click += new System.EventHandler(this.tbcAdd_Click);
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.ForeColor = System.Drawing.Color.Red;
            this.label20.Location = new System.Drawing.Point(133, 397);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(15, 18);
            this.label20.TabIndex = 54;
            this.label20.Text = "*";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.ForeColor = System.Drawing.Color.Red;
            this.label19.Location = new System.Drawing.Point(133, 331);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(14, 16);
            this.label19.TabIndex = 53;
            this.label19.Text = "*";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.Red;
            this.label16.Location = new System.Drawing.Point(81, 136);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(15, 18);
            this.label16.TabIndex = 52;
            this.label16.Text = "*";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.Red;
            this.label15.Location = new System.Drawing.Point(96, 75);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(16, 20);
            this.label15.TabIndex = 51;
            this.label15.Text = "*";
            // 
            // lblSelectGender
            // 
            this.lblSelectGender.AutoSize = true;
            this.lblSelectGender.BackColor = System.Drawing.Color.White;
            this.lblSelectGender.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblSelectGender.ForeColor = System.Drawing.Color.Red;
            this.lblSelectGender.Location = new System.Drawing.Point(15, 304);
            this.lblSelectGender.Name = "lblSelectGender";
            this.lblSelectGender.Size = new System.Drawing.Size(2, 15);
            this.lblSelectGender.TabIndex = 50;
            // 
            // lblRequiredSurname
            // 
            this.lblRequiredSurname.AutoSize = true;
            this.lblRequiredSurname.BackColor = System.Drawing.Color.White;
            this.lblRequiredSurname.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblRequiredSurname.ForeColor = System.Drawing.Color.Red;
            this.lblRequiredSurname.Location = new System.Drawing.Point(15, 174);
            this.lblRequiredSurname.Name = "lblRequiredSurname";
            this.lblRequiredSurname.Size = new System.Drawing.Size(2, 15);
            this.lblRequiredSurname.TabIndex = 49;
            // 
            // lblRequiredname
            // 
            this.lblRequiredname.AutoSize = true;
            this.lblRequiredname.BackColor = System.Drawing.Color.White;
            this.lblRequiredname.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblRequiredname.ForeColor = System.Drawing.Color.Red;
            this.lblRequiredname.Location = new System.Drawing.Point(19, 119);
            this.lblRequiredname.Name = "lblRequiredname";
            this.lblRequiredname.Size = new System.Drawing.Size(2, 15);
            this.lblRequiredname.TabIndex = 48;
            // 
            // lblRequiredId
            // 
            this.lblRequiredId.AutoSize = true;
            this.lblRequiredId.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.lblRequiredId.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblRequiredId.ForeColor = System.Drawing.Color.Red;
            this.lblRequiredId.Location = new System.Drawing.Point(15, 377);
            this.lblRequiredId.Name = "lblRequiredId";
            this.lblRequiredId.Size = new System.Drawing.Size(2, 15);
            this.lblRequiredId.TabIndex = 47;
            // 
            // lblRequiredContact
            // 
            this.lblRequiredContact.AutoSize = true;
            this.lblRequiredContact.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.lblRequiredContact.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblRequiredContact.ForeColor = System.Drawing.Color.Red;
            this.lblRequiredContact.Location = new System.Drawing.Point(19, 441);
            this.lblRequiredContact.Name = "lblRequiredContact";
            this.lblRequiredContact.Size = new System.Drawing.Size(2, 15);
            this.lblRequiredContact.TabIndex = 46;
            // 
            // btnExit
            // 
            this.btnExit.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnExit.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Location = new System.Drawing.Point(838, 498);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(115, 45);
            this.btnExit.TabIndex = 45;
            this.btnExit.Text = "E&xit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnRegister
            // 
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnRegister.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegister.Location = new System.Drawing.Point(700, 498);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(115, 45);
            this.btnRegister.TabIndex = 44;
            this.btnRegister.Text = "&Register";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click_1);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearch.Location = new System.Drawing.Point(797, 56);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(112, 16);
            this.lblSearch.TabIndex = 43;
            this.lblSearch.Text = "Search by Name:";
            // 
            // btnDisplay_Add
            // 
            this.btnDisplay_Add.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnDisplay_Add.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnDisplay_Add.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDisplay_Add.Location = new System.Drawing.Point(797, 289);
            this.btnDisplay_Add.Name = "btnDisplay_Add";
            this.btnDisplay_Add.Size = new System.Drawing.Size(156, 34);
            this.btnDisplay_Add.TabIndex = 42;
            this.btnDisplay_Add.Text = "Display All &Information";
            this.btnDisplay_Add.UseVisualStyleBackColor = false;
            this.btnDisplay_Add.Click += new System.EventHandler(this.btnDisplay_Click);
            // 
            // dgvInformation
            // 
            this.dgvInformation.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvInformation.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvInformation.BackgroundColor = System.Drawing.Color.Silver;
            this.dgvInformation.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInformation.Location = new System.Drawing.Point(280, 103);
            this.dgvInformation.Name = "dgvInformation";
            this.dgvInformation.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.dgvInformation.RowHeadersWidth = 51;
            this.dgvInformation.Size = new System.Drawing.Size(673, 184);
            this.dgvInformation.TabIndex = 41;
            // 
            // gbxGender
            // 
            this.gbxGender.BackColor = System.Drawing.SystemColors.ControlLight;
            this.gbxGender.Controls.Add(this.label18);
            this.gbxGender.Controls.Add(this.label17);
            this.gbxGender.Controls.Add(this.rdoOther);
            this.gbxGender.Controls.Add(this.rdoFemale);
            this.gbxGender.Controls.Add(this.rdoMale);
            this.gbxGender.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbxGender.Location = new System.Drawing.Point(15, 192);
            this.gbxGender.Name = "gbxGender";
            this.gbxGender.Size = new System.Drawing.Size(119, 113);
            this.gbxGender.TabIndex = 40;
            this.gbxGender.TabStop = false;
            this.gbxGender.Enter += new System.EventHandler(this.gbxGender_Enter);
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(-1, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(58, 20);
            this.label18.TabIndex = 4;
            this.label18.Text = "Gender:";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.Color.Red;
            this.label17.Location = new System.Drawing.Point(60, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(15, 19);
            this.label17.TabIndex = 3;
            this.label17.Text = "*";
            // 
            // rdoOther
            // 
            this.rdoOther.AutoSize = true;
            this.rdoOther.Location = new System.Drawing.Point(25, 79);
            this.rdoOther.Name = "rdoOther";
            this.rdoOther.Size = new System.Drawing.Size(61, 24);
            this.rdoOther.TabIndex = 2;
            this.rdoOther.TabStop = true;
            this.rdoOther.Text = "Other";
            this.rdoOther.UseVisualStyleBackColor = true;
            // 
            // rdoFemale
            // 
            this.rdoFemale.AutoSize = true;
            this.rdoFemale.Location = new System.Drawing.Point(25, 49);
            this.rdoFemale.Name = "rdoFemale";
            this.rdoFemale.Size = new System.Drawing.Size(72, 24);
            this.rdoFemale.TabIndex = 1;
            this.rdoFemale.TabStop = true;
            this.rdoFemale.Text = "Female";
            this.rdoFemale.UseVisualStyleBackColor = true;
            // 
            // rdoMale
            // 
            this.rdoMale.AutoSize = true;
            this.rdoMale.Location = new System.Drawing.Point(25, 19);
            this.rdoMale.Name = "rdoMale";
            this.rdoMale.Size = new System.Drawing.Size(56, 24);
            this.rdoMale.TabIndex = 0;
            this.rdoMale.TabStop = true;
            this.rdoMale.Text = "Male";
            this.rdoMale.UseVisualStyleBackColor = true;
            // 
            // txtSearch
            // 
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.ImeMode = System.Windows.Forms.ImeMode.On;
            this.txtSearch.Location = new System.Drawing.Point(797, 73);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(156, 20);
            this.txtSearch.TabIndex = 39;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // txtEmail
            // 
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.ImeMode = System.Windows.Forms.ImeMode.On;
            this.txtEmail.Location = new System.Drawing.Point(15, 481);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(154, 20);
            this.txtEmail.TabIndex = 38;
            // 
            // txtContact
            // 
            this.txtContact.Location = new System.Drawing.Point(15, 414);
            this.txtContact.Name = "txtContact";
            this.txtContact.Size = new System.Drawing.Size(154, 20);
            this.txtContact.TabIndex = 37;
            // 
            // txtIdNumber
            // 
            this.txtIdNumber.Location = new System.Drawing.Point(15, 350);
            this.txtIdNumber.Name = "txtIdNumber";
            this.txtIdNumber.Size = new System.Drawing.Size(154, 20);
            this.txtIdNumber.TabIndex = 36;
            // 
            // txtLname
            // 
            this.txtLname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLname.ImeMode = System.Windows.Forms.ImeMode.On;
            this.txtLname.Location = new System.Drawing.Point(15, 153);
            this.txtLname.Name = "txtLname";
            this.txtLname.Size = new System.Drawing.Size(154, 20);
            this.txtLname.TabIndex = 35;
            // 
            // txtFname
            // 
            this.txtFname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFname.ImeMode = System.Windows.Forms.ImeMode.On;
            this.txtFname.Location = new System.Drawing.Point(15, 94);
            this.txtFname.Name = "txtFname";
            this.txtFname.Size = new System.Drawing.Size(154, 20);
            this.txtFname.TabIndex = 34;
            // 
            // lblDisplayed
            // 
            this.lblDisplayed.AutoSize = true;
            this.lblDisplayed.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblDisplayed.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDisplayed.Location = new System.Drawing.Point(276, 80);
            this.lblDisplayed.Name = "lblDisplayed";
            this.lblDisplayed.Size = new System.Drawing.Size(205, 20);
            this.lblDisplayed.TabIndex = 33;
            this.lblDisplayed.Text = "Information Is Displayed below:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.SystemColors.ControlLight;
            this.label5.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(16, 462);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(108, 20);
            this.label5.TabIndex = 32;
            this.label5.Text = "Email (optional)";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.SystemColors.ControlLight;
            this.label4.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(15, 395);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(113, 20);
            this.label4.TabIndex = 31;
            this.label4.Text = "Contact Number:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.SystemColors.ControlLight;
            this.label3.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(16, 327);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(112, 20);
            this.label3.TabIndex = 30;
            this.label3.Text = "Identity Number:";
            // 
            // lblLname
            // 
            this.lblLname.AutoSize = true;
            this.lblLname.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblLname.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLname.Location = new System.Drawing.Point(15, 134);
            this.lblLname.Name = "lblLname";
            this.lblLname.Size = new System.Drawing.Size(69, 20);
            this.lblLname.TabIndex = 29;
            this.lblLname.Text = "Surname:";
            // 
            // lblFirstName
            // 
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblFirstName.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFirstName.Location = new System.Drawing.Point(14, 75);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new System.Drawing.Size(80, 20);
            this.lblFirstName.TabIndex = 28;
            this.lblFirstName.Text = "First Name:";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblTitle.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(11, 36);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(209, 24);
            this.lblTitle.TabIndex = 27;
            this.lblTitle.Text = "Register Victims here";
            // 
            // lnkHomePage
            // 
            this.lnkHomePage.AutoSize = true;
            this.lnkHomePage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.lnkHomePage.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lnkHomePage.DisabledLinkColor = System.Drawing.Color.Silver;
            this.lnkHomePage.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lnkHomePage.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.lnkHomePage.LinkColor = System.Drawing.Color.Black;
            this.lnkHomePage.Location = new System.Drawing.Point(3, 3);
            this.lnkHomePage.Name = "lnkHomePage";
            this.lnkHomePage.Size = new System.Drawing.Size(51, 18);
            this.lnkHomePage.TabIndex = 2;
            this.lnkHomePage.TabStop = true;
            this.lnkHomePage.Text = "&Home";
            this.tltHome.SetToolTip(this.lnkHomePage, "CLICK ALT + H:\r\n\r\nTo go to the Home page;\r\nPlease Save your work before clicking " +
        "the\r\nHome Button, as it may be not saved\r\nand may be lost");
            this.lnkHomePage.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkHomePage_LinkClicked_1);
            // 
            // tbcUpdate
            // 
            this.tbcUpdate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tbcUpdate.Controls.Add(this.label21);
            this.tbcUpdate.Controls.Add(this.label13);
            this.tbcUpdate.Controls.Add(this.txtSearchGender);
            this.tbcUpdate.Controls.Add(this.btnDisplayInfo_Update);
            this.tbcUpdate.Controls.Add(this.textBox3);
            this.tbcUpdate.Controls.Add(this.textBox2);
            this.tbcUpdate.Controls.Add(this.txtSurname);
            this.tbcUpdate.Controls.Add(this.label7);
            this.tbcUpdate.Controls.Add(this.label6);
            this.tbcUpdate.Controls.Add(this.label1);
            this.tbcUpdate.Controls.Add(this.btnUpdate);
            this.tbcUpdate.Controls.Add(this.cmbCounsellorId_Update);
            this.tbcUpdate.Controls.Add(this.label2);
            this.tbcUpdate.Controls.Add(this.dgvDisplayUpdate);
            this.tbcUpdate.Controls.Add(this.label8);
            this.tbcUpdate.Controls.Add(this.label9);
            this.tbcUpdate.Controls.Add(this.lnkHomePageUpdate);
            this.tbcUpdate.Location = new System.Drawing.Point(4, 22);
            this.tbcUpdate.Name = "tbcUpdate";
            this.tbcUpdate.Padding = new System.Windows.Forms.Padding(3);
            this.tbcUpdate.Size = new System.Drawing.Size(966, 575);
            this.tbcUpdate.TabIndex = 1;
            this.tbcUpdate.Text = "Update Counsellor";
            this.tbcUpdate.UseVisualStyleBackColor = true;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.ForeColor = System.Drawing.Color.Red;
            this.label21.Location = new System.Drawing.Point(99, 272);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(15, 18);
            this.label21.TabIndex = 46;
            this.label21.Text = "*";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.SystemColors.ControlLight;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(800, 27);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(115, 16);
            this.label13.TabIndex = 45;
            this.label13.Text = "Search by gender";
            // 
            // txtSearchGender
            // 
            this.txtSearchGender.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearchGender.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchGender.ImeMode = System.Windows.Forms.ImeMode.On;
            this.txtSearchGender.Location = new System.Drawing.Point(800, 44);
            this.txtSearchGender.Name = "txtSearchGender";
            this.txtSearchGender.Size = new System.Drawing.Size(109, 20);
            this.txtSearchGender.TabIndex = 44;
            this.txtSearchGender.TextChanged += new System.EventHandler(this.txtSearchGender_TextChanged);
            // 
            // btnDisplayInfo_Update
            // 
            this.btnDisplayInfo_Update.BackColor = System.Drawing.Color.LightGray;
            this.btnDisplayInfo_Update.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDisplayInfo_Update.Location = new System.Drawing.Point(699, 272);
            this.btnDisplayInfo_Update.Name = "btnDisplayInfo_Update";
            this.btnDisplayInfo_Update.Size = new System.Drawing.Size(169, 38);
            this.btnDisplayInfo_Update.TabIndex = 34;
            this.btnDisplayInfo_Update.Text = "Display &Information";
            this.tltDisplay.SetToolTip(this.btnDisplayInfo_Update, "CLICK ALT + I:\r\n\r\nTo View/Display the counsellor\'s information");
            this.btnDisplayInfo_Update.UseVisualStyleBackColor = false;
            this.btnDisplayInfo_Update.Click += new System.EventHandler(this.btnDisplayInfor_Click);
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(9, 466);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(126, 20);
            this.textBox3.TabIndex = 33;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(6, 410);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(126, 20);
            this.textBox2.TabIndex = 32;
            // 
            // txtSurname
            // 
            this.txtSurname.Location = new System.Drawing.Point(6, 358);
            this.txtSurname.Name = "txtSurname";
            this.txtSurname.Size = new System.Drawing.Size(126, 20);
            this.txtSurname.TabIndex = 31;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Teal;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(9, 450);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(96, 13);
            this.label7.TabIndex = 30;
            this.label7.Text = "Email(Optional):";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Teal;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(6, 394);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(102, 13);
            this.label6.TabIndex = 29;
            this.label6.Text = "Contact Number:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Teal;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(6, 342);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 13);
            this.label1.TabIndex = 28;
            this.label1.Text = "Surname:";
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Location = new System.Drawing.Point(9, 503);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(87, 39);
            this.btnUpdate.TabIndex = 26;
            this.btnUpdate.Text = "&Update";
            this.tltRegister.SetToolTip(this.btnUpdate, "CLICK ALT + U:\r\n\r\nTo update the information,\r\n");
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // cmbCounsellorId_Update
            // 
            this.cmbCounsellorId_Update.FormattingEnabled = true;
            this.cmbCounsellorId_Update.Location = new System.Drawing.Point(6, 288);
            this.cmbCounsellorId_Update.Name = "cmbCounsellorId_Update";
            this.cmbCounsellorId_Update.Size = new System.Drawing.Size(115, 21);
            this.cmbCounsellorId_Update.TabIndex = 25;
            this.cmbCounsellorId_Update.SelectedIndexChanged += new System.EventHandler(this.cmbCounsellorId_Update_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.PowderBlue;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(9, 272);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 26);
            this.label2.TabIndex = 24;
            this.label2.Text = "Counsellor ID\r\n:";
            // 
            // dgvDisplayUpdate
            // 
            this.dgvDisplayUpdate.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDisplayUpdate.Location = new System.Drawing.Point(6, 70);
            this.dgvDisplayUpdate.Name = "dgvDisplayUpdate";
            this.dgvDisplayUpdate.RowHeadersWidth = 51;
            this.dgvDisplayUpdate.Size = new System.Drawing.Size(951, 183);
            this.dgvDisplayUpdate.TabIndex = 23;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Honeydew;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(6, 54);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(119, 13);
            this.label8.TabIndex = 22;
            this.label8.Text = "Information Display:";
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.Teal;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(60, 3);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(897, 24);
            this.label9.TabIndex = 21;
            this.label9.Text = "Rehabilitation Recovery";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lnkHomePageUpdate
            // 
            this.lnkHomePageUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.lnkHomePageUpdate.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lnkHomePageUpdate.DisabledLinkColor = System.Drawing.Color.Silver;
            this.lnkHomePageUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lnkHomePageUpdate.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.lnkHomePageUpdate.LinkColor = System.Drawing.Color.Black;
            this.lnkHomePageUpdate.Location = new System.Drawing.Point(3, 3);
            this.lnkHomePageUpdate.Name = "lnkHomePageUpdate";
            this.lnkHomePageUpdate.Size = new System.Drawing.Size(51, 24);
            this.lnkHomePageUpdate.TabIndex = 3;
            this.lnkHomePageUpdate.TabStop = true;
            this.lnkHomePageUpdate.Text = "&Home";
            this.tltHome.SetToolTip(this.lnkHomePageUpdate, "CLICK ALT + H:");
            this.lnkHomePageUpdate.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // tbcCounsellor
            // 
            this.tbcCounsellor.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.tbcCounsellor.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tbcCounsellor.Controls.Add(this.label14);
            this.tbcCounsellor.Controls.Add(this.txtSearchGender_Delete);
            this.tbcCounsellor.Controls.Add(this.label12);
            this.tbcCounsellor.Controls.Add(this.btnDeleteCounsellor);
            this.tbcCounsellor.Controls.Add(this.btnDisplayInfo_Delete);
            this.tbcCounsellor.Controls.Add(this.cmbCounsellorId_Dalete);
            this.tbcCounsellor.Controls.Add(this.label10);
            this.tbcCounsellor.Controls.Add(this.dgvDisplayDelete);
            this.tbcCounsellor.Controls.Add(this.lblInformation);
            this.tbcCounsellor.Controls.Add(this.label11);
            this.tbcCounsellor.Controls.Add(this.lnkHomePageDelete);
            this.tbcCounsellor.Location = new System.Drawing.Point(4, 22);
            this.tbcCounsellor.Name = "tbcCounsellor";
            this.tbcCounsellor.Size = new System.Drawing.Size(966, 575);
            this.tbcCounsellor.TabIndex = 2;
            this.tbcCounsellor.Text = "Delete Counsellor";
            this.tbcCounsellor.Click += new System.EventHandler(this.tbcCounsellor_Click);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.SystemColors.ControlLight;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(799, 19);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(109, 16);
            this.label14.TabIndex = 45;
            this.label14.Text = "Search by name:";
            // 
            // txtSearchGender_Delete
            // 
            this.txtSearchGender_Delete.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearchGender_Delete.ImeMode = System.Windows.Forms.ImeMode.On;
            this.txtSearchGender_Delete.Location = new System.Drawing.Point(799, 36);
            this.txtSearchGender_Delete.Name = "txtSearchGender_Delete";
            this.txtSearchGender_Delete.Size = new System.Drawing.Size(156, 20);
            this.txtSearchGender_Delete.TabIndex = 44;
            this.txtSearchGender_Delete.TextChanged += new System.EventHandler(this.txtSearchGender_Delete_TextChanged);
            // 
            // label12
            // 
            this.label12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(7, 281);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(950, 21);
            this.label12.TabIndex = 14;
            this.label12.Text = "Select  Counsellor ID To Delete:";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnDeleteCounsellor
            // 
            this.btnDeleteCounsellor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnDeleteCounsellor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteCounsellor.Location = new System.Drawing.Point(11, 493);
            this.btnDeleteCounsellor.Name = "btnDeleteCounsellor";
            this.btnDeleteCounsellor.Size = new System.Drawing.Size(87, 39);
            this.btnDeleteCounsellor.TabIndex = 13;
            this.btnDeleteCounsellor.Text = "&Delete";
            this.tltRegister.SetToolTip(this.btnDeleteCounsellor, "CLICK ALT + D:\r\n\r\nPLEASE NOTE: Clicking the Delete Button will Delete\r\nthe inform" +
        "ation of the selected Counsellor ID\r\n");
            this.btnDeleteCounsellor.UseVisualStyleBackColor = false;
            this.btnDeleteCounsellor.Click += new System.EventHandler(this.btnDeleteVictim_Click);
            // 
            // btnDisplayInfo_Delete
            // 
            this.btnDisplayInfo_Delete.BackColor = System.Drawing.Color.LightGray;
            this.btnDisplayInfo_Delete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDisplayInfo_Delete.Location = new System.Drawing.Point(696, 247);
            this.btnDisplayInfo_Delete.Name = "btnDisplayInfo_Delete";
            this.btnDisplayInfo_Delete.Size = new System.Drawing.Size(261, 32);
            this.btnDisplayInfo_Delete.TabIndex = 12;
            this.btnDisplayInfo_Delete.Text = "Display &Information";
            this.tltDisplay.SetToolTip(this.btnDisplayInfo_Delete, "CLICK ALT + I:\r\n\r\nTo View/Display the counsellor\'s information");
            this.btnDisplayInfo_Delete.UseVisualStyleBackColor = false;
            this.btnDisplayInfo_Delete.Click += new System.EventHandler(this.btnDisplayInfo_Click);
            // 
            // cmbCounsellorId_Dalete
            // 
            this.cmbCounsellorId_Dalete.FormattingEnabled = true;
            this.cmbCounsellorId_Dalete.Location = new System.Drawing.Point(11, 334);
            this.cmbCounsellorId_Dalete.Name = "cmbCounsellorId_Dalete";
            this.cmbCounsellorId_Dalete.Size = new System.Drawing.Size(103, 21);
            this.cmbCounsellorId_Dalete.TabIndex = 11;
            this.cmbCounsellorId_Dalete.SelectedIndexChanged += new System.EventHandler(this.cmbCounsellorId_Dalete_SelectedIndexChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(9, 315);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(105, 16);
            this.label10.TabIndex = 10;
            this.label10.Text = "Counsellor ID:";
            // 
            // dgvDisplayDelete
            // 
            this.dgvDisplayDelete.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDisplayDelete.Location = new System.Drawing.Point(7, 62);
            this.dgvDisplayDelete.Name = "dgvDisplayDelete";
            this.dgvDisplayDelete.RowHeadersWidth = 51;
            this.dgvDisplayDelete.Size = new System.Drawing.Size(950, 183);
            this.dgvDisplayDelete.TabIndex = 9;
            // 
            // lblInformation
            // 
            this.lblInformation.AutoSize = true;
            this.lblInformation.BackColor = System.Drawing.Color.Honeydew;
            this.lblInformation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInformation.Location = new System.Drawing.Point(9, 46);
            this.lblInformation.Name = "lblInformation";
            this.lblInformation.Size = new System.Drawing.Size(145, 16);
            this.lblInformation.TabIndex = 8;
            this.lblInformation.Text = "Information Display:";
            // 
            // label11
            // 
            this.label11.BackColor = System.Drawing.Color.Teal;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(64, 11);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(893, 24);
            this.label11.TabIndex = 7;
            this.label11.Text = "Rehabilitation Recovery";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lnkHomePageDelete
            // 
            this.lnkHomePageDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.lnkHomePageDelete.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lnkHomePageDelete.DisabledLinkColor = System.Drawing.Color.Silver;
            this.lnkHomePageDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lnkHomePageDelete.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.lnkHomePageDelete.LinkColor = System.Drawing.Color.Black;
            this.lnkHomePageDelete.Location = new System.Drawing.Point(7, 11);
            this.lnkHomePageDelete.Name = "lnkHomePageDelete";
            this.lnkHomePageDelete.Size = new System.Drawing.Size(51, 24);
            this.lnkHomePageDelete.TabIndex = 3;
            this.lnkHomePageDelete.TabStop = true;
            this.lnkHomePageDelete.Text = "&Home";
            this.tltHome.SetToolTip(this.lnkHomePageDelete, "CLICK ALT + H:\r\n\r\nTo go to the Home page;\r\nPlease Save your work before clicking " +
        "the\r\nHome Button, as it may be not saved\r\nand may be lost\r\n");
            this.lnkHomePageDelete.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkHomePageDelete_LinkClicked);
            // 
            // frmCounsellor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(974, 577);
            this.Controls.Add(this.tbcCounsellors);
            this.Name = "frmCounsellor";
            this.Text = "frmCounsellor";
            this.Load += new System.EventHandler(this.frmCounsellor_Load);
            this.tbcCounsellors.ResumeLayout(false);
            this.tbcAdd.ResumeLayout(false);
            this.tbcAdd.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInformation)).EndInit();
            this.gbxGender.ResumeLayout(false);
            this.gbxGender.PerformLayout();
            this.tbcUpdate.ResumeLayout(false);
            this.tbcUpdate.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDisplayUpdate)).EndInit();
            this.tbcCounsellor.ResumeLayout(false);
            this.tbcCounsellor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDisplayDelete)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tbcCounsellors;
        private System.Windows.Forms.TabPage tbcAdd;
        private System.Windows.Forms.TabPage tbcUpdate;
        private System.Windows.Forms.TabPage tbcCounsellor;
        private System.Windows.Forms.LinkLabel lnkHomePage;
        private System.Windows.Forms.LinkLabel lnkHomePageUpdate;
        private System.Windows.Forms.LinkLabel lnkHomePageDelete;
        private System.Windows.Forms.Label lblSelectGender;
        private System.Windows.Forms.Label lblRequiredSurname;
        private System.Windows.Forms.Label lblRequiredname;
        private System.Windows.Forms.Label lblRequiredId;
        private System.Windows.Forms.Label lblRequiredContact;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Button btnDisplay_Add;
        private System.Windows.Forms.DataGridView dgvInformation;
        private System.Windows.Forms.GroupBox gbxGender;
        private System.Windows.Forms.RadioButton rdoOther;
        private System.Windows.Forms.RadioButton rdoFemale;
        private System.Windows.Forms.RadioButton rdoMale;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.TextBox txtIdNumber;
        private System.Windows.Forms.TextBox txtLname;
        private System.Windows.Forms.TextBox txtFname;
        private System.Windows.Forms.Label lblDisplayed;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblLname;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnDisplayInfo_Update;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox txtSurname;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.ComboBox cmbCounsellorId_Update;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvDisplayUpdate;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnDeleteCounsellor;
        private System.Windows.Forms.Button btnDisplayInfo_Delete;
        private System.Windows.Forms.ComboBox cmbCounsellorId_Dalete;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DataGridView dgvDisplayDelete;
        private System.Windows.Forms.Label lblInformation;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ToolTip tltHome;
        private System.Windows.Forms.ToolTip tltDisplay;
        private System.Windows.Forms.ToolTip tltRegister;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtSearchGender;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtSearchGender_Delete;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label21;
    }
}