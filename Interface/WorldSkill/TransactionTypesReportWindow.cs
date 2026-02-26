using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static WorldSkill.Form1;

namespace WorldSkill
{
    public partial class dataGridViewTransactionTypesReport : Form
    {
        public dataGridViewTransactionTypesReport()
        {
            InitializeComponent();
        }
        private void LoadTransactionTypesReport()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                if (conn == null)
                {
                    return;
                }

                try
                {
                    string query = "SELECT ID, Name FROM TransactionTypes ORDER BY Name";
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(query, conn);
                    DataTable dataTable = new DataTable();
                    dataAdapter.Fill(dataTable);

                    dataGridViewAmenitiesReport.DataSource = dataTable;

                    // Set the DataGridView to read-only mode to prevent data modification.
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
