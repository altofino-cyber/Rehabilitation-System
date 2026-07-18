using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RehabSystem
{
    public partial class frmHomePage : Form
    {
        public frmHomePage()
        {
            InitializeComponent();
        }

        private void maintainVictimsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddVictim addVictim = new frmAddVictim();
            this.Hide();
            addVictim.Show();
        }

        private void updateAVictimToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUpdateVictims updatefrm = new frmUpdateVictims();
            this.Hide();
            updatefrm.Show();
        }

        private void maintainStatusesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmStatuses status = new frmStatuses();
            this.Hide();
            status.Show();
        }

        private void maintainAppointmentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAppointments appoint = new frmAppointments();
            this.Hide();
            appoint.Show();
        }

        //Event Handler for GBV Cases Open form
        private void maintainCounsellorsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmGBVCases cases = new frmGBVCases();
            this.Hide();
            cases.Show();            
        }

        private void maintainCounsellorsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            frmCounsellor counsellor = new frmCounsellor();
            this.Hide();
            counsellor.Show();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void requestReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RequestReportFrm reports = new RequestReportFrm();
            this.Hide();
            reports.Show();
        }

        private void reportsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void gBVCasesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void frmHomePage_Load(object sender, EventArgs e)
        {

        }
    }
}
