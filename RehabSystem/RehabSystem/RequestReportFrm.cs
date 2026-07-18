using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Data.Sql;
using System.Data.SqlClient;


namespace RehabSystem
{
    public partial class RequestReportFrm : Form
    {
        SqlConnection conn;
        SqlDataAdapter adapt;
        DataTable dt;
        String conStr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=RehabilitationDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False";
        

        public RequestReportFrm()
        {
            InitializeComponent();
        }

        private void RequestReportFrm_Load(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmHomePage home = new frmHomePage();
            this.Hide();
            home.ShowDialog();
        }

        private void rbnStatusReport_CheckedChanged(object sender, EventArgs e)
        {
            lblstatus.Visible = true;
            lblstatus.Enabled = true;
            cmbStatus.Visible = true;
            cmbStatus.Enabled = true;

            lblCaseReport.Visible = false;
            lblCaseReport.Enabled = false;
            cmbCaseReport.Visible = false;
            cmbCaseReport.Enabled = false;

            cmbCaseReport.SelectedIndex = -1;

        }

        private void rbnCaseReport_CheckedChanged(object sender, EventArgs e)
        {
            lblCaseReport.Visible = true;
            lblCaseReport.Enabled = true;
            cmbCaseReport.Visible = true;
            cmbCaseReport.Enabled = true;

            lblstatus.Visible = false;
            lblstatus.Enabled = false;
            cmbStatus.Visible = false;
            cmbStatus.Enabled = false;

            cmbStatus.SelectedIndex = -1;
        }

        private void cmbCaseReport_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCaseReport.SelectedItem == null)
            {
                return;
            }

            using (SqlConnection conn = new SqlConnection(conStr))
            {
                try
                {
                    conn.Open();

                    string query = @"SELECT v.FirstName, v.LastName, c.CaseType, gv.ReportedDate
                                    FROM VICTIMS v
                                    INNER JOIN GBV_VICTIMS gv ON v.Victim_ID = gv.Victim_ID
                                    INNER JOIN GBVCASES c ON gv.Case_ID = c.Case_ID
                                    WHERE c.CaseType = @CaseType
                                    ORDER BY v.FirstName ASC, v.LastName ASC, gv.ReportedDate ASC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@CaseType", cmbCaseReport.SelectedItem.ToString());

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    dt = new DataTable();
                    da.Fill(dt);

                    dgvVictims.DataSource = dt;

                    lblTotalOut.Text = $"Total: {dt.Rows.Count}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading victims: " + ex.Message);
                }
            }

        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbStatus.SelectedIndex == -1)
            {
                return;
            }
            string selectedStatus = cmbStatus.SelectedItem.ToString();

            using (SqlConnection conn = new SqlConnection(conStr))
            {
                try
                {
                    conn.Open();

                    string query = @"SELECT V.FirstName, V.LastName, C.ProgStage
                             FROM VICTIMS V
                             INNER JOIN STATUS C ON V.Victim_ID = C.Victim_ID
                             WHERE C.ProgStage = @Status
                             ORDER BY V.FirstName ASC, V.LastName ASC";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    da.SelectCommand.Parameters.AddWithValue("@Status", selectedStatus);

                    dt = new DataTable();
                    da.Fill(dt);

                    // show in datagridview
                    dgvVictims.DataSource = dt;

                    // show count
                    lblTotalOut.Text = $"Total: {dt.Rows.Count}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void btnPDF_Click(object sender, EventArgs e)
        {
            if (dgvVictims.Rows.Count == 0)
            {
                MessageBox.Show("No data to export!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SaveFileDialog saveFile = new SaveFileDialog();
            saveFile.Filter = "PDF File|*.pdf";
            saveFile.Title = "Save Report";
            saveFile.FileName = "VictimReport.pdf";

            if (saveFile.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Create PDF document
                    Document doc = new Document(PageSize.A4, 10, 10, 10, 10);
                    PdfWriter.GetInstance(doc, new FileStream(saveFile.FileName, FileMode.Create));
                    doc.Open();

                    // Title
                    Paragraph title = new Paragraph("Victim Report\n\n", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16));
                    title.Alignment = Element.ALIGN_CENTER;
                    doc.Add(title);

                    // Add table
                    PdfPTable table = new PdfPTable(dgvVictims.Columns.Count);
                    table.WidthPercentage = 100;

                    // Add headers
                    foreach (DataGridViewColumn column in dgvVictims.Columns)
                    {
                        PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText, FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12)));
                        cell.BackgroundColor = new BaseColor(200, 200, 200);
                        cell.HorizontalAlignment = Element.ALIGN_CENTER;
                        table.AddCell(cell);
                    }

                    // Add rows
                    foreach (DataGridViewRow row in dgvVictims.Rows)
                    {
                        if (row.IsNewRow) continue;
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            table.AddCell(cell.Value?.ToString() ?? "");
                        }
                    }

                    doc.Add(table);

                    // Add total label
                    doc.Add(new Paragraph("\n" + lblTotalOut.Text, FontFactory.GetFont(FontFactory.HELVETICA, 12)));

                    doc.Close();

                    MessageBox.Show("PDF Report generated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error generating PDF: " + ex.Message);
                }
            }
        }

        private void lblSearchReport_Click(object sender, EventArgs e)
        {

        }

        private void txtFilterReport_TextChanged(object sender, EventArgs e)
        {
            if (dt == null)
            {
                return;
            }


            string filterText = txtFilterReport.Text.Trim().Replace("'", "''"); // escape quotes

            if (string.IsNullOrEmpty(filterText))
            {
                dgvVictims.DataSource = dt;
                lblTotalOut.Text = $"Total: {dt.Rows.Count}";
            }
            else
            {
                string filterExpression = string.Join(" OR ",
                    dt.Columns.Cast<DataColumn>()
                      .Select(c => $"Convert([{c.ColumnName}], 'System.String') LIKE '%{filterText}%'"));

                DataView dv = new DataView(dt);
                dv.RowFilter = filterExpression;

                dgvVictims.DataSource = dv;
                lblTotalOut.Text = $"Total: {dv.Count}";
            }
        }
    }
}
