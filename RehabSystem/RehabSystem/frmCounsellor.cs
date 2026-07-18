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
    public partial class frmCounsellor : Form
    {
        public bool isValide = false;
        string conString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=RehabilitationDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False";
        SqlConnection conn;
        SqlDataAdapter adpt;
        SqlCommand cmd;
        DataSet ds;
        public frmCounsellor()
        {
            InitializeComponent();
        }

        //Validation method for my controls
        public void validation()
        {

            if (string.IsNullOrWhiteSpace(txtFname.Text))
            {
                isValide = false;
                lblRequiredname.Text = "First Name is required!";
                txtFname.Focus();
                return;
            }
            else
            {
                lblRequiredname.Text = "";
            }

            if (string.IsNullOrWhiteSpace(txtLname.Text))
            {
                isValide = false;
                lblRequiredSurname.Text = "Last Name is required!";
                txtLname.Focus();
                return;
            }
            else
            {
                lblRequiredSurname.Text = "";
            }

            if (!rdoMale.Checked && !rdoFemale.Checked && !rdoOther.Checked)
            {
                isValide = false;
                lblSelectGender.Text = "Please select a gender!";
                return;
            }
            else
            {
                lblSelectGender.Text = "";
            }

            //validating the ID number Not empty, Length = 13 and All characters are digits
            if (string.IsNullOrWhiteSpace(txtIdNumber.Text) || txtIdNumber.Text.Length != 13 || !txtIdNumber.Text.All(char.IsDigit))
            {
                isValide = false;
                MessageBox.Show("ID number must be 13 digits long and contain only numbers.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtIdNumber.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtContact.Text) || txtContact.Text.Length != 10 || !txtContact.Text.StartsWith("0") || !txtContact.Text.All(char.IsDigit))
            {
                isValide = false;
                MessageBox.Show("Contact number must be 10 digits, start with 0, and contain only numbers.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                txtContact.Focus();
                return;
            }
        }
        private void btnRegister_Click(object sender, EventArgs e)
        {

        }

        private void lnkHomePage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmHomePage home = new frmHomePage();
            this.Hide();
            home.ShowDialog();
        }

        private void lnkHomePage_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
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

        private void lnkHomePageDelete_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmHomePage home = new frmHomePage();
            this.Hide();
            home.ShowDialog();
        }

        private void gbxGender_Enter(object sender, EventArgs e)
        {

        }

        private void tbcAdd_Click(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click_1(object sender, EventArgs e)
        {
            try
            {
                isValide = true;
                //calling my validation method
                validation();

               
                if (isValide)
                {
                    if (!Validate())
                    {
                        return; // stop execution if validation fails
                    }

                    string fname = txtFname.Text.Trim();
                    string lname = txtLname.Text.Trim();
                    string id = txtIdNumber.Text.Trim();
                    string contact = txtContact.Text.Trim();
                    string email = txtEmail.Text.Trim();
                    
                    string gender;
                    if (rdoMale.Checked)
                    {
                        gender = "Male";
                    }
                    else if (rdoFemale.Checked)
                    {
                        gender = "Female";
                    }
                    else
                    {
                        gender = "Other";
                    }

                    // Confirmation before saving
                    DialogResult confirm = MessageBox.Show("Are you sure you want to add this Counsellor?", "Confirm Registration", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (confirm == DialogResult.No) // user cancels
                    {
                        return; // do not save
                    }
                    using (conn = new SqlConnection(conString))
                    {
                        conn.Open();
                        using (cmd = new SqlCommand("addCounsellor", conn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@FirstName", fname);
                            cmd.Parameters.AddWithValue("@LastName", lname);
                            cmd.Parameters.AddWithValue("@ID_Number", id);
                            cmd.Parameters.AddWithValue("@Gender", gender);
                            cmd.Parameters.AddWithValue("@Email", email);
                            cmd.Parameters.AddWithValue("@ContactNumber", contact);

                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Counsellor has been added successfully!", "Success", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                    txtContact.Clear();
                    txtEmail.Clear();
                    txtFname.Clear();
                    txtIdNumber.Clear();
                    txtLname.Clear();
                    txtSearch.Clear();
                    txtFname.Focus();

                    //when the victim is added successfully
                    MessageBox.Show("Counsellor has been added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
                using (conn = new SqlConnection(conString))
                {
                    conn.Open();
                    string sql_select = "SELECT * FROM COUNSELLORS";
                    using (cmd = new SqlCommand(sql_select, conn))
                    {
                        ds = new DataSet();
                        adpt = new SqlDataAdapter();
                        adpt.SelectCommand = cmd;
                        adpt.Fill(ds, "Counsellor");

                        dgvInformation.DataSource = ds;
                        dgvInformation.DataMember = "Counsellor";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            //to close the add form for counsellor
            frmHomePage home = new frmHomePage();
            this.Hide();
            home.Show();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string surname, contact, email;
            try
            {
                //Validating the selected index for Counsellor
                if (cmbCounsellorId_Update.SelectedIndex == -1)
                {
                    MessageBox.Show("Counsellor ID should be selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    surname = txtSurname.Text;
                    contact = txtContact.Text;
                    email = txtEmail.Text;
                    // Confirmation before saving
                    DialogResult confirm = MessageBox.Show("Are you sure you want to Update this Counsellor?", "\nPlease confirm the deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (confirm == DialogResult.No) // user cancels
                    {
                        return; // do not save
                    }

                    using (conn = new SqlConnection(conString))
                    {
                        conn.Open();
                        using (cmd = new SqlCommand("updateCounsellor", conn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@Counsellor_ID", cmbCounsellorId_Update.SelectedValue);
                            cmd.Parameters.AddWithValue("@LastName", surname);
                            cmd.Parameters.AddWithValue("@ContactNumber", contact);
                            cmd.Parameters.AddWithValue("@Email", email);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Counsellor has been Updated successfully!", "Success", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                    txtSurname.Clear();
                    txtContact.Clear();
                    txtEmail.Clear();
                    cmbCounsellorId_Update.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnDisplayInfor_Click(object sender, EventArgs e)
        {
            try
            {
                using (conn = new SqlConnection(conString))
                {
                    conn.Open();
                    string sql_select = "SELECT * FROM COUNSELLORS";
                    using (cmd = new SqlCommand(sql_select, conn))
                    {
                        ds = new DataSet();
                        adpt = new SqlDataAdapter();
                        adpt.SelectCommand = cmd;
                        adpt.Fill(ds, "Counsellor");

                        dgvDisplayUpdate.DataSource = ds;
                        dgvDisplayUpdate.DataMember = "Counsellor";
                    }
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
                if (cmbCounsellorId_Dalete.SelectedIndex == -1)
                {
                    MessageBox.Show("counsellor ID should be selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    // Confirmation before saving
                    DialogResult confirm = MessageBox.Show("Are you sure you want to Delete this Counsellor? \n\nPlease confirm the deletion", "\nPlease NOTE! Clicking(Yes) Will delete the information permanently!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    
                    if (confirm == DialogResult.No) // user cancels
                    {
                        return; // do not save
                    }

                    using (conn = new SqlConnection(conString))
                    {
                        conn.Open();
                        using (cmd = new SqlCommand("deleteCounsellor", conn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@Counsellor_ID", cmbCounsellorId_Dalete.SelectedValue);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    cmbCounsellorId_Dalete.SelectedIndex = -1;
                    cmbCounsellorId_Dalete.SelectedIndex = -1;

                    MessageBox.Show("Counsellor has been deleted successfully!", "Success", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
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
                using (conn = new SqlConnection(conString))
                {
                    conn.Open();
                    string sql_select = "SELECT * FROM COUNSELLORS";
                    using (cmd = new SqlCommand(sql_select, conn))
                    {
                        ds = new DataSet();
                        adpt = new SqlDataAdapter();
                        adpt.SelectCommand = cmd;
                        adpt.Fill(ds, "Counsellor");

                        dgvDisplayDelete.DataSource = ds;
                        dgvDisplayDelete.DataMember = "Counsellor";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void frmCounsellor_Load(object sender, EventArgs e)
        {
            try
            {
                using (conn = new SqlConnection(conString))
                {
                    conn.Open();
                    string sql_Select = @"SELECT Counsellor_ID FROM COUNSELLORS";
                    using (cmd = new SqlCommand(sql_Select, conn))
                    {
                        ds = new DataSet();
                        SqlDataAdapter adpt1 = new SqlDataAdapter();
                        adpt1.SelectCommand = cmd;
                        adpt1.Fill(ds, "Counsellor");

                        cmbCounsellorId_Update.DisplayMember = "Counsellor_ID";
                        cmbCounsellorId_Update.ValueMember = "Counsellor_ID";
                        cmbCounsellorId_Update.DataSource = ds.Tables["Counsellor"];
                    }
                }

                using (SqlConnection conn = new SqlConnection(conString))
                {
                    conn.Open();
                    string sql_Select = @"SELECT Counsellor_ID FROM COUNSELLORS";
                    using (cmd = new SqlCommand(sql_Select, conn))
                    {
                        ds = new DataSet();
                        SqlDataAdapter adpt2 = new SqlDataAdapter();
                        adpt2.SelectCommand = cmd;
                        adpt2.Fill(ds, "Counsellor");

                        cmbCounsellorId_Dalete.DisplayMember = "Counsellor_ID";
                        cmbCounsellorId_Dalete.ValueMember = "Counsellor_ID";
                        cmbCounsellorId_Dalete.DataSource = ds.Tables["Counsellor"];
                    }
                }
                cmbCounsellorId_Dalete.SelectedIndex = -1;
                cmbCounsellorId_Update.SelectedIndex = -1;
            }
            catch(SqlException ex)
            {
                MessageBox.Show("Error occured: " + ex.Message);
            }
        }

        private void cmbCounsellorId_Update_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                using (conn = new SqlConnection(conString))
                {
                    conn.Open();
                    string selected = @"SELECT * FROM COUNSELLORS WHERE Counsellor_ID = '" + cmbCounsellorId_Update.SelectedValue + "'";
                    using (cmd = new SqlCommand(selected, conn))
                    {
                        ds = new DataSet();
                        adpt = new SqlDataAdapter();
                        adpt.SelectCommand = cmd;
                        adpt.Fill(ds, "Counsellors");

                        dgvDisplayUpdate.DataSource = ds;
                        dgvDisplayUpdate.DataMember = "Counsellors";
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error Occured" + ex.Message);
            }
        }

        private void cmbCounsellorId_Dalete_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                using (conn = new SqlConnection(conString))
                {
                    conn.Open();
                    string selected = @"SELECT * FROM COUNSELLORS WHERE Counsellor_ID = '" + cmbCounsellorId_Dalete.SelectedValue + "'";
                    using (cmd = new SqlCommand(selected, conn))
                    {
                        ds = new DataSet();
                        adpt = new SqlDataAdapter();
                        adpt.SelectCommand = cmd;
                        adpt.Fill(ds, "Counsellors");

                        dgvDisplayDelete.DataSource = ds;
                        dgvDisplayDelete.DataMember = "Counsellors";
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error Occured" + ex.Message);
            }
        }

        private void txtSearchGender_Delete_TextChanged(object sender, EventArgs e)
        {
            try
            {
                ds = new DataSet();
                using (conn = new SqlConnection(conString))
                {
                    conn.Open();
                    string query = "SELECT * FROM COUNSELLORS WHERE Gender  LIKE '" + txtSearchGender_Delete.Text + "%'";
                    using (adpt = new SqlDataAdapter(query, conn))
                    {
                        adpt.Fill(ds, "Counsellors");
                        dgvDisplayDelete.DataSource = ds;
                        dgvDisplayDelete.DataMember = "Counsellors";
                    }
                }

            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error occured: " + ex.Message);
            }
        }

        private void txtSearchGender_TextChanged(object sender, EventArgs e)
        {
            try
            {
                ds = new DataSet();
                using (conn = new SqlConnection(conString))
                {
                    conn.Open();
                    string query = "SELECT * FROM COUNSELLORS WHERE Gender  LIKE '" + txtSearchGender.Text + "%'";
                    using (adpt = new SqlDataAdapter(query, conn))
                    {
                        adpt.Fill(ds, "Counsellors");
                        dgvDisplayUpdate.DataSource = ds;
                        dgvDisplayUpdate.DataMember = "Counsellors";
                    }
                }

            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error occured: " + ex.Message);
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
                    string query = "SELECT * FROM COUNSELLORS WHERE Gender  LIKE '" + txtSearch.Text + "%'";
                    using (adpt = new SqlDataAdapter(query, conn))
                    {
                        adpt.Fill(ds, "Counsellors");
                        dgvInformation.DataSource = ds;
                        dgvInformation.DataMember = "Counsellors";
                    }
                }

            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error occured: " + ex.Message);
            }
        }

        private void tbcCounsellor_Click(object sender, EventArgs e)
        {

        }
    }
}
