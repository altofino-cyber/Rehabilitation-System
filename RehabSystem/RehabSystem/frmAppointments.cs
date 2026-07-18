using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Sql;
using System.Data.SqlClient;

namespace RehabSystem
{
    public partial class frmAppointments : Form
    {
        public frmAppointments()
        {
            InitializeComponent();
        }

        SqlConnection conn;
        SqlCommand cmd;
        public String conStr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=RehabilitationDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False";
        SqlDataAdapter adapt;
        DataSet ds;
        SqlDataReader reader;
        DataTable dtAppointments;


        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmHomePage home = new frmHomePage();
            this.Hide();
            home.ShowDialog();

        }

        private void lnkHome_Update_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmHomePage home = new frmHomePage();
            this.Hide();
            home.ShowDialog();
        }

        private void lnkHome_Delete_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmHomePage home = new frmHomePage();
            this.Hide();
            home.ShowDialog();
        }
        public void displayOnAddFrm()
        {
            try
            {
                using (conn = new SqlConnection(conStr))
                {
                    conn.Open();
                    string sql_select = @"SELECT * FROM APPOINTMENTS";
                    using (cmd = new SqlCommand(sql_select, conn))
                    {
                        ds = new DataSet();
                        adapt = new SqlDataAdapter();

                        adapt.SelectCommand = cmd;
                        adapt.Fill(ds, "Appointment");

                        dgvAppointment.DataSource = ds;
                        dgvAppointment.DataMember = "Appointment";
                    }
                }
            }
            catch (SqlException error)
            {
                MessageBox.Show("Error occured: " + error.Message);
            }
        }

        private void btnBookings_Click(object sender, EventArgs e)
        {

            try
            {
                // validating Victim ID and counsellor ID
                if (cmbVictimId2.SelectedIndex == -1 || cmbCousellorID.SelectedIndex == -1)
                {
                    MessageBox.Show("Victim ID and counsellor ID should be selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DateTime selectedDate = dateTimePicker1.Value;

                // Check if the date is in the past
                if (selectedDate.Date < DateTime.Now.Date)
                {
                    MessageBox.Show("You cannot select a past date. Please choose another date.", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (selectedDate.Date == DateTime.Now.Date)
                {
                    MessageBox.Show("Please Select the date that is not today.", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Check if the date is on a weekend
                if (selectedDate.DayOfWeek == DayOfWeek.Saturday || selectedDate.DayOfWeek == DayOfWeek.Sunday)
                {
                    MessageBox.Show("Weekends are not allowed. Please choose a weekday.", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Confirmation before saving
                DialogResult confirm = MessageBox.Show("Are you sure you want to Book for this Appointment? ", "\nPlease confirm the Appointment", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm == DialogResult.No) // user cancels
                {
                    return; // do not save
                }
                using (SqlConnection conn = new SqlConnection(conStr))
                {
                    conn.Open();

                    string query = @"INSERT INTO APPOINTMENTS (Victim_ID, Counsellor_ID, AppointmentDate) 
                             VALUES (@Victim_ID, @Counsellor_ID, @AppointmentDate)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Victim_ID", cmbVictimId2.SelectedValue);
                        cmd.Parameters.AddWithValue("@Counsellor_ID", cmbCousellorID.SelectedValue);
                        cmd.Parameters.AddWithValue("@AppointmentDate", selectedDate);
                        
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Appointment booked successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                  
                    cmbVictimId2.SelectedIndex = -1;
                    cmbCousellorID.SelectedIndex = -1;
                    LoadAppointments();
                    displayOnAddFrm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void LoadAppointments()
        {
            using (conn = new SqlConnection(conStr))
            {
                conn.Open();
                string query = "SELECT Appointment_ID FROM APPOINTMENTS ORDER BY Appointment_ID";
                using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Update all Appointment-related combo boxes
                    cmbAppointment_Update.DataSource = dt.Copy();
                    cmbAppointment_Update.DisplayMember = "Appointment_ID";
                    cmbAppointment_Update.ValueMember = "Appointment_ID";
                    cmbAppointment_Update.SelectedIndex = -1;

                    cmbAppointmentId_Delete.DataSource = dt.Copy();
                    cmbAppointmentId_Delete.DisplayMember = "Appointment_ID";
                    cmbAppointmentId_Delete.ValueMember = "Appointment_ID";
                    cmbAppointmentId_Delete.SelectedIndex = -1;
                }
            }
        }

        private void btnDisplayInfo_Click(object sender, EventArgs e)
        {
            try
            {
                displayOnAddFrm();
            }
            catch(SqlException error)        
            {
                MessageBox.Show(error.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbAppointment_Update.SelectedIndex == -1 || cmbCounsellor_Update.SelectedIndex == -1)
                {
                    MessageBox.Show("Victim ID and counsellor ID should be selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    DateTime selectedDate = dateTimePicker2.Value;

                    // Check if the date is in the past or today
                    if (selectedDate.Date <= DateTime.Today)
                    {
                        MessageBox.Show("You cannot select a past date. Please choose another date.", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Check if the date is on a weekend
                    if (selectedDate.DayOfWeek == DayOfWeek.Saturday || selectedDate.DayOfWeek == DayOfWeek.Sunday)
                    {
                        MessageBox.Show("Weekends are not allowed. Please choose a weekday.", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Confirmation before saving
                    DialogResult confirm = MessageBox.Show("Are you sure you want to Update this Appointment?", "\nPlease confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (confirm == DialogResult.No) // user cancels
                    {
                        return; // do not save
                    }
                    using (conn = new SqlConnection(conStr))
                    {
                        conn.Open();
                        string sql_update = @"UPDATE APPOINTMENTS
                                               SET Counsellor_ID = @Counsellor_ID, AppointmentDate = @AppointmentDate
                                               WHERE Appointment_ID = @Appointment_ID";
                        using (cmd = new SqlCommand(sql_update, conn))
                        {
                            cmd.Parameters.AddWithValue("@Counsellor_ID", cmbCounsellor_Update.SelectedValue);
                            cmd.Parameters.AddWithValue("@AppointmentDate", selectedDate);
                            cmd.Parameters.AddWithValue("@Appointment_ID", cmbAppointment_Update.SelectedValue);
                            cmd.ExecuteNonQuery();
                        }
                        MessageBox.Show("Appointment has been Updated successfully!", "Success", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                        cmbAppointment_Update.SelectedIndex = -1;
                        cmbCounsellor_Update.SelectedIndex = -1;
                        DisplayAfterUpdate();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        public void DisplayAfterUpdate()
        {
            try
            {
                using (conn = new SqlConnection(conStr))
                {
                    conn.Open();
                    string sql_select = @"SELECT * FROM APPOINTMENTS";
                    using (cmd = new SqlCommand(sql_select, conn))
                    {
                        ds = new DataSet();
                        adapt = new SqlDataAdapter();

                        adapt.SelectCommand = cmd;
                        adapt.Fill(ds, "Appointment");

                        dgvDisplay_Update.DataSource = ds;
                        dgvDisplay_Update.DataMember = "Appointment";
                    }
                }
            }
            catch (SqlException error)
            {
                MessageBox.Show("Error occured: " + error.Message);
            }
        }
        private void btnDisplayInformation_Click(object sender, EventArgs e)
        {
            try
            {
                using (conn = new SqlConnection(conStr))
                {
                    conn.Open();
                    string sql_select = @"SELECT * FROM APPOINTMENTS";
                    using (cmd = new SqlCommand(sql_select, conn))
                    {
                        ds = new DataSet();
                        adapt = new SqlDataAdapter();

                        adapt.SelectCommand = cmd;
                        adapt.Fill(ds, "Appointment");

                        dgvDisplay_Update.DataSource = ds;
                        dgvDisplay_Update.DataMember = "Appointment";
                    }
                }
            }
            catch (SqlException error)
            {
                MessageBox.Show("Error occured: " + error.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbAppointmentId_Delete.SelectedIndex == -1)
                {
                    MessageBox.Show("Appointment ID should be selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    // Confirmation before saving
                    DialogResult confirm = MessageBox.Show("Are you sure you want to Delete this Appointment?", "\nPlease confirm the deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (confirm == DialogResult.No) // user cancels
                    {
                        return; // do not save
                    }
                    using (conn = new SqlConnection(conStr))
                    {
                        conn.Open();
                        string sql_delete = @"DELETE FROM APPOINTMENTS WHERE Appointment_ID = @Appointment_ID";
                        using (cmd = new SqlCommand(sql_delete, conn))
                        {
                            cmd.Parameters.AddWithValue("@Appointment_ID", cmbAppointmentId_Delete.SelectedValue);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Appointment has been Deleted successfully!", "Success", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

                    cmbAppointmentId_Delete.SelectedIndex = -1;
                    LoadAppointments();
                    DisplayAfterDetete();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        public void DisplayAfterDetete()
        {
            try
            {
                using (conn = new SqlConnection(conStr))
                {
                    conn.Open();
                    string sql_select = @"SELECT * FROM APPOINTMENTS";
                    using (cmd = new SqlCommand(sql_select, conn))
                    {
                        ds = new DataSet();
                        adapt = new SqlDataAdapter();

                        adapt.SelectCommand = cmd;
                        adapt.Fill(ds, "Appointment");

                        dgvDisplay_Delete.DataSource = ds;
                        dgvDisplay_Delete.DataMember = "Appointment";
                    }
                }
            }
            catch (SqlException error)
            {
                MessageBox.Show("Error occured: " + error.Message);
            }
        }
        private void btnDispaly_Click(object sender, EventArgs e)
        {
            try
            {
                using (conn = new SqlConnection(conStr))
                {
                    conn.Open();
                    string sql_select = @"SELECT * FROM APPOINTMENTS";
                    using (cmd = new SqlCommand(sql_select, conn))
                    {
                        ds = new DataSet();
                        adapt = new SqlDataAdapter();

                        adapt.SelectCommand = cmd;
                        adapt.Fill(ds, "Appointment");

                        dgvDisplay_Delete.DataSource = ds;
                        dgvDisplay_Delete.DataMember = "Appointment";
                    }
                }
            }
            catch (SqlException error)
            {
                MessageBox.Show("Error occured: " + error.Message);
            }
        }

        private void frmAppointments_Load(object sender, EventArgs e)
        {
            try
            {
                //Populating Victims ComboBox in Add Appointments form
                using (conn = new SqlConnection(conStr))
                {
                    conn.Open();
                    using (cmd = new SqlCommand("SELECT Victim_ID FROM VICTIMS", conn))
                    {
                        adapt = new SqlDataAdapter(cmd);
                        ds = new DataSet();

                        adapt.Fill(ds, "VICTIMS");

                        cmbVictimId2.DisplayMember = "Victim_ID";   // What shows in the dropdown
                        cmbVictimId2.ValueMember = "Victim_ID";     // The actual value behind it
                        cmbVictimId2.DataSource = ds.Tables["VICTIMS"];
                        cmbVictimId2.SelectedIndex = -1;
                    }
                }
                //Populating Counsellors ComboBox in Add Appointments form
                using (conn = new SqlConnection(conStr))
                {
                    conn.Open();
                    using (cmd = new SqlCommand("SELECT Counsellor_ID FROM COUNSELLORS", conn))
                    {
                        adapt = new SqlDataAdapter(cmd);
                        ds = new DataSet();
                        dtAppointments = new DataTable();

                        adapt.Fill(ds, "COUNSELLORS");

                        cmbCousellorID.DisplayMember = "Counsellor_ID";   // What shows in the dropdown
                        cmbCousellorID.ValueMember = "Counsellor_ID";     // The actual value behind it
                        cmbCousellorID.DataSource = ds.Tables["COUNSELLORS"];

                        cmbCousellorID.SelectedIndex = -1;
                    }
                }

                //Populating GBV Cases ComboBox in Add Appointments form
                

                //Populating Appointments ComboBox in Update Appointments form
                using (conn = new SqlConnection(conStr))
                {
                    conn.Open();
                    using (cmd = new SqlCommand("SELECT Appointment_ID FROM APPOINTMENTS", conn))
                    {
                        adapt = new SqlDataAdapter(cmd);
                        ds = new DataSet();
                        dtAppointments = new DataTable();

                        adapt.Fill(ds, "APPOINTMENTS_Update");


                        cmbAppointment_Update.DataSource = ds.Tables["APPOINTMENTS_Update"];
                        cmbAppointment_Update.DisplayMember = "Appointment_ID";   // What shows in the dropdown
                        cmbAppointment_Update.ValueMember = "Appointment_ID";     // The actual value behind it

                        cmbAppointment_Update.SelectedIndex = -1;
                    }
                }

                //Populating Appointments ComboBox in Delete Appointments form
                using (conn = new SqlConnection(conStr))
                {
                    conn.Open();
                    using (cmd = new SqlCommand("SELECT Appointment_ID FROM APPOINTMENTS", conn))
                    {
                        adapt = new SqlDataAdapter(cmd);
                        ds = new DataSet();
                        dtAppointments = new DataTable();

                        adapt.Fill(ds, "APPOINTMENTS_Delete");


                        cmbAppointmentId_Delete.DataSource = ds.Tables["APPOINTMENTS_Delete"];
                        cmbAppointmentId_Delete.DisplayMember = "Appointment_ID";   // What shows in the dropdown
                        cmbAppointmentId_Delete.ValueMember = "Appointment_ID";     // The actual value behind it

                        cmbAppointmentId_Delete.SelectedIndex = -1;
                    }
                }

                //Populating Counsellors ComboBox in Update Appointments form
                using (conn = new SqlConnection(conStr))
                {
                    conn.Open();
                    using (cmd = new SqlCommand("SELECT Counsellor_ID FROM COUNSELLORS", conn))
                    {
                        adapt = new SqlDataAdapter(cmd);
                        ds = new DataSet();
                        dtAppointments = new DataTable();

                        adapt.Fill(ds, "COUNSELLORS");


                        cmbCounsellor_Update.DataSource = ds.Tables["COUNSELLORS"];
                        cmbCounsellor_Update.DisplayMember = "Counsellor_ID";   // What shows in the dropdown
                        cmbCounsellor_Update.ValueMember = "Counsellor_ID";     // The actual value behind it

                        cmbCounsellor_Update.SelectedIndex = -1;
                    }
                }
            }
            catch (SqlException error)
            {
                MessageBox.Show("Error Populating ComboBoxes: " + error.Message);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (ds == null || ds.Tables.Count == 0) return;

            DataTable dt = ds.Tables["Appointment"];
            string filter = txtSearch_Add.Text.Trim().Replace("'", "''");

            if (string.IsNullOrEmpty(filter))
            {
                dgvAppointment.DataSource = dt;
                return;
            }

            List<string> columnFilters = new List<string>();
            foreach (DataColumn col in dt.Columns)
            {
                columnFilters.Add($"Convert([{col.ColumnName}], 'System.String') LIKE '%{filter}%'");
            }

            string finalFilter = string.Join(" OR ", columnFilters);

            DataView dv = new DataView(dt);
            dv.RowFilter = finalFilter;

            dgvAppointment.DataSource = dv;


        }

        private void cmbVictimId2_SelectedIndexChanged(object sender, EventArgs e)
        {
           
          
        }

        private void txtSearch_Update_TextChanged(object sender, EventArgs e)
        {
            if (ds == null || ds.Tables.Count == 0) return;

            DataTable dt = ds.Tables["Appointment"];
            string filter = txtSearch_Update.Text.Trim().Replace("'", "''");

            if (string.IsNullOrEmpty(filter))
            {
                dgvDisplay_Update.DataSource = dt;
                return;
            }

            List<string> columnFilters = new List<string>();
            foreach (DataColumn col in dt.Columns)
            {
                columnFilters.Add($"Convert([{col.ColumnName}], 'System.String') LIKE '%{filter}%'");
            }

            string finalFilter = string.Join(" OR ", columnFilters);

            DataView dv = new DataView(dt);
            dv.RowFilter = finalFilter;

            dgvDisplay_Update.DataSource = dv;
        }

        private void txtSearch_Delete_TextChanged(object sender, EventArgs e)
        {
            if (ds == null || ds.Tables.Count == 0) return;

            DataTable dt = ds.Tables["Appointment"];
            string filter = txtSearch_Delete.Text.Trim().Replace("'", "''");

            if (string.IsNullOrEmpty(filter))
            {
                dgvDisplay_Delete.DataSource = dt;
                return;
            }

            List<string> columnFilters = new List<string>();
            foreach (DataColumn col in dt.Columns)
            {
                columnFilters.Add($"Convert([{col.ColumnName}], 'System.String') LIKE '%{filter}%'");
            }

            string finalFilter = string.Join(" OR ", columnFilters);

            DataView dv = new DataView(dt);
            dv.RowFilter = finalFilter;

            dgvDisplay_Delete.DataSource = dv;
        }

        private void cmbCousellorID_SelectedIndexChanged(object sender, EventArgs e)
        {
          
        }

        private void cmbCaseID_SelectedIndexChanged(object sender, EventArgs e)
        {
        }


        private void cmbAppointment_Update_SelectedIndexChanged(object sender, EventArgs e)
        {
            
           
        }

        private void cmbCounsellor_Update_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void cmbAppointmentId_Delete_SelectedIndexChanged(object sender, EventArgs e)
        {
            

        }

        private void tpAddAppoin_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void tpUpdateAppoin_Click(object sender, EventArgs e)
        {

        }
    }
}
