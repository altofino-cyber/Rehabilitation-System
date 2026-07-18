using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace RehabSystem
{
    public partial class frmStatuses : Form
    {
        private bool isvalid = true;
        string conStr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=RehabilitationDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False";
        SqlConnection conn;
        SqlCommand cmd;
        SqlDataAdapter adap;
        DataSet ds;
        public frmStatuses()
        {
            InitializeComponent();
        }
        private void validate()
        {
            //validating Victim ID and Case ID
            if (cmbVictimID.SelectedIndex == -1)
            {
                isvalid = false;
                MessageBox.Show("Victim ID should be selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

         

            if (cmbStageProg.SelectedIndex == -1)
            {
                isvalid = false;
                MessageBox.Show("Progress Stage should be selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!rdoEscalatedUrgent.Checked && !rdoOpen.Checked && !rdoPendingFollowup.Checked && rdoReferred.Checked && rdoResolvedClosed.Checked && rdoUnderInves.Checked)
            {
                isvalid = false;
                MessageBox.Show("Progress Stage should be selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void lnkDeleteHome_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            frmHomePage home = new frmHomePage();
            this.Hide();
            home.ShowDialog();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmHomePage home = new frmHomePage();
            this.Hide();
            home.ShowDialog();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmHomePage home = new frmHomePage();
            this.Hide();
            home.ShowDialog();
        }

        private void cmbStatusId_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                using (conn = new SqlConnection(conStr))
                {
                    conn.Open();
                    string selected_update = @"SELECT * FROM STATUS WHERE Status_ID = '" + cmbStatusID_Update.SelectedValue + "'";
                    using (cmd = new SqlCommand(selected_update, conn))
                    {
                        ds = new DataSet();
                        adap = new SqlDataAdapter();
                        adap.SelectCommand = cmd;
                        adap.Fill(ds, "Status");

                        dgvDisplayDelete.DataSource = ds;
                        dgvDisplayDelete.DataMember = "Status";
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error Occured" + ex.Message);
            }
        }

        public void DisplayAfterAdd()
        {
            try
            {
                using (conn = new SqlConnection(conStr))
                {
                    conn.Open();
                    string query = @"SELECT * FROM STATUS";
                    using (cmd = new SqlCommand(query, conn))
                    {
                        ds = new DataSet();
                        adap = new SqlDataAdapter();
                        adap.SelectCommand = cmd;
                        adap.Fill(ds, "Status");

                        dgvInformation.DataSource = ds;
                        dgvInformation.DataMember = "Status";
                    }
                }
            }
            catch (SqlException error)
            {
                MessageBox.Show("Error Trying to display the Information after adding Status: " + error.Message);
            }
        }

        public void DisplayAfterUpdate()
        {
            try
            {
                using (conn = new SqlConnection(conStr))
                {
                    conn.Open();
                    string query = @"SELECT * FROM STATUS";
                    using (cmd = new SqlCommand(query, conn))
                    {
                        ds = new DataSet();
                        adap = new SqlDataAdapter();
                        adap.SelectCommand = cmd;
                        adap.Fill(ds, "Status");

                        dgvViewUpdatedStatus.DataSource = ds;
                        dgvViewUpdatedStatus.DataMember = "Status";
                    }
                }
            }
            catch (SqlException error)
            {
                MessageBox.Show("Error Trying to display the Information after Updating Status: " + error.Message);
            }
        }

        public void DisplayAfterDelete()
        {
            try
            {
                using (conn = new SqlConnection(conStr))
                {
                    conn.Open();
                    string query = @"SELECT * FROM STATUS";
                    using (cmd = new SqlCommand(query, conn))
                    {
                        ds = new DataSet();
                        adap = new SqlDataAdapter();
                        adap.SelectCommand = cmd;
                        adap.Fill(ds, "Status");

                        dgvDisplayDelete.DataSource = ds;
                        dgvDisplayDelete.DataMember = "Status";
                    }
                }
            }
            catch (SqlException error)
            {
                MessageBox.Show("Error Trying to display the Information after Deleting Status: " + error.Message);
            }
        }

        private void btnAddStatus_Click(object sender, EventArgs e)
        {
            int caseID;
            try
            {
                string prescription = "";

                isvalid = true;
                //calling my validation method
                validate();
                if (rdoOpen.Checked)
                {
                    prescription = "Open";
                }
                else if (rdoPendingFollowup.Checked)
                {
                    prescription = "Pending Follow Up";
                }
                else if (rdoEscalatedUrgent.Checked)
                {
                    prescription = "Escalated / Ugent";
                }
                else if (rdoReferred.Checked)
                {
                    prescription = "Referred";
                }
                else if (rdoResolvedClosed.Checked)
                {
                    prescription = "Resolved / Closed";
                }
                else if (rdoUnderInves.Checked)
                {
                    prescription = "Under Investigation";
                }

                // Confirmation before saving
                DialogResult confirm = MessageBox.Show("Are you sure you want to add this Status?", "Please Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm == DialogResult.No) // user cancels
                {
                    return; // do not save
                }
                

                using (SqlConnection conn = new SqlConnection(conStr))
                {
                    conn.Open();

                    // Step 1: Get Case_ID for the Victim
                    string getCaseID = @"SELECT TOP 1 Case_ID FROM GBV_VICTIMS WHERE Victim_ID = @Victim_ID ORDER BY ReportedDate DESC";

                    using (SqlCommand cmd = new SqlCommand(getCaseID, conn))
                    {
                        cmd.Parameters.AddWithValue("@Victim_ID", cmbVictimID.SelectedValue);
                        object result = cmd.ExecuteScalar();

                        if (result == null)
                        {
                            MessageBox.Show("No case found for this victim.");
                            return;
                        }

                        caseID = Convert.ToInt32(result);
                    }

                    // Step 2: Insert into STATUS
                    string insertStatus = @"INSERT INTO STATUS (Case_ID, Victim_ID, ProgStage, Prescription)
                            VALUES (@Case_ID, @Victim_ID, @ProgStage, @Prescription)";

                    using (SqlCommand cmd = new SqlCommand(insertStatus, conn))
                    {
                        cmd.Parameters.AddWithValue("@Case_ID", caseID);
                        cmd.Parameters.AddWithValue("@Victim_ID", cmbVictimID.SelectedValue);
                        cmd.Parameters.AddWithValue("@ProgStage", cmbStageProg.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Prescription", prescription);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Status has been added successfully!", "Success", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                DisplayAfterAdd();
                
                cmbVictimID.SelectedIndex = -1;
                cmbStageProg.SelectedIndex = -1;
                rdoUnderInves.Checked = false;
                rdoResolvedClosed.Checked = false;
                rdoReferred.Checked = false;
                rdoPendingFollowup.Checked = false;
                rdoEscalatedUrgent.Checked = false;
                rdoOpen.Checked = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Trying to Add Status: " + ex.Message);
            }
        }

        private void btnViewInfo_Click(object sender, EventArgs e)
        {
            try
            {
                using (conn = new SqlConnection(conStr))
                {
                    conn.Open();
                    string selected_update = @"SELECT * FROM STATUS WHERE Status_ID = '" + cmbStatusID_Update.SelectedValue + "'";
                    using (cmd = new SqlCommand(selected_update, conn))
                    {
                        ds = new DataSet();
                        adap = new SqlDataAdapter();
                        adap.SelectCommand = cmd;
                        adap.Fill(ds, "Status");

                        dgvViewUpdatedStatus.DataSource = ds;
                        dgvViewUpdatedStatus.DataMember = "Status";
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error Occured" + ex.Message);
            }
        }

        private void rdoPendingFollowup_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {

                if (cmbStatusID_Update.SelectedIndex == -1)
                {

                    MessageBox.Show("Status ID should be selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {

                    string prescription = "";

                    isvalid = true;
                    //calling my validation method
                    validate();
                    if (rdoOpen.Checked)
                    {
                        prescription = "Open";
                    }
                    else if (rdoPendingFollowup.Checked)
                    {
                        prescription = "Pending Follow Up";
                    }
                    else if (rdoEscalatedUrgent.Checked)
                    {
                        prescription = "Escalated / Ugent";
                    }
                    else if (rdoReferred.Checked)
                    {
                        prescription = "Referred";
                    }
                    else if (rdoResolvedClosed.Checked)
                    {
                        prescription = "Resolved / Closed";
                    }
                    else if (rdoUnderInves.Checked)
                    {
                        prescription = "Under Investigation";
                    }

                    if (cmbStatusID_Update == null)
                    {
                        MessageBox.Show("There are no statuses made yet");
                    }
                    else
                    {
                        // Confirmation before saving
                        DialogResult confirm = MessageBox.Show("Are you sure you want to Update this Status?", "Please Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (confirm == DialogResult.No) // user cancels
                        {
                            return; // do not save
                        }
                        using (conn = new SqlConnection(conStr))
                        {
                            conn.Open();
                            using (cmd = new SqlCommand("UPDATE STATUS SET ProgStage = @ProgStage, Prescription = @Prescription WHERE Status_ID = @Status_ID", conn))
                            {
                                
                                cmd.Parameters.AddWithValue("@Status_ID", cmbStatusID_Update.SelectedValue);
                                cmd.Parameters.AddWithValue("@ProgStage", cmbProgress_Update.SelectedItem.ToString());
                                cmd.Parameters.AddWithValue("@Prescription", prescription);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        MessageBox.Show("Status has been Updated successfully!", "Success", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                        DisplayAfterUpdate();
                        cmbStatusID_Update.SelectedIndex = -1;
                        rdoUnderInves2.Checked = false;
                        rdoEscalatedUrgent2.Checked = false;
                        rdoOpen2.Checked = false;
                        rdoPendingFollowup2.Checked = false;
                        rdoReferred2.Checked = false;
                        rdoResolvedClosed2.Checked = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error While trying to update Status: " + ex.Message);
            }
        }

        private void btnStatusDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbStatusId.SelectedIndex == -1)
                {

                    MessageBox.Show("Status ID should be selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    // Confirmation before saving
                    DialogResult confirm = MessageBox.Show("Are you sure you want to Delete this Status?", "Please Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (confirm == DialogResult.No) // user cancels
                    {
                        return; // do not save
                    }
                    using (conn = new SqlConnection(conStr))
                    {
                        conn.Open();
                        using (cmd = new SqlCommand("DELETE FROM STATUS WHERE Status_ID = @Status_ID", conn))
                        {
                          
                            cmd.Parameters.AddWithValue("@Status_ID", cmbStatusId.SelectedValue);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Status has been Deleted successfully!", "Success", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                    DisplayAfterDelete();
                    cmbStatusId.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Occured While trying to delete Status: " + ex.Message);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                ds = new DataSet();
                using (conn = new SqlConnection(conStr))
                {
                    conn.Open();
                    string query = "SELECT * FROM STATUS WHERE Case_ID  LIKE '%" + txtSearch.Text + "'";
                    using (adap = new SqlDataAdapter(query, conn))
                    {
                        adap.Fill(ds, "Status");
                        dgvInformation.DataSource = ds;
                        dgvInformation.DataMember = "Status";
                    }
                }

            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error occured: " + ex.Message);
            }
        }

        private void txtSearchCase_Delete_TextChanged(object sender, EventArgs e)
        {
            try
            {
                ds = new DataSet();
                using (conn = new SqlConnection(conStr))
                {
                    conn.Open();
                    string query = "SELECT * FROM STATUS WHERE Case_ID  LIKE '%" + txtSearchCase_Delete.Text + "'";
                    using (adap = new SqlDataAdapter(query, conn))
                    {
                        adap.Fill(ds, "Status");
                        dgvDisplayDelete.DataSource = ds;
                        dgvDisplayDelete.DataMember = "Status";
                    }
                }

            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error occured: " + ex.Message);
            }
        }

        private void txtSearchCaseStatus_TextChanged(object sender, EventArgs e)
        {
            try
            {
                ds = new DataSet();
                using (conn = new SqlConnection(conStr))
                {
                    conn.Open();
                    string query = "SELECT * FROM STATUS WHERE Case_ID  LIKE '%" + txtSearchCaseStatus.Text + "'";
                    using (adap = new SqlDataAdapter(query, conn))
                    {
                        adap.Fill(ds, "Status");
                        dgvViewUpdatedStatus.DataSource = ds;
                        dgvViewUpdatedStatus.DataMember = "Status";
                    }
                }

            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error occured: " + ex.Message);
            }
        }

        private void frmStatuses_Load(object sender, EventArgs e)
        {
            try
            {
                //Populating on the Add Form
                using (conn = new SqlConnection(conStr))
                {
                    conn.Open();
                    string sql_Select = @"SELECT Victim_ID FROM VICTIMS";
                    using (cmd = new SqlCommand(sql_Select, conn))
                    {
                        ds = new DataSet();
                        SqlDataAdapter adpt1 = new SqlDataAdapter();
                        adpt1.SelectCommand = cmd;
                        adpt1.Fill(ds, "Victim");

                        cmbVictimID.DisplayMember = "Victim_ID";
                        cmbVictimID.ValueMember = "Victim_ID";
                        cmbVictimID.DataSource = ds.Tables["Victim"];
                    }
                }

               

                using (SqlConnection conn = new SqlConnection(conStr))
                {
                    conn.Open();
                    string sql_Select = @"SELECT Status_ID FROM STATUS";
                    using (cmd = new SqlCommand(sql_Select, conn))
                    {
                        ds = new DataSet();
                        SqlDataAdapter adpt2 = new SqlDataAdapter();
                        adpt2.SelectCommand = cmd;
                        adpt2.Fill(ds, "Status");

                        cmbStatusID_Update.DisplayMember = "Status_ID";
                        cmbStatusID_Update.ValueMember = "Status_ID";
                        cmbStatusID_Update.DataSource = ds.Tables["Status"];
                    }
                }

                using (SqlConnection conn = new SqlConnection(conStr))
                {
                    conn.Open();
                    string sql_Select = @"SELECT Status_ID FROM STATUS";
                    using (cmd = new SqlCommand(sql_Select, conn))
                    {
                        ds = new DataSet();
                        SqlDataAdapter adpt2 = new SqlDataAdapter();
                        adpt2.SelectCommand = cmd;
                        adpt2.Fill(ds, "Status");

                        cmbStatusId.DisplayMember = "Status_ID";
                        cmbStatusId.ValueMember = "Status_ID";
                        cmbStatusId.DataSource = ds.Tables["Status"];
                    }
                }
                cmbVictimID.SelectedIndex = -1;
               
                cmbStatusID_Update.SelectedIndex = -1;
                cmbStatusId.SelectedIndex = -1;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error occured While trying to populate the ComboBoxes: " + ex.Message);
            }
        }

        private void cmbVictimID_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbVictimID.SelectedIndex > 0)
                {
                    MessageBox.Show(@"PLEASE NOTE! YOU MAY WANT TO CHECK THE INFORMATION OF THE (VICTIM) YOU ARE SELECTING, SHOWN ABOVE", "CONFIRM",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                using (conn = new SqlConnection(conStr))
                {
                    conn.Open();
                    string selected_update = @"SELECT * FROM VICTIMS WHERE Victim_ID = '" + cmbVictimID.SelectedValue + "'";
                    using (cmd = new SqlCommand(selected_update, conn))
                    {
                        ds = new DataSet();
                        adap = new SqlDataAdapter();
                        adap.SelectCommand = cmd;
                        adap.Fill(ds, "Victims");

                        dgvInformation.DataSource = ds;
                        dgvInformation.DataMember = "Victims";
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error Occured" + ex.Message);
            }
        }

        private void cmbCaseID_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void cmbStatusID_Update_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                using (conn = new SqlConnection(conStr))
                {
                    conn.Open();
                    string selected_update = @"SELECT * FROM STATUS WHERE Status_ID = '" + cmbStatusID_Update.SelectedValue + "'";
                    using (cmd = new SqlCommand(selected_update, conn))
                    {
                        ds = new DataSet();
                        adap = new SqlDataAdapter();
                        adap.SelectCommand = cmd;
                        adap.Fill(ds, "Status");

                        dgvViewUpdatedStatus.DataSource = ds;
                        dgvViewUpdatedStatus.DataMember = "Status";
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error Occured" + ex.Message);
            }
        }

        private void tpAdd_Click(object sender, EventArgs e)
        {

        }

        private void tpUpdate_Click(object sender, EventArgs e)
        {

        }
    }
}
