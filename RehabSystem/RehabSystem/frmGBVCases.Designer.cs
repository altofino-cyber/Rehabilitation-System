
namespace RehabSystem
{
    partial class frmGBVCases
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
            this.tbcGBVCases = new System.Windows.Forms.TabControl();
            this.tpAdd = new System.Windows.Forms.TabPage();
            this.label7 = new System.Windows.Forms.Label();
            this.cmbCaseTypes = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lnkHome_Add = new System.Windows.Forms.LinkLabel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.btnAddGBV = new System.Windows.Forms.Button();
            this.btnDisplay = new System.Windows.Forms.Button();
            this.cmbVictimID_Add = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblDisplayed = new System.Windows.Forms.Label();
            this.dgvInformation = new System.Windows.Forms.DataGridView();
            this.tpDelete = new System.Windows.Forms.TabPage();
            this.txtSearchCase = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnDeleteCase = new System.Windows.Forms.Button();
            this.btnDisplayInfo = new System.Windows.Forms.Button();
            this.cmbCaseID_Delete = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvInformationDelete = new System.Windows.Forms.DataGridView();
            this.lblInformation = new System.Windows.Forms.Label();
            this.lnkHome_Delete = new System.Windows.Forms.LinkLabel();
            this.tltHome = new System.Windows.Forms.ToolTip(this.components);
            this.tltDisplay = new System.Windows.Forms.ToolTip(this.components);
            this.tltRegister = new System.Windows.Forms.ToolTip(this.components);
            this.tltSearch = new System.Windows.Forms.ToolTip(this.components);
            this.tbcGBVCases.SuspendLayout();
            this.tpAdd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInformation)).BeginInit();
            this.tpDelete.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInformationDelete)).BeginInit();
            this.SuspendLayout();
            // 
            // tbcGBVCases
            // 
            this.tbcGBVCases.Controls.Add(this.tpAdd);
            this.tbcGBVCases.Controls.Add(this.tpDelete);
            this.tbcGBVCases.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbcGBVCases.Location = new System.Drawing.Point(0, 2);
            this.tbcGBVCases.Name = "tbcGBVCases";
            this.tbcGBVCases.SelectedIndex = 0;
            this.tbcGBVCases.Size = new System.Drawing.Size(844, 542);
            this.tbcGBVCases.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tbcGBVCases.TabIndex = 1;
            this.tltHome.SetToolTip(this.tbcGBVCases, "CLICK ALT + H:\r\n\r\nTo go to the Home page;\r\nPlease Save your work before clicking " +
        "the\r\nHome Button, as it may be not saved\r\nand may be lost");
            // 
            // tpAdd
            // 
            this.tpAdd.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.tpAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tpAdd.Controls.Add(this.label7);
            this.tpAdd.Controls.Add(this.cmbCaseTypes);
            this.tpAdd.Controls.Add(this.label6);
            this.tpAdd.Controls.Add(this.label5);
            this.tpAdd.Controls.Add(this.lnkHome_Add);
            this.tpAdd.Controls.Add(this.txtSearch);
            this.tpAdd.Controls.Add(this.lblSearch);
            this.tpAdd.Controls.Add(this.btnAddGBV);
            this.tpAdd.Controls.Add(this.btnDisplay);
            this.tpAdd.Controls.Add(this.cmbVictimID_Add);
            this.tpAdd.Controls.Add(this.label1);
            this.tpAdd.Controls.Add(this.lblDisplayed);
            this.tpAdd.Controls.Add(this.dgvInformation);
            this.tpAdd.Location = new System.Drawing.Point(4, 22);
            this.tpAdd.Name = "tpAdd";
            this.tpAdd.Padding = new System.Windows.Forms.Padding(3);
            this.tpAdd.Size = new System.Drawing.Size(836, 516);
            this.tpAdd.TabIndex = 0;
            this.tpAdd.Text = "Add GBV Case";
            this.tpAdd.Click += new System.EventHandler(this.tpAdd_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.White;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Red;
            this.label7.Location = new System.Drawing.Point(115, 98);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(16, 20);
            this.label7.TabIndex = 56;
            this.label7.Text = "*";
            // 
            // cmbCaseTypes
            // 
            this.cmbCaseTypes.FormattingEnabled = true;
            this.cmbCaseTypes.Items.AddRange(new object[] {
            "Physical Violence",
            "Sexual Violence",
            "Psychological / Emotional Violence",
            "Economic / Financial Violence",
            "Harmful Traditional / Cultural Practices",
            "Digital / Online GBV (Cyberviolence)",
            "Structural / Institutional GBV"});
            this.cmbCaseTypes.Location = new System.Drawing.Point(22, 260);
            this.cmbCaseTypes.Name = "cmbCaseTypes";
            this.cmbCaseTypes.Size = new System.Drawing.Size(202, 21);
            this.cmbCaseTypes.TabIndex = 55;
            this.cmbCaseTypes.SelectedIndexChanged += new System.EventHandler(this.cmbCaseTypes_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label6.Location = new System.Drawing.Point(18, 233);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(158, 24);
            this.label6.TabIndex = 54;
            this.label6.Text = "GBV Case Type";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.White;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Red;
            this.label5.Location = new System.Drawing.Point(181, 237);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(16, 20);
            this.label5.TabIndex = 53;
            this.label5.Text = "*";
            // 
            // lnkHome_Add
            // 
            this.lnkHome_Add.AutoSize = true;
            this.lnkHome_Add.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lnkHome_Add.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lnkHome_Add.DisabledLinkColor = System.Drawing.Color.Silver;
            this.lnkHome_Add.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lnkHome_Add.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.lnkHome_Add.LinkColor = System.Drawing.Color.Black;
            this.lnkHome_Add.Location = new System.Drawing.Point(12, 13);
            this.lnkHome_Add.Name = "lnkHome_Add";
            this.lnkHome_Add.Size = new System.Drawing.Size(51, 18);
            this.lnkHome_Add.TabIndex = 52;
            this.lnkHome_Add.TabStop = true;
            this.lnkHome_Add.Text = "H&ome";
            this.lnkHome_Add.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkHome_Add_LinkClicked);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(455, 295);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(148, 20);
            this.txtSearch.TabIndex = 49;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.lblSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearch.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblSearch.Location = new System.Drawing.Point(452, 276);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(97, 16);
            this.lblSearch.TabIndex = 48;
            this.lblSearch.Text = "Search Case";
            // 
            // btnAddGBV
            // 
            this.btnAddGBV.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddGBV.Location = new System.Drawing.Point(667, 410);
            this.btnAddGBV.Name = "btnAddGBV";
            this.btnAddGBV.Size = new System.Drawing.Size(153, 36);
            this.btnAddGBV.TabIndex = 47;
            this.btnAddGBV.Text = "&Register";
            this.tltRegister.SetToolTip(this.btnAddGBV, "CLICK ALT + R:\r\n\r\nTo Register the GBV Case");
            this.btnAddGBV.UseVisualStyleBackColor = true;
            this.btnAddGBV.Click += new System.EventHandler(this.btnAddGBV_Click);
            // 
            // btnDisplay
            // 
            this.btnDisplay.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDisplay.Location = new System.Drawing.Point(667, 466);
            this.btnDisplay.Name = "btnDisplay";
            this.btnDisplay.Size = new System.Drawing.Size(153, 36);
            this.btnDisplay.TabIndex = 46;
            this.btnDisplay.Text = "Display &Information";
            this.tltHome.SetToolTip(this.btnDisplay, "CLICK ALT + I:\r\n\r\nTo View/ Display the information of the GBV Cases");
            this.btnDisplay.UseVisualStyleBackColor = true;
            this.btnDisplay.Click += new System.EventHandler(this.btnDisplay_Click);
            // 
            // cmbVictimID_Add
            // 
            this.cmbVictimID_Add.FormattingEnabled = true;
            this.cmbVictimID_Add.Items.AddRange(new object[] {
            "Physical Violence",
            "Sexual Violence",
            "Psychological / Emotional Violence",
            "Economic / Financial Violence",
            "Harmful Traditional / Cultural Practices",
            "Digital / Online GBV (Cyberviolence)",
            "Structural / Institutional GBV"});
            this.cmbVictimID_Add.Location = new System.Drawing.Point(22, 122);
            this.cmbVictimID_Add.Name = "cmbVictimID_Add";
            this.cmbVictimID_Add.Size = new System.Drawing.Size(69, 21);
            this.cmbVictimID_Add.TabIndex = 45;
            this.cmbVictimID_Add.SelectedIndexChanged += new System.EventHandler(this.cmbVictimID_Add_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label1.Location = new System.Drawing.Point(18, 95);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 24);
            this.label1.TabIndex = 44;
            this.label1.Text = "Victim ID";
            // 
            // lblDisplayed
            // 
            this.lblDisplayed.AutoSize = true;
            this.lblDisplayed.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblDisplayed.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDisplayed.Location = new System.Drawing.Point(8, 295);
            this.lblDisplayed.Name = "lblDisplayed";
            this.lblDisplayed.Size = new System.Drawing.Size(201, 20);
            this.lblDisplayed.TabIndex = 43;
            this.lblDisplayed.Text = "Information Is Displayed below";
            // 
            // dgvInformation
            // 
            this.dgvInformation.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvInformation.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvInformation.BackgroundColor = System.Drawing.Color.Silver;
            this.dgvInformation.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInformation.Location = new System.Drawing.Point(8, 321);
            this.dgvInformation.Name = "dgvInformation";
            this.dgvInformation.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.dgvInformation.RowHeadersWidth = 51;
            this.dgvInformation.Size = new System.Drawing.Size(623, 184);
            this.dgvInformation.TabIndex = 42;
            // 
            // tpDelete
            // 
            this.tpDelete.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.tpDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tpDelete.Controls.Add(this.txtSearchCase);
            this.tpDelete.Controls.Add(this.label4);
            this.tpDelete.Controls.Add(this.btnDeleteCase);
            this.tpDelete.Controls.Add(this.btnDisplayInfo);
            this.tpDelete.Controls.Add(this.cmbCaseID_Delete);
            this.tpDelete.Controls.Add(this.label3);
            this.tpDelete.Controls.Add(this.dgvInformationDelete);
            this.tpDelete.Controls.Add(this.lblInformation);
            this.tpDelete.Controls.Add(this.lnkHome_Delete);
            this.tpDelete.Location = new System.Drawing.Point(4, 22);
            this.tpDelete.Name = "tpDelete";
            this.tpDelete.Size = new System.Drawing.Size(836, 516);
            this.tpDelete.TabIndex = 2;
            this.tpDelete.Text = "Delete GBV Case";
            this.tpDelete.Click += new System.EventHandler(this.tpDelete_Click);
            // 
            // txtSearchCase
            // 
            this.txtSearchCase.Location = new System.Drawing.Point(634, 34);
            this.txtSearchCase.Name = "txtSearchCase";
            this.txtSearchCase.Size = new System.Drawing.Size(148, 20);
            this.txtSearchCase.TabIndex = 51;
            this.txtSearchCase.TextChanged += new System.EventHandler(this.txtSearchCase_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label4.Location = new System.Drawing.Point(631, 15);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(97, 16);
            this.label4.TabIndex = 50;
            this.label4.Text = "Search Case";
            // 
            // btnDeleteCase
            // 
            this.btnDeleteCase.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteCase.Location = new System.Drawing.Point(14, 467);
            this.btnDeleteCase.Name = "btnDeleteCase";
            this.btnDeleteCase.Size = new System.Drawing.Size(87, 39);
            this.btnDeleteCase.TabIndex = 12;
            this.btnDeleteCase.Text = "&Delete";
            this.tltRegister.SetToolTip(this.btnDeleteCase, "CLICK ALT + D:\r\n\r\nTo Delete the GBV Case;\r\nPLEASE NOTE! Clicking the Delete butto" +
        "n will delete\r\nthe selected GBV Case ID permanently\r\n");
            this.btnDeleteCase.UseVisualStyleBackColor = true;
            this.btnDeleteCase.Click += new System.EventHandler(this.btnDeleteVictim_Click);
            // 
            // btnDisplayInfo
            // 
            this.btnDisplayInfo.BackColor = System.Drawing.Color.LightGray;
            this.btnDisplayInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDisplayInfo.Location = new System.Drawing.Point(623, 240);
            this.btnDisplayInfo.Name = "btnDisplayInfo";
            this.btnDisplayInfo.Size = new System.Drawing.Size(160, 30);
            this.btnDisplayInfo.TabIndex = 11;
            this.btnDisplayInfo.Text = "Display &Information";
            this.tltDisplay.SetToolTip(this.btnDisplayInfo, "CLICK ALT + I:\r\n\r\nTo View/ Display the Information of GBV Cases\r\n");
            this.btnDisplayInfo.UseVisualStyleBackColor = false;
            this.btnDisplayInfo.Click += new System.EventHandler(this.btnDisplayInfo_Click);
            // 
            // cmbCaseID_Delete
            // 
            this.cmbCaseID_Delete.FormattingEnabled = true;
            this.cmbCaseID_Delete.Location = new System.Drawing.Point(10, 273);
            this.cmbCaseID_Delete.Name = "cmbCaseID_Delete";
            this.cmbCaseID_Delete.Size = new System.Drawing.Size(70, 21);
            this.cmbCaseID_Delete.TabIndex = 10;
            this.cmbCaseID_Delete.SelectedIndexChanged += new System.EventHandler(this.cmbCaseID_Delete_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.PowderBlue;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(10, 250);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(74, 20);
            this.label3.TabIndex = 9;
            this.label3.Text = "Case ID";
            // 
            // dgvInformationDelete
            // 
            this.dgvInformationDelete.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInformationDelete.Location = new System.Drawing.Point(8, 55);
            this.dgvInformationDelete.Name = "dgvInformationDelete";
            this.dgvInformationDelete.RowHeadersWidth = 51;
            this.dgvInformationDelete.Size = new System.Drawing.Size(775, 183);
            this.dgvInformationDelete.TabIndex = 8;
            // 
            // lblInformation
            // 
            this.lblInformation.AutoSize = true;
            this.lblInformation.BackColor = System.Drawing.Color.Honeydew;
            this.lblInformation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInformation.Location = new System.Drawing.Point(8, 39);
            this.lblInformation.Name = "lblInformation";
            this.lblInformation.Size = new System.Drawing.Size(141, 16);
            this.lblInformation.TabIndex = 7;
            this.lblInformation.Text = "Information Display";
            // 
            // lnkHome_Delete
            // 
            this.lnkHome_Delete.AutoSize = true;
            this.lnkHome_Delete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lnkHome_Delete.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lnkHome_Delete.DisabledLinkColor = System.Drawing.Color.Silver;
            this.lnkHome_Delete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lnkHome_Delete.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.lnkHome_Delete.LinkColor = System.Drawing.Color.Black;
            this.lnkHome_Delete.Location = new System.Drawing.Point(8, 13);
            this.lnkHome_Delete.Name = "lnkHome_Delete";
            this.lnkHome_Delete.Size = new System.Drawing.Size(51, 18);
            this.lnkHome_Delete.TabIndex = 2;
            this.lnkHome_Delete.TabStop = true;
            this.lnkHome_Delete.Text = "&Home";
            this.tltHome.SetToolTip(this.lnkHome_Delete, "CLICK ALT + H:\r\n\r\nTo go to the Home page;\r\nPlease Save your work before clicking " +
        "the\r\nHome Button, as it may be not saved\r\nand may be lost\r\n\r\n");
            this.lnkHome_Delete.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkHome_Delete_LinkClicked);
            // 
            // frmGBVCases
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(843, 542);
            this.Controls.Add(this.tbcGBVCases);
            this.Name = "frmGBVCases";
            this.Text = "frmGBVCases";
            this.Load += new System.EventHandler(this.frmGBVCases_Load);
            this.tbcGBVCases.ResumeLayout(false);
            this.tpAdd.ResumeLayout(false);
            this.tpAdd.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInformation)).EndInit();
            this.tpDelete.ResumeLayout(false);
            this.tpDelete.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInformationDelete)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabPage tpDelete;
        private System.Windows.Forms.TextBox txtSearchCase;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnDeleteCase;
        private System.Windows.Forms.Button btnDisplayInfo;
        private System.Windows.Forms.ComboBox cmbCaseID_Delete;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvInformationDelete;
        private System.Windows.Forms.Label lblInformation;
        private System.Windows.Forms.LinkLabel lnkHome_Delete;
        private System.Windows.Forms.TabPage tpAdd;
        private System.Windows.Forms.LinkLabel lnkHome_Add;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Button btnAddGBV;
        private System.Windows.Forms.Button btnDisplay;
        private System.Windows.Forms.ComboBox cmbVictimID_Add;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblDisplayed;
        private System.Windows.Forms.DataGridView dgvInformation;
        private System.Windows.Forms.ToolTip tltHome;
        private System.Windows.Forms.ToolTip tltDisplay;
        private System.Windows.Forms.ToolTip tltRegister;
        private System.Windows.Forms.ToolTip tltSearch;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cmbCaseTypes;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TabControl tbcGBVCases;
    }
}