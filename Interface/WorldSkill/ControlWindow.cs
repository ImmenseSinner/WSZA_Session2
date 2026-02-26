using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WorldSkill
{
    public partial class ControlWindow : Form
    {
        public ControlWindow()
        {
            InitializeComponent();
        }

        private void btnManageAmenities_Click(object sender, EventArgs e)
        {
            AmenitiesDataWindow amenitiesForm = new AmenitiesDataWindow();
            amenitiesForm.Show();
        }

        private void btnManageTransactionTypes_Click(object sender, EventArgs e)
        {
          
        }

        // You would have similar methods for report windows
        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void CloseApplication_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnManageTransactionTypes_Click_1(object sender, EventArgs e)
        {
            TransactionTypesDataWindow transactionTypesForm = new TransactionTypesDataWindow();
            transactionTypesForm.Show();
        }

        private void btnViewReports_Click(object sender, EventArgs e)
        {
        }
    }
}
