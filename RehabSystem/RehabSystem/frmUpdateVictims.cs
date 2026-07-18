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
    public partial class frmUpdateVictims : Form
    {
        string conString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=RehabilitationDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False";
        SqlConnection conn;
        SqlCommand cmd;
        SqlDataAdapter adpt;
        DataSet ds;
        public frmUpdateVictims()
        {
            InitializeComponent();
            DisplayInfornation();
        }

        private void lnkHomePage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmHomePage home = new frmHomePage();
            this.Hide();
            home.ShowDialog();
        }

        private void lnkDeleteHome_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmHomePage home = new frmHomePage();
            this.Hide();
            home.ShowDialog();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string surname, contact, email;

            try
            {
                surname = txtSurname.Text;
                contact = txtContact.Text;
                email = txtEmail.Text;

               if(cmbVictimId_Update.SelectedIndex == -1)
                {
                    MessageBox.Show("Victim ID should be selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    // Confirmation before saving
                    DialogResult confirm = MessageBox.Show("Are you sure you want to Update this victim?", "\nPlease confirm the deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (confirm == DialogResult.No) // user cancels
                    {
                        return; // do not save
                    }

                    using (conn = new SqlConnection(conString))
                    {
                        conn.Open();
                        using (cmd = new SqlCommand("updateVictim", conn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@Victim_ID", cmbVictimId_Update.SelectedValue);
                            cmd.Parameters.AddWithValue("@LastName", surname);
                            cmd.Parameters.AddWithValue("@ContactNumber", contact);
                            cmd.Parameters.AddWithValue("@Email", email);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Victim has been Updated successfully!", "Success", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                    txtSurname.Clear();
                    txtContact.Clear();
                    txtEmail.Clear();
                    cmbVictimId_Update.SelectedIndex = -1;
                }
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
                if (cmbVictimId_Delete.SelectedIndex == -1)
                {
                    MessageBox.Show("Victim ID should be selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    // Confirmation before saving
                    DialogResult confirm = MessageBox.Show("Are you sure you want to Delete this victim? \nPlease NOTE! Clicking (Yes) Will delete the information permanently!", "\nPlease confirm the deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (confirm == DialogResult.No) // user cancels
                    {
                        return; // do not save
                    }
                    
                    using (conn = new SqlConnection(conString))
                    {
                        conn.Open();
                        using (cmd = new SqlCommand("deleteVictim", conn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@Victim_ID", cmbVictimId_Delete.SelectedValue);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    cmbVictimId_Delete.SelectedIndex = -1;
                    cmbVictimId_Update.SelectedIndex = -1;

                    MessageBox.Show("Victim has been deleted successfully!", "Success", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (conn = new SqlConnection(conString))
                {
                    conn.Open();
                    string sql_select = "SELECT * FROM VICTIMS";
                    using (cmd = new SqlCommand(sql_select, conn))
                    {
                        ds = new DataSet();
                        adpt = new SqlDataAdapter();
                        adpt.SelectCommand = cmd;
                        adpt.Fill(ds, "VICTIMS");

                        dgvDisplayInfo_Delete.DataSource = ds;
                        dgvDisplayInfo_Delete.DataMember = "VICTIMS";
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error Occured: " + ex.Message);
            }
        }

        public void DisplayInfornation()
        {
            using (conn = new SqlConnection(conString))
            {
                conn.Open();
                string sql_select = "SELECT * FROM VICTIMS";
                using (cmd = new SqlCommand(sql_select, conn))
                {
                    ds = new DataSet();
                    adpt = new SqlDataAdapter();
                    adpt.SelectCommand = cmd;
                    adpt.Fill(ds, "VICTIMS");

                    dgvDisplayInfo_Update.DataSource = ds;
                    dgvDisplayInfo_Update.DataMember = "VICTIMS";
                }
            }
        }
        private void btnDisplayInformation_Click(object sender, EventArgs e)
        {
            try
            {
                DisplayInfornation();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error Occured: " + ex.Message);
            }
        }

        private void frmUpdateVictims_Load(object sender, EventArgs e)
        {
            try
            {
                using (conn = new SqlConnection(conString))
                {
                    conn.Open();
                    string sql_Select = @"SELECT Victim_ID FROM VICTIMS";
                    using (cmd = new SqlCommand(sql_Select, conn))
                    {
                        ds = new DataSet();
                        SqlDataAdapter adpt1 = new SqlDataAdapter();
                        adpt1.SelectCommand = cmd;
                        adpt1.Fill(ds, "Victim");

                        cmbVictimId_Update.DisplayMember = "Victim_ID";
                        cmbVictimId_Update.ValueMember = "Victim_ID";
                        cmbVictimId_Update.DataSource = ds.Tables["Victim"];
                    }
                }

                using (SqlConnection conn = new SqlConnection(conString))
                {
                    conn.Open();
                    string sql_Select = @"SELECT Victim_ID FROM VICTIMS";
                    using (cmd = new SqlCommand(sql_Select, conn))
                    {
                        ds = new DataSet();
                        SqlDataAdapter adpt2 = new SqlDataAdapter();
                        adpt2.SelectCommand = cmd;
                        adpt2.Fill(ds, "Victim");
                        
                        cmbVictimId_Delete.DisplayMember = "Victim_ID";
                        cmbVictimId_Delete.ValueMember = "Victim_ID";
                        cmbVictimId_Delete.DataSource = ds.Tables["Victim"];
                    }
                }
                cmbVictimId_Delete.SelectedIndex = -1;
                cmbVictimId_Update.SelectedIndex = -1;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error occured: " + ex.Message);
            }
        }

        private void cmbVictimId_Delete_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                using (conn = new SqlConnection(conString))
                {
                    conn.Open();
                    string selected = @"SELECT * FROM VICTIMS WHERE Victim_ID = '" + cmbVictimId_Delete.SelectedValue +"'";
                    using(cmd = new SqlCommand(selected, conn))
                    {
                        ds = new DataSet();
                        adpt = new SqlDataAdapter();
                        adpt.SelectCommand = cmd;
                        adpt.Fill(ds, "Victims");

                        dgvDisplayInfo_Delete.DataSource = ds;
                        dgvDisplayInfo_Delete.DataMember = "Victims";
                    }
                }
            }
            catch(SqlException ex)
            {
                MessageBox.Show("Error Occured" + ex.Message);
            }
        }

        private void cmbVictimId_Update_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                using (conn = new SqlConnection(conString))
                {
                    conn.Open();
                    string selected_update = @"SELECT * FROM VICTIMS WHERE Victim_ID = '" + cmbVictimId_Update.SelectedValue + "'";
                    using (cmd = new SqlCommand(selected_update, conn))
                    {
                        ds = new DataSet();
                        adpt = new SqlDataAdapter();
                        adpt.SelectCommand = cmd;
                        adpt.Fill(ds, "Victims");

                        dgvDisplayInfo_Update.DataSource = ds;
                        dgvDisplayInfo_Update.DataMember = "Victims";
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error Occured" + ex.Message);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                ds = new DataSet();
                using (conn = new SqlConnection(conString))
                {
                    conn.Open();
                    string query = "SELECT * FROM VICTIMS WHERE Gender  LIKE '" + txtSearch.Text + "%'";
                    using (adpt = new SqlDataAdapter(query, conn))
                    {
                        adpt.Fill(ds, "Victims");
                        dgvDisplayInfo_Delete.DataSource = ds;
                        dgvDisplayInfo_Delete.DataMember = "Victims";
                    }
                }

            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error occured: " + ex.Message);
            }
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }
    }
}
