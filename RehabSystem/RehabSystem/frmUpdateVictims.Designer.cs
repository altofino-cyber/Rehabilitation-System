
namespace RehabSystem
{
    partial class frmUpdateVictims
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
            this.tbcDeleteVictim = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.btnDisplayInformation = new System.Windows.Forms.Button();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.txtSurname = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lnkHomePage = new System.Windows.Forms.LinkLabel();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.cmbVictimId_Update = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvDisplayInfo_Update = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.label12 = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.lnkDeleteHome = new System.Windows.Forms.LinkLabel();
            this.btnDeleteVictim = new System.Windows.Forms.Button();
            this.btnDisplayInfo2 = new System.Windows.Forms.Button();
            this.cmbVictimId_Delete = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvDisplayInfo_Delete = new System.Windows.Forms.DataGridView();
            this.lblInformation = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tltUpdate = new System.Windows.Forms.ToolTip(this.components);
            this.tltDisplay = new System.Windows.Forms.ToolTip(this.components);
            this.tltSearch = new System.Windows.Forms.ToolTip(this.components);
            this.tbcDeleteVictim.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDisplayInfo_Update)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDisplayInfo_Delete)).BeginInit();
            this.SuspendLayout();
            // 
            // tbcDeleteVictim
            // 
            this.tbcDeleteVictim.Controls.Add(this.tabPage1);
            this.tbcDeleteVictim.Controls.Add(this.tabPage2);
            this.tbcDeleteVictim.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbcDeleteVictim.Location = new System.Drawing.Point(-2, -1);
            this.tbcDeleteVictim.Name = "tbcDeleteVictim";
            this.tbcDeleteVictim.SelectedIndex = 0;
            this.tbcDeleteVictim.Size = new System.Drawing.Size(799, 550);
            this.tbcDeleteVictim.TabIndex = 1;
            // 
            // tabPage1
            // 
            this.tabPage1.AllowDrop = true;
            this.tabPage1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.tabPage1.Controls.Add(this.label10);
            this.tabPage1.Controls.Add(this.label9);
            this.tabPage1.Controls.Add(this.btnDisplayInformation);
            this.tabPage1.Controls.Add(this.txtEmail);
            this.tabPage1.Controls.Add(this.txtContact);
            this.tabPage1.Controls.Add(this.txtSurname);
            this.tabPage1.Controls.Add(this.label7);
            this.tabPage1.Controls.Add(this.label6);
            this.tabPage1.Controls.Add(this.label5);
            this.tabPage1.Controls.Add(this.lnkHomePage);
            this.tabPage1.Controls.Add(this.btnUpdate);
            this.tabPage1.Controls.Add(this.cmbVictimId_Update);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.dgvDisplayInfo_Update);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(791, 524);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Update Victim";
            this.tabPage1.UseVisualStyleBackColor = true;
            this.tabPage1.Click += new System.EventHandler(this.tabPage1_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(280, 500);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(319, 13);
            this.label10.TabIndex = 22;
            this.label10.Text = "Victim Management System © 2025 | Privacy Protected";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.Red;
            this.label9.Location = new System.Drawing.Point(69, 244);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(15, 18);
            this.label9.TabIndex = 21;
            this.label9.Text = "*";
            // 
            // btnDisplayInformation
            // 
            this.btnDisplayInformation.BackColor = System.Drawing.Color.LightGray;
            this.btnDisplayInformation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDisplayInformation.Location = new System.Drawing.Point(612, 243);
            this.btnDisplayInformation.Name = "btnDisplayInformation";
            this.btnDisplayInformation.Size = new System.Drawing.Size(169, 38);
            this.btnDisplayInformation.TabIndex = 20;
            this.btnDisplayInformation.Text = "Display &Information";
            this.tltUpdate.SetToolTip(this.btnDisplayInformation, "CLICK ALT + I:\r\n\r\nTo View / Display the Victims Information\r\n");
            this.btnDisplayInformation.UseVisualStyleBackColor = false;
            this.btnDisplayInformation.Click += new System.EventHandler(this.btnDisplayInformation_Click);
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(11, 438);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(126, 20);
            this.txtEmail.TabIndex = 19;
            // 
            // txtContact
            // 
            this.txtContact.Location = new System.Drawing.Point(8, 382);
            this.txtContact.Name = "txtContact";
            this.txtContact.Size = new System.Drawing.Size(126, 20);
            this.txtContact.TabIndex = 18;
            // 
            // txtSurname
            // 
            this.txtSurname.Location = new System.Drawing.Point(8, 330);
            this.txtSurname.Name = "txtSurname";
            this.txtSurname.Size = new System.Drawing.Size(126, 20);
            this.txtSurname.TabIndex = 17;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(11, 422);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(41, 13);
            this.label7.TabIndex = 16;
            this.label7.Text = "Email:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(8, 366);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(102, 13);
            this.label6.TabIndex = 15;
            this.label6.Text = "Contact Number:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(8, 314);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 13);
            this.label5.TabIndex = 14;
            this.label5.Text = "Surname:";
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
            this.lnkHomePage.Location = new System.Drawing.Point(8, 9);
            this.lnkHomePage.Name = "lnkHomePage";
            this.lnkHomePage.Size = new System.Drawing.Size(50, 18);
            this.lnkHomePage.TabIndex = 13;
            this.lnkHomePage.TabStop = true;
            this.lnkHomePage.Text = "H&ome";
            this.lnkHomePage.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkHomePage_LinkClicked);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Location = new System.Drawing.Point(11, 475);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(87, 39);
            this.btnUpdate.TabIndex = 12;
            this.btnUpdate.Text = "&Update";
            this.tltUpdate.SetToolTip(this.btnUpdate, "CLICK ALT + U:\r\n\r\nTo update the Victim");
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // cmbVictimId_Update
            // 
            this.cmbVictimId_Update.FormattingEnabled = true;
            this.cmbVictimId_Update.Location = new System.Drawing.Point(8, 260);
            this.cmbVictimId_Update.Name = "cmbVictimId_Update";
            this.cmbVictimId_Update.Size = new System.Drawing.Size(70, 21);
            this.cmbVictimId_Update.TabIndex = 11;
            this.cmbVictimId_Update.SelectedIndexChanged += new System.EventHandler(this.cmbVictimId_Update_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.PowderBlue;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(11, 244);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 13);
            this.label2.TabIndex = 10;
            this.label2.Text = "Victim ID\r\n:";
            // 
            // dgvDisplayInfo_Update
            // 
            this.dgvDisplayInfo_Update.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDisplayInfo_Update.Location = new System.Drawing.Point(8, 54);
            this.dgvDisplayInfo_Update.Name = "dgvDisplayInfo_Update";
            this.dgvDisplayInfo_Update.RowHeadersWidth = 51;
            this.dgvDisplayInfo_Update.Size = new System.Drawing.Size(775, 183);
            this.dgvDisplayInfo_Update.TabIndex = 9;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Honeydew;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(8, 38);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(115, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Information Display";
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(1, 3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(788, 24);
            this.label4.TabIndex = 7;
            this.label4.Text = "Rehabilitation Recovery";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.Transparent;
            this.tabPage2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.tabPage2.Controls.Add(this.label12);
            this.tabPage2.Controls.Add(this.txtSearch);
            this.tabPage2.Controls.Add(this.label8);
            this.tabPage2.Controls.Add(this.lnkDeleteHome);
            this.tabPage2.Controls.Add(this.btnDeleteVictim);
            this.tabPage2.Controls.Add(this.btnDisplayInfo2);
            this.tabPage2.Controls.Add(this.cmbVictimId_Delete);
            this.tabPage2.Controls.Add(this.label1);
            this.tabPage2.Controls.Add(this.dgvDisplayInfo_Delete);
            this.tabPage2.Controls.Add(this.lblInformation);
            this.tabPage2.Controls.Add(this.lblTitle);
            this.tabPage2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(791, 524);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Delete Victim";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.Red;
            this.label12.Location = new System.Drawing.Point(67, 239);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(15, 18);
            this.label12.TabIndex = 10;
            this.label12.Text = "*";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(654, 31);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(131, 20);
            this.txtSearch.TabIndex = 9;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(651, 11);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(140, 13);
            this.label8.TabIndex = 8;
            this.label8.Text = "Search Victim by name:";
            // 
            // lnkDeleteHome
            // 
            this.lnkDeleteHome.AutoSize = true;
            this.lnkDeleteHome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.lnkDeleteHome.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lnkDeleteHome.DisabledLinkColor = System.Drawing.Color.Silver;
            this.lnkDeleteHome.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lnkDeleteHome.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.lnkDeleteHome.LinkColor = System.Drawing.Color.Black;
            this.lnkDeleteHome.Location = new System.Drawing.Point(10, 9);
            this.lnkDeleteHome.Name = "lnkDeleteHome";
            this.lnkDeleteHome.Size = new System.Drawing.Size(50, 18);
            this.lnkDeleteHome.TabIndex = 7;
            this.lnkDeleteHome.TabStop = true;
            this.lnkDeleteHome.Text = "H&ome";
            this.lnkDeleteHome.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkDeleteHome_LinkClicked);
            // 
            // btnDeleteVictim
            // 
            this.btnDeleteVictim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnDeleteVictim.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteVictim.Location = new System.Drawing.Point(10, 342);
            this.btnDeleteVictim.Name = "btnDeleteVictim";
            this.btnDeleteVictim.Size = new System.Drawing.Size(87, 39);
            this.btnDeleteVictim.TabIndex = 6;
            this.btnDeleteVictim.Text = "&Delete";
            this.tltUpdate.SetToolTip(this.btnDeleteVictim, "CLICK ALT + D:\r\n\r\nTo Delete the Information of the selected Victim ID\r\nPLEASE NOT" +
        "E! Clicking the Delete Button will Delete \r\nthe information of the Victim perman" +
        "ently\r\n");
            this.btnDeleteVictim.UseVisualStyleBackColor = false;
            this.btnDeleteVictim.Click += new System.EventHandler(this.btnDeleteVictim_Click);
            // 
            // btnDisplayInfo2
            // 
            this.btnDisplayInfo2.BackColor = System.Drawing.Color.LightGray;
            this.btnDisplayInfo2.Location = new System.Drawing.Point(654, 239);
            this.btnDisplayInfo2.Name = "btnDisplayInfo2";
            this.btnDisplayInfo2.Size = new System.Drawing.Size(131, 23);
            this.btnDisplayInfo2.TabIndex = 5;
            this.btnDisplayInfo2.Text = "Display &Information";
            this.tltDisplay.SetToolTip(this.btnDisplayInfo2, "CLICK ALT + I: \r\n\r\nTo View / Display the Victim\'s Information");
            this.btnDisplayInfo2.UseVisualStyleBackColor = false;
            this.btnDisplayInfo2.Click += new System.EventHandler(this.button1_Click);
            // 
            // cmbVictimId_Delete
            // 
            this.cmbVictimId_Delete.FormattingEnabled = true;
            this.cmbVictimId_Delete.Location = new System.Drawing.Point(10, 261);
            this.cmbVictimId_Delete.Name = "cmbVictimId_Delete";
            this.cmbVictimId_Delete.Size = new System.Drawing.Size(87, 21);
            this.cmbVictimId_Delete.TabIndex = 4;
            this.cmbVictimId_Delete.SelectedIndexChanged += new System.EventHandler(this.cmbVictimId_Delete_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.PowderBlue;
            this.label1.Location = new System.Drawing.Point(13, 244);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Victim ID\r\n";
            // 
            // dgvDisplayInfo_Delete
            // 
            this.dgvDisplayInfo_Delete.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDisplayInfo_Delete.Location = new System.Drawing.Point(10, 54);
            this.dgvDisplayInfo_Delete.Name = "dgvDisplayInfo_Delete";
            this.dgvDisplayInfo_Delete.RowHeadersWidth = 51;
            this.dgvDisplayInfo_Delete.Size = new System.Drawing.Size(775, 183);
            this.dgvDisplayInfo_Delete.TabIndex = 2;
            // 
            // lblInformation
            // 
            this.lblInformation.AutoSize = true;
            this.lblInformation.BackColor = System.Drawing.Color.Honeydew;
            this.lblInformation.Location = new System.Drawing.Point(10, 38);
            this.lblInformation.Name = "lblInformation";
            this.lblInformation.Size = new System.Drawing.Size(115, 13);
            this.lblInformation.TabIndex = 1;
            this.lblInformation.Text = "Information Display";
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(3, 3);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(788, 24);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Rehabilitation Recovery";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmUpdateVictims
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 545);
            this.Controls.Add(this.tbcDeleteVictim);
            this.Name = "frmUpdateVictims";
            this.Text = "frmUpdateVictims";
            this.Load += new System.EventHandler(this.frmUpdateVictims_Load);
            this.tbcDeleteVictim.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDisplayInfo_Update)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDisplayInfo_Delete)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.ComboBox cmbVictimId_Update;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvDisplayInfo_Update;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnDeleteVictim;
        private System.Windows.Forms.Button btnDisplayInfo2;
        private System.Windows.Forms.ComboBox cmbVictimId_Delete;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvDisplayInfo_Delete;
        private System.Windows.Forms.Label lblInformation;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ToolTip tltUpdate;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.TextBox txtSurname;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.LinkLabel lnkHomePage;
        private System.Windows.Forms.LinkLabel lnkDeleteHome;
        private System.Windows.Forms.Button btnDisplayInformation;
        private System.Windows.Forms.ToolTip tltDisplay;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ToolTip tltSearch;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label10;
        public System.Windows.Forms.TabControl tbcDeleteVictim;
    }
}