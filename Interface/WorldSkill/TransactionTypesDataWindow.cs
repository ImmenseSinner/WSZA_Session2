using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using static WorldSkill.Form1;

namespace WorldSkill
{
    public partial class TransactionTypesDataWindow : Form
    {
        private DataTable transactionTypesDt;

        public TransactionTypesDataWindow()
        {
            InitializeComponent();
            LoadTransactionTypesData();
            dataGridViewTransactionTypes.SelectionChanged += dataGridViewTransactionTypes_SelectionChanged;
            btnAdd.Click += btnAdd_Click;
            btnSave.Click += btnSave_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
        }

        // Load data and bind to DataGridView
        private void LoadTransactionTypesData()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                if (conn == null) return;
                string query = "SELECT TransactionTypeID, TypeName, Description FROM TransactionTypes ORDER BY TypeName";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                transactionTypesDt = new DataTable();
                da.Fill(transactionTypesDt);
                dataGridViewTransactionTypes.DataSource = transactionTypesDt;
                dataGridViewTransactionTypes.ReadOnly = false;
                dataGridViewTransactionTypes.AllowUserToAddRows = false;
            }
        }

        // When a row is selected, show details in TextBoxes
        private void dataGridViewTransactionTypes_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewTransactionTypes.CurrentRow != null && dataGridViewTransactionTypes.CurrentRow.Index >= 0)
            {
                var row = dataGridViewTransactionTypes.CurrentRow;
                txtTransactionTypeID.Text = row.Cells["TransactionTypeID"].Value?.ToString();
                txtTypeName.Text = row.Cells["TypeName"].Value?.ToString();
                txtDescription.Text = row.Cells["Description"].Value?.ToString();
            }
        }

        // Add new record (prepare fields)
        private void btnAdd_Click(object sender, EventArgs e)
        {
            txtTransactionTypeID.Clear();
            txtTypeName.Clear();
            txtDescription.Clear();
            txtTypeName.Focus();
            dataGridViewTransactionTypes.ClearSelection();
        }

        // Save (Add or Edit)
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTypeName.Text))
            {
                MessageBox.Show("Type Name cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                if (conn == null) return;
                if (string.IsNullOrEmpty(txtTransactionTypeID.Text)) // Add new
                {
                    string query = "INSERT INTO TransactionTypes (TypeName, Description) VALUES (@TypeName, @Description)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TypeName", txtTypeName.Text);
                        cmd.Parameters.AddWithValue("@Description", txtDescription.Text);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Record added!", "Success");
                    }
                }
                else // Edit existing
                {
                    string query = "UPDATE TransactionTypes SET TypeName = @TypeName, Description = @Description WHERE TransactionTypeID = @TransactionTypeID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TypeName", txtTypeName.Text);
                        cmd.Parameters.AddWithValue("@Description", txtDescription.Text);
                        cmd.Parameters.AddWithValue("@TransactionTypeID", Convert.ToInt32(txtTransactionTypeID.Text));
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Record updated!", "Success");
                    }
                }
                LoadTransactionTypesData();
                ClearFields();
            }
        }

        // Delete record
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTransactionTypeID.Text))
            {
                MessageBox.Show("No record selected to delete.", "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    if (conn == null) return;
                    string query = "DELETE FROM TransactionTypes WHERE TransactionTypeID = @TransactionTypeID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TransactionTypeID", Convert.ToInt32(txtTransactionTypeID.Text));
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Record deleted!", "Success");
                    }
                }
                LoadTransactionTypesData();
                ClearFields();
            }

        }

        // Clear fields
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            dataGridViewTransactionTypes.ClearSelection();
        }

        // Helper to clear textboxes
        private void ClearFields()
        {
            txtTransactionTypeID.Clear();
            txtTypeName.Clear();
            txtDescription.Clear();
        }

        private void TransactionTypesDataWindow_Load(object sender, EventArgs e)
        {

        }
    }
}
