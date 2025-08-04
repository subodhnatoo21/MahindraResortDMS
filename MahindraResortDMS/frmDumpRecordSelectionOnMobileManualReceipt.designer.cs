namespace MahindraResortDMS.UI
{
    partial class frmDumpRecordSelectionOnMobileManualReceipt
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
            this.WHName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CafBarcode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MobileNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BoxCat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FolderNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CAFStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CustomerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CAFStatusID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CartonNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FormNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ChurnDumpID = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
            this.grpActivation.Size = new System.Drawing.Size(912, 180);
            this.grpActivation.TabIndex = 0;
            this.grpActivation.TabStop = false;
            this.grpActivation.Text = "Churn Dump Details";
            // 
            // dgvChurnDumpDetails
            // 
            this.dgvChurnDumpDetails.AllowUserToAddRows = false;
            this.dgvChurnDumpDetails.AllowUserToDeleteRows = false;
            this.dgvChurnDumpDetails.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvChurnDumpDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChurnDumpDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChurnDumpDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Select,
            this.WHName,
            this.CafBarcode,
            this.MobileNo,
            this.BoxCat,
            this.FolderNo,
            this.CAFStatus,
            this.CustomerName,
            this.CAFStatusID,
            this.CartonNo,
            this.FormNo,
            this.ChurnDumpID});
            this.dgvChurnDumpDetails.Location = new System.Drawing.Point(17, 19);
            this.dgvChurnDumpDetails.Name = "dgvChurnDumpDetails";
            this.dgvChurnDumpDetails.RowHeadersVisible = false;
            this.dgvChurnDumpDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChurnDumpDetails.Size = new System.Drawing.Size(878, 145);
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
            this.Select.FillWeight = 35.31054F;
            this.Select.HeaderText = "Select";
            this.Select.Name = "Select";
            this.Select.TrueValue = "true";
            // 
            // WHName
            // 
            this.WHName.DataPropertyName = "WHName";
            this.WHName.FillWeight = 98.05141F;
            this.WHName.HeaderText = "WHName";
            this.WHName.Name = "WHName";
            this.WHName.ReadOnly = true;
            this.WHName.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // CafBarcode
            // 
            this.CafBarcode.DataPropertyName = "CAFBarcode";
            this.CafBarcode.FillWeight = 126.264F;
            this.CafBarcode.HeaderText = "CAF Barcode";
            this.CafBarcode.Name = "CafBarcode";
            this.CafBarcode.ReadOnly = true;
            this.CafBarcode.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // MobileNo
            // 
            this.MobileNo.DataPropertyName = "MobileNo";
            this.MobileNo.FillWeight = 128.8877F;
            this.MobileNo.HeaderText = "Mobile No";
            this.MobileNo.Name = "MobileNo";
            this.MobileNo.ReadOnly = true;
            this.MobileNo.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // BoxCat
            // 
            this.BoxCat.DataPropertyName = "BoxCat";
            this.BoxCat.FillWeight = 73.91318F;
            this.BoxCat.HeaderText = "BoxCat";
            this.BoxCat.Name = "BoxCat";
            this.BoxCat.ReadOnly = true;
            this.BoxCat.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // FolderNo
            // 
            this.FolderNo.DataPropertyName = "FolderNo";
            this.FolderNo.FillWeight = 82.53837F;
            this.FolderNo.HeaderText = "Folder No";
            this.FolderNo.Name = "FolderNo";
            this.FolderNo.ReadOnly = true;
            this.FolderNo.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // CAFStatus
            // 
            this.CAFStatus.DataPropertyName = "CAFStatus";
            this.CAFStatus.FillWeight = 98.05141F;
            this.CAFStatus.HeaderText = "CAF Status";
            this.CAFStatus.Name = "CAFStatus";
            this.CAFStatus.ReadOnly = true;
            this.CAFStatus.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // CustomerName
            // 
            this.CustomerName.DataPropertyName = "CustomerName";
            this.CustomerName.FillWeight = 98.05141F;
            this.CustomerName.HeaderText = "Customer Name";
            this.CustomerName.Name = "CustomerName";
            this.CustomerName.ReadOnly = true;
            this.CustomerName.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // CAFStatusID
            // 
            this.CAFStatusID.DataPropertyName = "CAFStatusID";
            this.CAFStatusID.HeaderText = "CAFStatusID";
            this.CAFStatusID.Name = "CAFStatusID";
            this.CAFStatusID.Visible = false;
            // 
            // CartonNo
            // 
            this.CartonNo.DataPropertyName = "CartonNo";
            this.CartonNo.FillWeight = 100.3602F;
            this.CartonNo.HeaderText = "Carton No";
            this.CartonNo.Name = "CartonNo";
            this.CartonNo.ReadOnly = true;
            this.CartonNo.Visible = false;
            // 
            // FormNo
            // 
            this.FormNo.DataPropertyName = "FormNo";
            this.FormNo.FillWeight = 49.06863F;
            this.FormNo.HeaderText = "Form No";
            this.FormNo.Name = "FormNo";
            this.FormNo.ReadOnly = true;
            this.FormNo.Visible = false;
            // 
            // ChurnDumpID
            // 
            this.ChurnDumpID.HeaderText = "ChurnDumpID";
            this.ChurnDumpID.Name = "ChurnDumpID";
            this.ChurnDumpID.Visible = false;
            // 
            // frmDumpRecordSelectionOnMobileManualReceipt
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(936, 210);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.grpActivation);
            this.Name = "frmDumpRecordSelectionOnMobileManualReceipt";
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
        private System.Windows.Forms.DataGridViewTextBoxColumn WHName;
        private System.Windows.Forms.DataGridViewTextBoxColumn CafBarcode;
        private System.Windows.Forms.DataGridViewTextBoxColumn MobileNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn BoxCat;
        private System.Windows.Forms.DataGridViewTextBoxColumn FolderNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn CAFStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn CustomerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn CAFStatusID;
        private System.Windows.Forms.DataGridViewTextBoxColumn CartonNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn FormNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn ChurnDumpID;
    }
}