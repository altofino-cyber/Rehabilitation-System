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
    public partial class frmAddVictim : Form
    {
        private bool isValide = true;
        public string email = null;
        string conString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=RehabilitationDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False";
        SqlConnection conn;
        SqlDataAdapter adap;
        SqlCommand cmd;
        DataSet ds;
        SqlDataReader reader;
        public int victim_ID;
        public frmAddVictim()
        {
            InitializeComponent();
        }


        private void lnkHomePage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmHomePage home = new frmHomePage();
            this.Hide();
            home.ShowDialog();
        }

        public bool ValidateInputs()
        {
            bool isValid = true;

            // First Name
            if (string.IsNullOrWhiteSpace(txtFname.Text))
            {
                isValid = false;
                lblRequiredname.Text = "First Name is required!";
                txtFname.Focus();
                return false;
            }
            else
            {
                lblRequiredname.Text = "";
            }

            // Last Name
            if (string.IsNullOrWhiteSpace(txtLname.Text))
            {
                isValid = false;
                lblRequiredSurname.Text = "Last Name is required!";
                return false;
            }
            else
            {
                lblRequiredSurname.Text = "";
            }

            // Gender
            if (!rdoMale.Checked && !rdoFemale.Checked && !rdoOther.Checked)
            {
                isValid = false;
                lblSelectGender.Text = "Please select a gender!";
                return false;
            }
            else
            {
                lblSelectGender.Text = "";
            }

            // Nationality
            if (string.IsNullOrWhiteSpace(txtNationality.Text))
            {
                isValid = false;
                MessageBox.Show("Please enter the nationality!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // ID Number
            if (string.IsNullOrWhiteSpace(txtIdNumber.Text) || txtIdNumber.Text.Length != 13 || !txtIdNumber.Text.All(char.IsDigit))
            {
                isValid = false;
                MessageBox.Show("ID number must be 13 digits long and contain only numbers.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // Contact Number
            if (string.IsNullOrWhiteSpace(txtContact.Text) || txtContact.Text.Length != 10 || !txtContact.Text.StartsWith("0") || !txtContact.Text.All(char.IsDigit))
            {
                isValid = false;
                MessageBox.Show("Contact number must be 10 digits, start with 0, and contain only numbers.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            email = txtEmail.Text.Trim();
            

            // Case 1: Empty input → considered valid
            if (string.IsNullOrEmpty(email))
            {
                isValid = true;
                txtEmail.BackColor = SystemColors.Window; // Neutral color
                lblException.Text = "";
            }
            else
            {
                // Case 2: Validate if it ends with @gmail.com
                if (!email.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase))
                {
                    isValid = false;
                    txtEmail.BackColor = Color.LightCoral; // Red background
                    lblException.Text = "Invalid Email";
                    txtEmail.Focus();
                }
                else
                {
                    isValid = true;
                    txtEmail.BackColor = Color.LightGreen; // Green background
                    lblException.Text = "";
                }
            }


            return isValid;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInputs())
                {
                    return; // stop execution if validation fails
                }

                string fname = txtFname.Text.Trim();
                string lname = txtLname.Text.Trim();
                string id = txtIdNumber.Text.Trim();
                string contact = txtContact.Text.Trim();
                string email = txtEmail.Text.Trim();
                string nationality = txtNationality.Text.Trim();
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
                DialogResult confirm = MessageBox.Show("Are you sure you want to add this victim?", "Confirm Registration",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
                if (confirm == DialogResult.No) // user cancels
                {
                    return; // do not save
                }
                using (conn = new SqlConnection(conString))
                {
                    conn.Open();
                    using (cmd = new SqlCommand("addVictim", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@FirstName", fname);
                        cmd.Parameters.AddWithValue("@LastName", lname);
                        cmd.Parameters.AddWithValue("@ID_Number", id);
                        cmd.Parameters.AddWithValue("@Gender", gender);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@ContactNumber", contact);
                        cmd.Parameters.AddWithValue("@Nationality", nationality);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Victim has been added successfully!", "Success", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                txtContact.Clear();
                txtEmail.Clear();
                txtFname.Clear();
                txtIdNumber.Clear();
                txtLname.Clear();
                txtNationality.Clear();
                txtSearch.Clear();
                txtFname.Focus();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error occurred: " + ex.Message);
            }
        }


        private void frmAddVictim_Load(object sender, EventArgs e)
        {
            //Focus on the nameTextBox
            txtFname.Focus();
        }

        private void btnDisplay_Click(object sender, EventArgs e)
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
                        adap = new SqlDataAdapter();
                        adap.SelectCommand = cmd;
                        adap.Fill(ds, "VICTIMS");

                        dgvInformation.DataSource = ds;
                        dgvInformation.DataMember = "VICTIMS";
                    }
                }
            }
            catch(SqlException ex)
            {
                MessageBox.Show("Error Occured: " + ex.Message);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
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
                    using (adap = new SqlDataAdapter(query, conn))
                    {
                        adap.Fill(ds, "Victims");
                        dgvInformation.DataSource = ds;
                        dgvInformation.DataMember = "Victims";
                    }
                }
                
            }
            catch(SqlException ex)
            {
                MessageBox.Show("Error occured: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("After adding a Victim, it is required to register a Case to the Victim");
        }
    }
}
