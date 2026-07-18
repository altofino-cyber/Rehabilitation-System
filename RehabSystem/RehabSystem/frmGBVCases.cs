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
    public partial class frmGBVCases : Form
    {
        SqlConnection conn;
        SqlCommand cmd;
        public String conStr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=RehabilitationDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False";
        SqlDataAdapter adapt;
        DataSet ds;
        //this code select today's date and store it into a varible called todaydate
        DateTime todaydate = DateTime.Now;

        public frmGBVCases()
        {
            InitializeComponent();
        }

        private void lnkHome_Delete_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmHomePage home = new frmHomePage();
            this.Hide();
            home.Show();
        }

        private void lnkHome_Add_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmHomePage home = new frmHomePage();
            this.Hide();
            home.Show();
        }

        private void btnAddGBV_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbVictimID_Add.SelectedIndex == -1)
                {
                    MessageBox.Show("Both Victim ID and Case Type must be selected.",
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using (SqlConnection conn = new SqlConnection(conStr))
                {
                    conn.Open();

                    // Step 1: Insert new case into GBVCASES
                    string insertCase = @"INSERT INTO GBVCASES (CaseType) 
                                  OUTPUT INSERTED.Case_ID 
                                  VALUES (@CaseType)";

                    int newCaseID;
                    using (SqlCommand cmdInsertCase = new SqlCommand(insertCase, conn))
                    {
                        cmdInsertCase.Parameters.AddWithValue("@CaseType", cmbCaseTypes.SelectedItem.ToString());
                        newCaseID = (int)cmdInsertCase.ExecuteScalar(); // Get the new Case_ID
                    }

                    // Step 2: Link Victim_ID to new Case_ID in GBV_VICTIMS
                    string insertLink = @"INSERT INTO GBV_VICTIMS (Victim_ID, Case_ID, ReportedDate) 
                                  VALUES (@Victim_ID, @Case_ID, @ReportedDate)";

                    using (SqlCommand cmdLink = new SqlCommand(insertLink, conn))
                    {
                        cmdLink.Parameters.AddWithValue("@Victim_ID", cmbVictimID_Add.SelectedValue);
                        cmdLink.Parameters.AddWithValue("@Case_ID", newCaseID);
                        cmdLink.Parameters.Add("@ReportedDate", SqlDbType.Date).Value = DateTime.Today;

                        cmdLink.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Case added and linked to victim successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbVictimID_Add.SelectedIndex = -1;
                cmbCaseTypes.SelectedIndex = -1;
                DisplayAfterAdd();
                LoadComboBoxes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        public void DisplayAfterAdd()
        {
            try
            {
                using (conn = new SqlConnection(conStr))
                {
                    conn.Open();
                    string query = @"SELECT c.Case_ID, c.CaseType, v.Victim_ID, v.FirstName,
                                    v.LastName, gv.ReportedDate FROM GBVCASES c INNER JOIN GBV_VICTIMS gv ON c.Case_ID = gv.Case_ID
                                    INNER JOIN VICTIMS v ON gv.Victim_ID = v.Victim_ID";

                    using (cmd = new SqlCommand(query, conn))
                    {
                        ds = new DataSet();
                        adapt = new SqlDataAdapter();
                        adapt.SelectCommand = cmd;
                        adapt.Fill(ds, "GBV_VICTIMS");

                        dgvInformation.DataSource = ds.Tables["GBV_VICTIMS"];
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            try
            {
                DisplayAfterAdd();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        public void DisplayAfterDelete()
        {
            try
            {
                using (conn = new SqlConnection(conStr))
                {
                    conn.Open();
                    string query = @"SELECT 
                                        c.Case_ID,
                                        c.CaseType,
                                        v.Victim_ID,
                                        v.FirstName,
                                        v.LastName,
                                        gv.ReportedDate
                                        FROM GBVCASES c
                                        INNER JOIN GBV_VICTIMS gv ON c.Case_ID = gv.Case_ID
                                        INNER JOIN VICTIMS v ON gv.Victim_ID = v.Victim_ID";

                    using (cmd = new SqlCommand(query, conn))
                    {
                        ds = new DataSet();
                        adapt = new SqlDataAdapter();
                        adapt.SelectCommand = cmd;
                        adapt.Fill(ds, "GBV_VICTIMS");

                        dgvInformationDelete.DataSource = ds.Tables["GBV_VICTIMS"];
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void btnDisplayInfo_Click(object sender, EventArgs e)
        {
            try
            {
                DisplayAfterDelete();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnDeleteVictim_Click(object sender, EventArgs e)
        {

            try
            {
                if (cmbCaseID_Delete.SelectedIndex == -1)
                {
                    MessageBox.Show("Case ID should be selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    cmbCaseID_Delete.Focus();
                }
                else
                {
                    

                    // Confirmation before saving
                    DialogResult confirm = MessageBox.Show("Are you sure you want to Delete this GBV CASE? \nPlease NOTE! Clicking (Yes) Will delete the information permanently!", "\nPlease confirm the deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (confirm == DialogResult.No) // user cancels
                    {
                        return; // do not save
                    }

                    using (conn = new SqlConnection(conStr))
                    {
                        conn.Open();
                        using (cmd = new SqlCommand("DELETE FROM GBVCASES WHERE Case_ID = @Case_ID", conn))
                        {
                            cmd.Parameters.AddWithValue("@Case_ID", cmbCaseID_Delete.SelectedValue);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show(@"GBV CASE has been deleted successfully!", "Success", 
                                      MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                    cmbCaseID_Delete.SelectedIndex = -1;

                    MessageBox.Show(@"Please Click Display Information To see the changes", "CONFIRM DELETION",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadComboBoxes();
                    DisplayAfterDelete();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        

        private void frmGBVCases_Load(object sender, EventArgs e)
        {
            try
            {
                using (conn = new SqlConnection(conStr))
                {
                    conn.Open();
                    using (cmd = new SqlCommand("SELECT Victim_ID FROM VICTIMS", conn))
                    {
                        adapt = new SqlDataAdapter();
                        ds = new DataSet();
                        adapt.SelectCommand = cmd;
                        adapt.Fill(ds, "VICTIMS");

                        cmbVictimID_Add.DataSource = ds.Tables["VICTIMS"];
                        cmbVictimID_Add.DisplayMember = "Victim_ID";   // What shows in the dropdown
                        cmbVictimID_Add.ValueMember = "Victim_ID";     // The actual value behind it

                        cmbVictimID_Add.SelectedIndex = -1;
                    }
                }

                using (conn = new SqlConnection(conStr))
                {
                    conn.Open();
                    using (cmd = new SqlCommand("SELECT Case_ID FROM GBVCASES", conn))
                    {
                        adapt = new SqlDataAdapter(cmd);
                        ds = new DataSet();

                        adapt.SelectCommand = cmd;
                        adapt.Fill(ds, "GBVCASES");

                        cmbCaseID_Delete.DataSource = ds.Tables["GBVCASES"];
                        cmbCaseID_Delete.DisplayMember = "Case_ID";   // What shows in the dropdown
                        cmbCaseID_Delete.ValueMember = "Case_ID";     // The actual value behind it
                        cmbCaseID_Delete.SelectedIndex = -1;
                    }
                }

            }
            catch (SqlException error)
            {
                MessageBox.Show(error.Message);
            }
        }

        private void cmbVictimID_Add_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbVictimID_Add.SelectedIndex == -1 || cmbVictimID_Add.SelectedValue == null)
                    return;

                int victimId;
                if (int.TryParse(cmbVictimID_Add.SelectedValue.ToString(), out victimId))
                {
                    using (conn = new SqlConnection(conStr))
                    {
                        conn.Open();
                        string selected = @"SELECT * FROM VICTIMS WHERE Victim_ID = @VictimID";
                        using (cmd = new SqlCommand(selected, conn))
                        {
                            cmd.Parameters.AddWithValue("@VictimID", victimId);

                            ds = new DataSet();
                            adapt = new SqlDataAdapter();
                            adapt.SelectCommand = cmd;
                            adapt.Fill(ds, "Victims");

                            dgvInformation.DataSource = ds;
                            dgvInformation.DataMember = "Victims";
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error Occurred (Victim selection): " + ex.Message);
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
                    string query = "SELECT * FROM GBVCASES WHERE CaseType  LIKE '%" + txtSearch.Text + "%'";
                    using (adapt = new SqlDataAdapter(query, conn))
                    {
                        adapt.Fill(ds, "type");
                        dgvInformation.DataSource = ds;
                        dgvInformation.DataMember = "type";
                    }
                }

            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error occured: " + ex.Message);
            }
        }

        private void txtSearchCase_TextChanged(object sender, EventArgs e)
        {
            try
            {
                ds = new DataSet();
                using (conn = new SqlConnection(conStr))
                {
                    conn.Open();
                    string query = "SELECT * FROM GBVCASES WHERE CaseType  LIKE '%" + txtSearchCase.Text + "%'";
                    using (adapt = new SqlDataAdapter(query, conn))
                    {
                        adapt.Fill(ds, "Case");
                        dgvInformationDelete.DataSource = ds;
                        dgvInformationDelete.DataMember = "Case";
                    }
                }

            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error occured: " + ex.Message);
            }
        }

        private void cmbCaseID_Delete_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbCaseID_Delete.SelectedIndex == -1 || cmbCaseID_Delete.SelectedValue == null)
                    return;

                int caseId;
                if (int.TryParse(cmbCaseID_Delete.SelectedValue.ToString(), out caseId))
                {
                    using (conn = new SqlConnection(conStr))
                    {
                        conn.Open();
                        string selected_delete = @"SELECT * FROM GBVCASES WHERE Case_ID = @CaseID";
                        using (cmd = new SqlCommand(selected_delete, conn))
                        {
                            cmd.Parameters.AddWithValue("@CaseID", caseId);

                            ds = new DataSet();
                            adapt = new SqlDataAdapter();
                            adapt.SelectCommand = cmd;
                            adapt.Fill(ds, "Cases");

                            dgvInformationDelete.DataSource = ds;
                            dgvInformationDelete.DataMember = "Cases";
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error Occurred (Delete Form ComboBox CaseID): " + ex.Message);
            }
        }

        private void cmbCaseID_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void LoadComboBoxes()
        {
            try
            {
                using (conn = new SqlConnection(conStr))
                {
                    conn.Open();

                    // Load Victims
                    using (cmd = new SqlCommand("SELECT Victim_ID FROM VICTIMS", conn))
                    {
                        adapt = new SqlDataAdapter(cmd);
                        ds = new DataSet();
                        adapt.Fill(ds, "VICTIMS");

                        cmbVictimID_Add.DataSource = ds.Tables["VICTIMS"];
                        cmbVictimID_Add.DisplayMember = "Victim_ID";
                        cmbVictimID_Add.ValueMember = "Victim_ID";
                        cmbVictimID_Add.SelectedIndex = -1;
                    }

                    // Load Cases for Delete
                    using (cmd = new SqlCommand("SELECT Case_ID FROM GBVCASES", conn))
                    {
                        adapt = new SqlDataAdapter(cmd);
                        ds = new DataSet();
                        adapt.Fill(ds, "GBVCASES");

                        cmbCaseID_Delete.DataSource = ds.Tables["GBVCASES"];
                        cmbCaseID_Delete.DisplayMember = "Case_ID";
                        cmbCaseID_Delete.ValueMember = "Case_ID";
                        cmbCaseID_Delete.SelectedIndex = -1;
                    }

                    // Load Cases for Add (junction)
                  
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading ComboBoxes: " + ex.Message);
            }
        }

        private void cmbCaseTypes_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void tpDelete_Click(object sender, EventArgs e)
        {

        }

        private void tpAdd_Click(object sender, EventArgs e)
        {

        }
    }
}
