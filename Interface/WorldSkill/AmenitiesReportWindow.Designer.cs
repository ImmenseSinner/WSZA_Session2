namespace WorldSkill
{
    partial class AmenitiesReportWindow
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridViewAmenitiesReport = new System.Windows.Forms.DataGridView();
            this.btnBackToControl = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAmenitiesReport)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewAmenitiesReport
            // 
            this.dataGridViewAmenitiesReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewAmenitiesReport.Location = new System.Drawing.Point(228, 66);
            this.dataGridViewAmenitiesReport.Name = "dataGridViewAmenitiesReport";
            this.dataGridViewAmenitiesReport.RowHeadersWidth = 62;
            this.dataGridViewAmenitiesReport.RowTemplate.Height = 28;
            this.dataGridViewAmenitiesReport.Size = new System.Drawing.Size(240, 150);
            this.dataGridViewAmenitiesReport.TabIndex = 0;
            // 
            // btnBackToControl
            // 
            this.btnBackToControl.Location = new System.Drawing.Point(262, 286);
            this.btnBackToControl.Name = "btnBackToControl";
            this.btnBackToControl.Size = new System.Drawing.Size(179, 63);
            this.btnBackToControl.TabIndex = 1;
            this.btnBackToControl.Text = "Back To Control";
            this.btnBackToControl.UseVisualStyleBackColor = true;
            // 
            // AmenitiesReportWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnBackToControl);
            this.Controls.Add(this.dataGridViewAmenitiesReport);
            this.Name = "AmenitiesReportWindow";
            this.Text = "AmenitiesReportWindow";
            this.Load += new System.EventHandler(this.AmenitiesReportWindow_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAmenitiesReport)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewAmenitiesReport;
        private System.Windows.Forms.Button btnBackToControl;
    }
}