using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using static WorldSkill.Form1;

namespace WorldSkill
{
    public partial class AmenitiesReportWindow : Form
    {
        public AmenitiesReportWindow()
        {
            InitializeComponent();
            this.Load += AmenitiesReportWindow_Load; // Ensure Load event is wired
            }

        private void AmenitiesReportWindow_Load(object sender, EventArgs e)
        {
            LoadAmenitiesReport();
        }

        private void LoadAmenitiesReport()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                if (conn == null) return;
                try
                {
                    string query = "SELECT ID, Name, IconName FROM Amenities ORDER BY Name";
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(query, conn);
                    DataTable dataTable = new DataTable();
                    dataAdapter.Fill(dataTable);
                    dataGridViewAmenitiesReport.DataSource = dataTable;
                    dataGridViewAmenitiesReport.ReadOnly = true;
                    dataGridViewAmenitiesReport.AllowUserToAddRows = false;
                    dataGridViewAmenitiesReport.AutoResizeColumns();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading report data: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnBackToControl_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
