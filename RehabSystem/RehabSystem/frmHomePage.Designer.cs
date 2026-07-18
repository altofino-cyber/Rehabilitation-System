
namespace RehabSystem
{
    partial class frmHomePage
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
            this.msMenu = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.victimsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.maintainVictimsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.updateAVictimToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.counsellorsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.maintainCounsellorsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gBVCasesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.msiGBVCases = new System.Windows.Forms.ToolStripMenuItem();
            this.appointmentsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.maintainAppointmentsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.maintainStatusesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.requestReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.msMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // msMenu
            // 
            this.msMenu.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.msMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.msMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.reportsToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.msMenu.Location = new System.Drawing.Point(0, 0);
            this.msMenu.Name = "msMenu";
            this.msMenu.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.msMenu.Size = new System.Drawing.Size(800, 24);
            this.msMenu.TabIndex = 1;
            this.msMenu.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.victimsToolStripMenuItem,
            this.counsellorsToolStripMenuItem,
            this.gBVCasesToolStripMenuItem,
            this.appointmentsToolStripMenuItem,
            this.statusesToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "&File";
            // 
            // victimsToolStripMenuItem
            // 
            this.victimsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.maintainVictimsToolStripMenuItem,
            this.updateAVictimToolStripMenuItem});
            this.victimsToolStripMenuItem.Name = "victimsToolStripMenuItem";
            this.victimsToolStripMenuItem.Size = new System.Drawing.Size(150, 22);
            this.victimsToolStripMenuItem.Text = "V&ictims";
            // 
            // maintainVictimsToolStripMenuItem
            // 
            this.maintainVictimsToolStripMenuItem.Name = "maintainVictimsToolStripMenuItem";
            this.maintainVictimsToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.maintainVictimsToolStripMenuItem.Size = new System.Drawing.Size(206, 22);
            this.maintainVictimsToolStripMenuItem.Text = "Add  Victim";
            this.maintainVictimsToolStripMenuItem.Click += new System.EventHandler(this.maintainVictimsToolStripMenuItem_Click);
            // 
            // updateAVictimToolStripMenuItem
            // 
            this.updateAVictimToolStripMenuItem.Name = "updateAVictimToolStripMenuItem";
            this.updateAVictimToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F2;
            this.updateAVictimToolStripMenuItem.Size = new System.Drawing.Size(206, 22);
            this.updateAVictimToolStripMenuItem.Text = "Update/Delete Victim";
            this.updateAVictimToolStripMenuItem.Click += new System.EventHandler(this.updateAVictimToolStripMenuItem_Click);
            // 
            // counsellorsToolStripMenuItem
            // 
            this.counsellorsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.maintainCounsellorsToolStripMenuItem});
            this.counsellorsToolStripMenuItem.Name = "counsellorsToolStripMenuItem";
            this.counsellorsToolStripMenuItem.Size = new System.Drawing.Size(150, 22);
            this.counsellorsToolStripMenuItem.Text = "Coun&sellors";
            // 
            // maintainCounsellorsToolStripMenuItem
            // 
            this.maintainCounsellorsToolStripMenuItem.Name = "maintainCounsellorsToolStripMenuItem";
            this.maintainCounsellorsToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F4;
            this.maintainCounsellorsToolStripMenuItem.Size = new System.Drawing.Size(205, 22);
            this.maintainCounsellorsToolStripMenuItem.Text = "Maintain Counsellors";
            this.maintainCounsellorsToolStripMenuItem.Click += new System.EventHandler(this.maintainCounsellorsToolStripMenuItem_Click);
            // 
            // gBVCasesToolStripMenuItem
            // 
            this.gBVCasesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.msiGBVCases});
            this.gBVCasesToolStripMenuItem.Name = "gBVCasesToolStripMenuItem";
            this.gBVCasesToolStripMenuItem.Size = new System.Drawing.Size(150, 22);
            this.gBVCasesToolStripMenuItem.Text = "G&BV Cases";
            this.gBVCasesToolStripMenuItem.Click += new System.EventHandler(this.gBVCasesToolStripMenuItem_Click);
            // 
            // msiGBVCases
            // 
            this.msiGBVCases.Name = "msiGBVCases";
            this.msiGBVCases.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.G)));
            this.msiGBVCases.Size = new System.Drawing.Size(221, 22);
            this.msiGBVCases.Text = "Maintain GBV Cases";
            this.msiGBVCases.Click += new System.EventHandler(this.maintainCounsellorsToolStripMenuItem1_Click);
            // 
            // appointmentsToolStripMenuItem
            // 
            this.appointmentsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.maintainAppointmentsToolStripMenuItem});
            this.appointmentsToolStripMenuItem.Name = "appointmentsToolStripMenuItem";
            this.appointmentsToolStripMenuItem.Size = new System.Drawing.Size(150, 22);
            this.appointmentsToolStripMenuItem.Text = "Appointments";
            // 
            // maintainAppointmentsToolStripMenuItem
            // 
            this.maintainAppointmentsToolStripMenuItem.Name = "maintainAppointmentsToolStripMenuItem";
            this.maintainAppointmentsToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F11;
            this.maintainAppointmentsToolStripMenuItem.Size = new System.Drawing.Size(228, 22);
            this.maintainAppointmentsToolStripMenuItem.Text = "Maintain Appointments ";
            this.maintainAppointmentsToolStripMenuItem.Click += new System.EventHandler(this.maintainAppointmentsToolStripMenuItem_Click);
            // 
            // statusesToolStripMenuItem
            // 
            this.statusesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.maintainStatusesToolStripMenuItem});
            this.statusesToolStripMenuItem.Name = "statusesToolStripMenuItem";
            this.statusesToolStripMenuItem.Size = new System.Drawing.Size(150, 22);
            this.statusesToolStripMenuItem.Text = "Statuses";
            // 
            // maintainStatusesToolStripMenuItem
            // 
            this.maintainStatusesToolStripMenuItem.Name = "maintainStatusesToolStripMenuItem";
            this.maintainStatusesToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.S)));
            this.maintainStatusesToolStripMenuItem.Size = new System.Drawing.Size(239, 22);
            this.maintainStatusesToolStripMenuItem.Text = "Maintain Statuses";
            this.maintainStatusesToolStripMenuItem.Click += new System.EventHandler(this.maintainStatusesToolStripMenuItem_Click);
            // 
            // reportsToolStripMenuItem
            // 
            this.reportsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.requestReportToolStripMenuItem});
            this.reportsToolStripMenuItem.Name = "reportsToolStripMenuItem";
            this.reportsToolStripMenuItem.Size = new System.Drawing.Size(59, 20);
            this.reportsToolStripMenuItem.Text = "Rep&orts";
            this.reportsToolStripMenuItem.Click += new System.EventHandler(this.reportsToolStripMenuItem_Click);
            // 
            // requestReportToolStripMenuItem
            // 
            this.requestReportToolStripMenuItem.Name = "requestReportToolStripMenuItem";
            this.requestReportToolStripMenuItem.Size = new System.Drawing.Size(154, 22);
            this.requestReportToolStripMenuItem.Text = "Request Report";
            this.requestReportToolStripMenuItem.Click += new System.EventHandler(this.requestReportToolStripMenuItem_Click);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(38, 20);
            this.exitToolStripMenuItem.Text = "E&xit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // frmHomePage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::RehabSystem.Properties.Resources.WhatsApp_Image_2025_08_30_at_15_201;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.msMenu);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.msMenu;
            this.Name = "frmHomePage";
            this.Text = "Home Page";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmHomePage_Load);
            this.msMenu.ResumeLayout(false);
            this.msMenu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip msMenu;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem maintainVictimsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem updateAVictimToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem counsellorsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem gBVCasesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem appointmentsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem statusesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem maintainCounsellorsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem msiGBVCases;
        private System.Windows.Forms.ToolStripMenuItem maintainAppointmentsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem maintainStatusesToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem victimsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem requestReportToolStripMenuItem;
    }
}

