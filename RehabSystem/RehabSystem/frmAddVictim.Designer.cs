
namespace RehabSystem
{
    partial class frmAddVictim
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
            this.lnkHomePage = new System.Windows.Forms.LinkLabel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.lblLname = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblDisplayed = new System.Windows.Forms.Label();
            this.txtFname = new System.Windows.Forms.TextBox();
            this.txtLname = new System.Windows.Forms.TextBox();
            this.txtIdNumber = new System.Windows.Forms.TextBox();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.gbxGender = new System.Windows.Forms.GroupBox();
            this.rdoOther = new System.Windows.Forms.RadioButton();
            this.rdoFemale = new System.Windows.Forms.RadioButton();
            this.rdoMale = new System.Windows.Forms.RadioButton();
            this.dgvInformation = new System.Windows.Forms.DataGridView();
            this.btnDisplay = new System.Windows.Forms.Button();
            this.lblSearch = new System.Windows.Forms.Label();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.lblRequiredname = new System.Windows.Forms.Label();
            this.lblRequiredSurname = new System.Windows.Forms.Label();
            this.lblSelectGender = new System.Windows.Forms.Label();
            this.tltExitButton = new System.Windows.Forms.ToolTip(this.components);
            this.tltRegisterButton = new System.Windows.Forms.ToolTip(this.components);
            this.tltDisplayButton = new System.Windows.Forms.ToolTip(this.components);
            this.tltHomeButton = new System.Windows.Forms.ToolTip(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtNationality = new System.Windows.Forms.TextBox();
            this.lblException = new System.Windows.Forms.Label();
            this.btnHelpAddVictim = new System.Windows.Forms.Button();
            this.gbxGender.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInformation)).BeginInit();
            this.SuspendLayout();
            // 
            // lnkHomePage
            // 
            this.lnkHomePage.AutoSize = true;
            this.lnkHomePage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lnkHomePage.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lnkHomePage.DisabledLinkColor = System.Drawing.Color.Silver;
            this.lnkHomePage.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lnkHomePage.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.lnkHomePage.LinkColor = System.Drawing.Color.Black;
            this.lnkHomePage.Location = new System.Drawing.Point(10, 15);
            this.lnkHomePage.Name = "lnkHomePage";
            this.lnkHomePage.Size = new System.Drawing.Size(51, 18);
            this.lnkHomePage.TabIndex = 1;
            this.lnkHomePage.TabStop = true;
            this.lnkHomePage.Text = "H&ome";
            this.tltHomeButton.SetToolTip(this.lnkHomePage, "CLICK ALT + H:\r\n\r\nTo go to the Home page;\r\nNOTE: You may loose unsaved details. \r" +
        "\nMake sure you saved your work\r\n");
            this.lnkHomePage.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkHomePage_LinkClicked);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.lblTitle.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(13, 54);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(209, 24);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "Register Victims here";
            // 
            // lblFirstName
            // 
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.lblFirstName.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFirstName.Location = new System.Drawing.Point(17, 93);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new System.Drawing.Size(76, 20);
            this.lblFirstName.TabIndex = 3;
            this.lblFirstName.Text = "First Name";
            // 
            // lblLname
            // 
            this.lblLname.AutoSize = true;
            this.lblLname.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.lblLname.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLname.Location = new System.Drawing.Point(17, 152);
            this.lblLname.Name = "lblLname";
            this.lblLname.Size = new System.Drawing.Size(65, 20);
            this.lblLname.TabIndex = 4;
            this.lblLname.Text = "Surname";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.label3.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(13, 349);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(108, 20);
            this.label3.TabIndex = 5;
            this.label3.Text = "Identity Number";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.label4.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(17, 413);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(109, 20);
            this.label4.TabIndex = 6;
            this.label4.Text = "Contact Number";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.label5.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(18, 480);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(108, 20);
            this.label5.TabIndex = 7;
            this.label5.Text = "Email (optional)";
            // 
            // lblDisplayed
            // 
            this.lblDisplayed.AutoSize = true;
            this.lblDisplayed.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.lblDisplayed.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDisplayed.Location = new System.Drawing.Point(338, 93);
            this.lblDisplayed.Name = "lblDisplayed";
            this.lblDisplayed.Size = new System.Drawing.Size(205, 20);
            this.lblDisplayed.TabIndex = 8;
            this.lblDisplayed.Text = "Information is Displayed bellow";
            // 
            // txtFname
            // 
            this.txtFname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFname.ImeMode = System.Windows.Forms.ImeMode.On;
            this.txtFname.Location = new System.Drawing.Point(17, 116);
            this.txtFname.Name = "txtFname";
            this.txtFname.Size = new System.Drawing.Size(154, 20);
            this.txtFname.TabIndex = 0;
            // 
            // txtLname
            // 
            this.txtLname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLname.ImeMode = System.Windows.Forms.ImeMode.On;
            this.txtLname.Location = new System.Drawing.Point(17, 175);
            this.txtLname.Name = "txtLname";
            this.txtLname.Size = new System.Drawing.Size(154, 20);
            this.txtLname.TabIndex = 1;
            // 
            // txtIdNumber
            // 
            this.txtIdNumber.Location = new System.Drawing.Point(17, 372);
            this.txtIdNumber.Name = "txtIdNumber";
            this.txtIdNumber.Size = new System.Drawing.Size(154, 20);
            this.txtIdNumber.TabIndex = 3;
            // 
            // txtContact
            // 
            this.txtContact.Location = new System.Drawing.Point(17, 436);
            this.txtContact.Name = "txtContact";
            this.txtContact.Size = new System.Drawing.Size(154, 20);
            this.txtContact.TabIndex = 4;
            // 
            // txtEmail
            // 
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.ImeMode = System.Windows.Forms.ImeMode.On;
            this.txtEmail.Location = new System.Drawing.Point(17, 503);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(154, 20);
            this.txtEmail.TabIndex = 5;
            // 
            // txtSearch
            // 
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.ImeMode = System.Windows.Forms.ImeMode.On;
            this.txtSearch.Location = new System.Drawing.Point(799, 95);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(156, 20);
            this.txtSearch.TabIndex = 6;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // gbxGender
            // 
            this.gbxGender.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.gbxGender.Controls.Add(this.rdoOther);
            this.gbxGender.Controls.Add(this.rdoFemale);
            this.gbxGender.Controls.Add(this.rdoMale);
            this.gbxGender.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbxGender.Location = new System.Drawing.Point(17, 210);
            this.gbxGender.Name = "gbxGender";
            this.gbxGender.Size = new System.Drawing.Size(119, 115);
            this.gbxGender.TabIndex = 2;
            this.gbxGender.TabStop = false;
            this.gbxGender.Text = "Gender";
            // 
            // rdoOther
            // 
            this.rdoOther.AutoSize = true;
            this.rdoOther.Location = new System.Drawing.Point(25, 79);
            this.rdoOther.Name = "rdoOther";
            this.rdoOther.Size = new System.Drawing.Size(61, 24);
            this.rdoOther.TabIndex = 0;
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
            this.rdoFemale.TabIndex = 2;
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
            this.rdoMale.TabIndex = 1;
            this.rdoMale.TabStop = true;
            this.rdoMale.Text = "Male";
            this.rdoMale.UseVisualStyleBackColor = true;
            // 
            // dgvInformation
            // 
            this.dgvInformation.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvInformation.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvInformation.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInformation.Location = new System.Drawing.Point(342, 121);
            this.dgvInformation.Name = "dgvInformation";
            this.dgvInformation.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.dgvInformation.RowHeadersWidth = 51;
            this.dgvInformation.Size = new System.Drawing.Size(613, 184);
            this.dgvInformation.TabIndex = 17;
            // 
            // btnDisplay
            // 
            this.btnDisplay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDisplay.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnDisplay.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDisplay.Location = new System.Drawing.Point(799, 311);
            this.btnDisplay.Name = "btnDisplay";
            this.btnDisplay.Size = new System.Drawing.Size(156, 34);
            this.btnDisplay.TabIndex = 7;
            this.btnDisplay.Text = "Display All &Information";
            this.tltDisplayButton.SetToolTip(this.btnDisplay, "CLICK ALT + I:\r\n\r\nTo Display All the Information");
            this.btnDisplay.UseVisualStyleBackColor = true;
            this.btnDisplay.Click += new System.EventHandler(this.btnDisplay_Click);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.lblSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearch.Location = new System.Drawing.Point(799, 74);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(115, 16);
            this.lblSearch.TabIndex = 19;
            this.lblSearch.Text = "Search by gender";
            // 
            // btnRegister
            // 
            this.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnRegister.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegister.Location = new System.Drawing.Point(699, 616);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(115, 45);
            this.btnRegister.TabIndex = 8;
            this.btnRegister.Text = "&Register";
            this.tltRegisterButton.SetToolTip(this.btnRegister, "CLICK ALT + R:\r\n\r\nTo Register a Victim");
            this.btnRegister.UseVisualStyleBackColor = true;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // btnExit
            // 
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnExit.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Location = new System.Drawing.Point(840, 616);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(115, 45);
            this.btnExit.TabIndex = 9;
            this.btnExit.Text = "E&xit";
            this.tltExitButton.SetToolTip(this.btnExit, "CLICK ALT + X:\r\n\r\nTo Exit the System;\r\nNOTE: Clicking the Exit button will termin" +
        "ate the whole sytem,\r\nand you may loose unsaved details\r\n");
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // lblRequiredname
            // 
            this.lblRequiredname.AutoSize = true;
            this.lblRequiredname.BackColor = System.Drawing.Color.White;
            this.lblRequiredname.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblRequiredname.ForeColor = System.Drawing.Color.Red;
            this.lblRequiredname.Location = new System.Drawing.Point(21, 137);
            this.lblRequiredname.Name = "lblRequiredname";
            this.lblRequiredname.Size = new System.Drawing.Size(2, 15);
            this.lblRequiredname.TabIndex = 24;
            // 
            // lblRequiredSurname
            // 
            this.lblRequiredSurname.AutoSize = true;
            this.lblRequiredSurname.BackColor = System.Drawing.Color.White;
            this.lblRequiredSurname.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblRequiredSurname.ForeColor = System.Drawing.Color.Red;
            this.lblRequiredSurname.Location = new System.Drawing.Point(17, 192);
            this.lblRequiredSurname.Name = "lblRequiredSurname";
            this.lblRequiredSurname.Size = new System.Drawing.Size(2, 15);
            this.lblRequiredSurname.TabIndex = 25;
            // 
            // lblSelectGender
            // 
            this.lblSelectGender.AutoSize = true;
            this.lblSelectGender.BackColor = System.Drawing.Color.White;
            this.lblSelectGender.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblSelectGender.ForeColor = System.Drawing.Color.Red;
            this.lblSelectGender.Location = new System.Drawing.Point(17, 322);
            this.lblSelectGender.Name = "lblSelectGender";
            this.lblSelectGender.Size = new System.Drawing.Size(2, 15);
            this.lblSelectGender.TabIndex = 26;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.label1.Location = new System.Drawing.Point(0, 675);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(956, 19);
            this.label1.TabIndex = 29;
            this.label1.Text = "Victim Management System © 2025 | Privacy Protected";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.label2.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(17, 547);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 20);
            this.label2.TabIndex = 32;
            this.label2.Text = "Nationality";
            // 
            // txtNationality
            // 
            this.txtNationality.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNationality.ImeMode = System.Windows.Forms.ImeMode.On;
            this.txtNationality.Location = new System.Drawing.Point(16, 570);
            this.txtNationality.Name = "txtNationality";
            this.txtNationality.Size = new System.Drawing.Size(154, 20);
            this.txtNationality.TabIndex = 31;
            // 
            // lblException
            // 
            this.lblException.AutoSize = true;
            this.lblException.BackColor = System.Drawing.Color.White;
            this.lblException.ForeColor = System.Drawing.Color.Red;
            this.lblException.Location = new System.Drawing.Point(19, 524);
            this.lblException.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblException.Name = "lblException";
            this.lblException.Size = new System.Drawing.Size(0, 13);
            this.lblException.TabIndex = 34;
            // 
            // btnHelpAddVictim
            // 
            this.btnHelpAddVictim.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHelpAddVictim.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnHelpAddVictim.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHelpAddVictim.Location = new System.Drawing.Point(17, 630);
            this.btnHelpAddVictim.Name = "btnHelpAddVictim";
            this.btnHelpAddVictim.Size = new System.Drawing.Size(65, 31);
            this.btnHelpAddVictim.TabIndex = 36;
            this.btnHelpAddVictim.Text = "Help";
            this.tltRegisterButton.SetToolTip(this.btnHelpAddVictim, "CLICK ALT + R:\r\n\r\nTo Register a Victim");
            this.btnHelpAddVictim.UseVisualStyleBackColor = true;
            this.btnHelpAddVictim.Click += new System.EventHandler(this.button1_Click);
            // 
            // frmAddVictim
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.ClientSize = new System.Drawing.Size(967, 673);
            this.Controls.Add(this.btnHelpAddVictim);
            this.Controls.Add(this.lblException);
            this.Controls.Add(this.txtNationality);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblSelectGender);
            this.Controls.Add(this.lblRequiredSurname);
            this.Controls.Add(this.lblRequiredname);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.btnDisplay);
            this.Controls.Add(this.dgvInformation);
            this.Controls.Add(this.gbxGender);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtContact);
            this.Controls.Add(this.txtIdNumber);
            this.Controls.Add(this.txtLname);
            this.Controls.Add(this.txtFname);
            this.Controls.Add(this.lblDisplayed);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblLname);
            this.Controls.Add(this.lblFirstName);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lnkHomePage);
            this.IsMdiContainer = true;
            this.Name = "frmAddVictim";
            this.Text = "Register Victim";
            this.Load += new System.EventHandler(this.frmAddVictim_Load);
            this.gbxGender.ResumeLayout(false);
            this.gbxGender.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInformation)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.LinkLabel lnkHomePage;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.Label lblLname;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblDisplayed;
        private System.Windows.Forms.TextBox txtFname;
        private System.Windows.Forms.TextBox txtLname;
        private System.Windows.Forms.TextBox txtIdNumber;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.GroupBox gbxGender;
        private System.Windows.Forms.RadioButton rdoOther;
        private System.Windows.Forms.RadioButton rdoFemale;
        private System.Windows.Forms.RadioButton rdoMale;
        private System.Windows.Forms.DataGridView dgvInformation;
        private System.Windows.Forms.Button btnDisplay;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblRequiredname;
        private System.Windows.Forms.Label lblRequiredSurname;
        private System.Windows.Forms.Label lblSelectGender;
        private System.Windows.Forms.ToolTip tltHomeButton;
        private System.Windows.Forms.ToolTip tltDisplayButton;
        private System.Windows.Forms.ToolTip tltRegisterButton;
        private System.Windows.Forms.ToolTip tltExitButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtNationality;
        private System.Windows.Forms.Label lblException;
        private System.Windows.Forms.Button btnHelpAddVictim;
    }
}