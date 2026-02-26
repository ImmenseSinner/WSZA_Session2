namespace WorldSkill
{
    partial class ControlWindow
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
            this.btnManageAmenities = new System.Windows.Forms.Button();
            this.btnManageTransactionTypes = new System.Windows.Forms.Button();
            this.btnViewReports = new System.Windows.Forms.Button();
            this.CloseApplication = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnManageAmenities
            // 
            this.btnManageAmenities.Location = new System.Drawing.Point(72, 68);
            this.btnManageAmenities.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnManageAmenities.Name = "btnManageAmenities";
            this.btnManageAmenities.Size = new System.Drawing.Size(181, 26);
            this.btnManageAmenities.TabIndex = 0;
            this.btnManageAmenities.Text = "Manage Amenities";
            this.btnManageAmenities.UseVisualStyleBackColor = true;
            this.btnManageAmenities.Click += new System.EventHandler(this.btnManageAmenities_Click);
            // 
            // btnManageTransactionTypes
            // 
            this.btnManageTransactionTypes.Location = new System.Drawing.Point(72, 107);
            this.btnManageTransactionTypes.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnManageTransactionTypes.Name = "btnManageTransactionTypes";
            this.btnManageTransactionTypes.Size = new System.Drawing.Size(181, 25);
            this.btnManageTransactionTypes.TabIndex = 1;
            this.btnManageTransactionTypes.Text = "Manage Transaction Types";
            this.btnManageTransactionTypes.UseVisualStyleBackColor = true;
            this.btnManageTransactionTypes.Click += new System.EventHandler(this.btnManageTransactionTypes_Click_1);
            // 
            // btnViewReports
            // 
            this.btnViewReports.Location = new System.Drawing.Point(72, 145);
            this.btnViewReports.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnViewReports.Name = "btnViewReports";
            this.btnViewReports.Size = new System.Drawing.Size(181, 25);
            this.btnViewReports.TabIndex = 2;
            this.btnViewReports.Text = "View Reports";
            this.btnViewReports.UseVisualStyleBackColor = true;
            this.btnViewReports.Click += new System.EventHandler(this.btnViewReports_Click);
            // 
            // CloseApplication
            // 
            this.CloseApplication.Location = new System.Drawing.Point(72, 229);
            this.CloseApplication.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.CloseApplication.Name = "CloseApplication";
            this.CloseApplication.Size = new System.Drawing.Size(181, 23);
            this.CloseApplication.TabIndex = 4;
            this.CloseApplication.Text = "Close Application";
            this.CloseApplication.UseVisualStyleBackColor = true;
            this.CloseApplication.Click += new System.EventHandler(this.CloseApplication_Click);
            // 
            // ControlWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(533, 292);
            this.Controls.Add(this.CloseApplication);
            this.Controls.Add(this.btnViewReports);
            this.Controls.Add(this.btnManageTransactionTypes);
            this.Controls.Add(this.btnManageAmenities);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "ControlWindow";
            this.Text = "ControlWindow";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnManageAmenities;
        private System.Windows.Forms.Button btnManageTransactionTypes;
        private System.Windows.Forms.Button btnViewReports;
        private System.Windows.Forms.Button CloseApplication;
    }
}