namespace MahindraResortDMS.UI
{
    partial class frmDumpRecordSelectionOnMobile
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
            this.grpActivation = new System.Windows.Forms.GroupBox();
            this.dgvChurnDumpDetails = new System.Windows.Forms.DataGridView();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnSubmitNew = new System.Windows.Forms.Button();
            this.Select = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.CAFStatusID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InwardID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CafBarcode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MobileNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.WHName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AgencyName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BoxCat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CartonNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CAFStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FolderNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FormNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CustomerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AgencyID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpActivation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChurnDumpDetails)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpActivation
            // 
            this.grpActivation.Controls.Add(this.dgvChurnDumpDetails);
            this.grpActivation.Location = new System.Drawing.Point(12, 12);
            this.grpActivation.Name = "grpActivation";
            this.grpActivation.Size = new System.Drawing.Size(1170, 180);
            this.grpActivation.TabIndex = 0;
            this.grpActivation.TabStop = false;
            this.grpActivation.Text = "Churn Dump Details";
            // 
            // dgvChurnDumpDetails
            // 
            this.dgvChurnDumpDetails.AllowUserToAddRows = false;
            this.dgvChurnDumpDetails.AllowUserToDeleteRows = false;
            this.dgvChurnDumpDetails.AllowUserToResizeColumns = false;
            this.dgvChurnDumpDetails.AllowUserToResizeRows = false;
            this.dgvChurnDumpDetails.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvChurnDumpDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChurnDumpDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Select,
            this.CAFStatusID,
            this.InwardID,
            this.CafBarcode,
            this.MobileNo,
            this.WHName,
            this.AgencyName,
            this.BoxCat,
            this.CartonNo,
            this.CAFStatus,
            this.FolderNo,
            this.FormNo,
            this.CustomerName,
            this.AgencyID});
            this.dgvChurnDumpDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChurnDumpDetails.Location = new System.Drawing.Point(3, 16);
            this.dgvChurnDumpDetails.Name = "dgvChurnDumpDetails";
            this.dgvChurnDumpDetails.RowHeadersVisible = false;
            this.dgvChurnDumpDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChurnDumpDetails.Size = new System.Drawing.Size(1164, 161);
            this.dgvChurnDumpDetails.TabIndex = 1;
            this.dgvChurnDumpDetails.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvActDumpDetails_CellContentClick);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnSubmitNew);
            this.groupBox3.Location = new System.Drawing.Point(12, 194);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(912, 40);
            this.groupBox3.TabIndex = 13;
            this.groupBox3.TabStop = false;
            this.groupBox3.Visible = false;
            // 
            // btnSubmitNew
            // 
            this.btnSubmitNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnSubmitNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmitNew.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubmitNew.Location = new System.Drawing.Point(415, 11);
            this.btnSubmitNew.Name = "btnSubmitNew";
            this.btnSubmitNew.Size = new System.Drawing.Size(83, 23);
            this.btnSubmitNew.TabIndex = 6;
            this.btnSubmitNew.Text = "&Submit";
            this.btnSubmitNew.UseVisualStyleBackColor = false;
            this.btnSubmitNew.Click += new System.EventHandler(this.btnSubmitNew_Click);
            // 
            // Select
            // 
            this.Select.HeaderText = "Select";
            this.Select.Name = "Select";
            this.Select.TrueValue = "true";
            this.Select.Width = 50;
            // 
            // CAFStatusID
            // 
            this.CAFStatusID.DataPropertyName = "CAFStatusID";
            this.CAFStatusID.HeaderText = "CAFStatusID";
            this.CAFStatusID.Name = "CAFStatusID";
            this.CAFStatusID.Visible = false;
            // 
            // InwardID
            // 
            this.InwardID.DataPropertyName = "InwardID";
            this.InwardID.HeaderText = "InwardID";
            this.InwardID.Name = "InwardID";
            this.InwardID.Visible = false;
            // 
            // CafBarcode
            // 
            this.CafBarcode.DataPropertyName = "CAFBarcode";
            this.CafBarcode.HeaderText = "CAF Barcode";
            this.CafBarcode.Name = "CafBarcode";
            // 
            // MobileNo
            // 
            this.MobileNo.DataPropertyName = "MobileNo";
            this.MobileNo.HeaderText = "Mobile No";
            this.MobileNo.Name = "MobileNo";
            // 
            // WHName
            // 
            this.WHName.DataPropertyName = "WHName";
            this.WHName.HeaderText = "WHName";
            this.WHName.Name = "WHName";
            // 
            // AgencyName
            // 
            this.AgencyName.DataPropertyName = "AgencyName";
            this.AgencyName.HeaderText = "Agency Name";
            this.AgencyName.Name = "AgencyName";
            // 
            // BoxCat
            // 
            this.BoxCat.DataPropertyName = "BoxCat";
            this.BoxCat.HeaderText = "BoxCat";
            this.BoxCat.Name = "BoxCat";
            // 
            // CartonNo
            // 
            this.CartonNo.DataPropertyName = "CartonNo";
            this.CartonNo.HeaderText = "Carton No";
            this.CartonNo.Name = "CartonNo";
            // 
            // CAFStatus
            // 
            this.CAFStatus.DataPropertyName = "CAFStatus";
            this.CAFStatus.HeaderText = "CAF Status";
            this.CAFStatus.Name = "CAFStatus";
            // 
            // FolderNo
            // 
            this.FolderNo.DataPropertyName = "FolderNo";
            this.FolderNo.HeaderText = "Folder No";
            this.FolderNo.Name = "FolderNo";
            // 
            // FormNo
            // 
            this.FormNo.DataPropertyName = "FormNo";
            this.FormNo.HeaderText = "Form No";
            this.FormNo.Name = "FormNo";
            // 
            // CustomerName
            // 
            this.CustomerName.DataPropertyName = "CustomerName";
            this.CustomerName.HeaderText = "Customer Name";
            this.CustomerName.Name = "CustomerName";
            this.CustomerName.Width = 250;
            // 
            // AgencyID
            // 
            this.AgencyID.DataPropertyName = "AgencyID";
            this.AgencyID.HeaderText = "AgencyID";
            this.AgencyID.Name = "AgencyID";
            this.AgencyID.Visible = false;
            // 
            // frmDumpRecordSelectionOnMobile
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1194, 210);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.grpActivation);
            this.Name = "frmDumpRecordSelectionOnMobile";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Mobile No. Selection";
            this.grpActivation.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChurnDumpDetails)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpActivation;
        private System.Windows.Forms.DataGridView dgvChurnDumpDetails;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnSubmitNew;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Select;
        private System.Windows.Forms.DataGridViewTextBoxColumn CAFStatusID;
        private System.Windows.Forms.DataGridViewTextBoxColumn InwardID;
        private System.Windows.Forms.DataGridViewTextBoxColumn CafBarcode;
        private System.Windows.Forms.DataGridViewTextBoxColumn MobileNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn WHName;
        private System.Windows.Forms.DataGridViewTextBoxColumn AgencyName;
        private System.Windows.Forms.DataGridViewTextBoxColumn BoxCat;
        private System.Windows.Forms.DataGridViewTextBoxColumn CartonNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn CAFStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn FolderNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn FormNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn CustomerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn AgencyID;
    }
}