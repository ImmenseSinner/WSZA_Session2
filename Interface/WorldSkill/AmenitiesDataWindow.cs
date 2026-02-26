using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using static WorldSkill.Form1;

namespace WorldSkill
{
    public partial class AmenitiesDataWindow : Form
    {
        public AmenitiesDataWindow()
        {
            InitializeComponent();
        }

        private void AmenitiesDataWindow_Load(object sender, EventArgs e)
        {
            // You can load amenities data or perform other initialization here.
            LoadAmenitiesData();
        }

        private void LoadAmenitiesData()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                if (conn == null) return;
                string query = "SELECT ID, Name, IconName FROM Amenitites ORDER BY ID";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dtAmenities = new DataTable();
                da.Fill(dtAmenities);
                dataGridViewAmenities.DataSource = dtAmenities;
                dataGridViewAmenities.ReadOnly = false;
                dataGridViewAmenities.AllowUserToAddRows = false;
                
            }
        }

        // Add new record
        private void btnAdd_Click(object sender, EventArgs e)
        {
            txtID.Clear();
            txtName.Clear();
            txtIconName.Clear();
            txtName.Focus();
        }

        // Save (Add or Edit)
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                if (conn == null) return;
                string query;
                long? amenityId = null;

                if (!string.IsNullOrEmpty(txtID.Text)) // Edit
                {
                    query = "UPDATE Amenities SET Name = @Name, IconName = @IconName WHERE ID = @ID";
                    amenityId = Convert.ToInt64(txtID.Text);
                }
                else // Add
                {
                    query = "INSERT INTO Amenities (GUID, Name, IconName) VALUES (NEWID(), @Name, @IconName)";
                }

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", txtName.Text);
                    cmd.Parameters.AddWithValue("@IconName", txtIconName.Text);
                    if (amenityId.HasValue)
                        cmd.Parameters.AddWithValue("@ID", amenityId.Value);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAmenitiesData();
                }
            }
        }

        // Delete record
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("Please select a record to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                long amenityId = Convert.ToInt64(txtID.Text);

                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    if (conn == null) return;
                    string query = "DELETE FROM Amenities WHERE ID = @ID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", amenityId);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Record deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtID.Clear();
                        txtName.Clear();
                        txtIconName.Clear();
                        LoadAmenitiesData();
                    }
                }
            }
        }

        // Clear fields
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtID.Clear();
            txtName.Clear();
            txtIconName.Clear();
            txtName.Focus();
        }

        // Populate fields when selecting a row
        private void dataGridViewAmenities_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // You can use this to select a row and populate the textboxes, or leave it empty if not needed.
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewAmenities.Rows[e.RowIndex];
                txtID.Text = row.Cells["ID"].Value?.ToString();
                txtName.Text = row.Cells["Name"].Value?.ToString();
                txtIconName.Text = row.Cells["IconName"].Value?.ToString();
            }
        }
    }
}
