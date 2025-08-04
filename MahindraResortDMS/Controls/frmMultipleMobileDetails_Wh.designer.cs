namespace MahindraResortDMS.UI.Controls
{
    partial class frmMultipleMobileDetails_Wh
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dgvReceiptDetails = new System.Windows.Forms.DataGridView();
            this.WarehouseID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MobileNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CAFBarcode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.WHCartonNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.WHFolderNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.WHFormNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CustomerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RetrievedDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IsRetrieved = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CAFStatusID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CAFStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReceiptDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgvReceiptDetails);
            this.groupBox1.Location = new System.Drawing.Point(10, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(773, 155);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // dgvReceiptDetails
            // 
            this.dgvReceiptDetails.AllowUserToAddRows = false;
            this.dgvReceiptDetails.AllowUserToDeleteRows = false;
            this.dgvReceiptDetails.AllowUserToResizeColumns = false;
            this.dgvReceiptDetails.AllowUserToResizeRows = false;
            this.dgvReceiptDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReceiptDetails.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvReceiptDetails.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvReceiptDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.WarehouseID,
            this.MobileNo,
            this.CAFBarcode,
            this.WHCartonNo,
            this.WHFolderNo,
            this.WHFormNo,
            this.CustomerName,
            this.RetrievedDate,
            this.IsRetrieved,
            this.CAFStatusID,
            this.CAFStatus});
            this.dgvReceiptDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReceiptDetails.Location = new System.Drawing.Point(3, 16);
            this.dgvReceiptDetails.MultiSelect = false;
            this.dgvReceiptDetails.Name = "dgvReceiptDetails";
            this.dgvReceiptDetails.ReadOnly = true;
            this.dgvReceiptDetails.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvReceiptDetails.RowHeadersVisible = false;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvReceiptDetails.RowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvReceiptDetails.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvReceiptDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReceiptDetails.Size = new System.Drawing.Size(767, 136);
            this.dgvReceiptDetails.TabIndex = 0;
            this.dgvReceiptDetails.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvReceiptDetails_CellClick);
            // 
            // WarehouseID
            // 
            this.WarehouseID.DataPropertyName = "WarehouseID";
            this.WarehouseID.HeaderText = "WarehouseID";
            this.WarehouseID.Name = "WarehouseID";
            this.WarehouseID.ReadOnly = true;
            this.WarehouseID.Visible = false;
            // 
            // MobileNo
            // 
            this.MobileNo.DataPropertyName = "MobileNo";
            this.MobileNo.HeaderText = "Mobile No";
            this.MobileNo.Name = "MobileNo";
            this.MobileNo.ReadOnly = true;
            this.MobileNo.Visible = false;
            // 
            // CAFBarcode
            // 
            this.CAFBarcode.DataPropertyName = "CAFBarcode";
            this.CAFBarcode.FillWeight = 93.27411F;
            this.CAFBarcode.HeaderText = "CAF Barcode";
            this.CAFBarcode.Name = "CAFBarcode";
            this.CAFBarcode.ReadOnly = true;
            // 
            // WHCartonNo
            // 
            this.WHCartonNo.DataPropertyName = "WHCartonNo";
            this.WHCartonNo.FillWeight = 93.27411F;
            this.WHCartonNo.HeaderText = "Carton No";
            this.WHCartonNo.Name = "WHCartonNo";
            this.WHCartonNo.ReadOnly = true;
            // 
            // WHFolderNo
            // 
            this.WHFolderNo.DataPropertyName = "WHFolderNo";
            this.WHFolderNo.FillWeight = 93.27411F;
            this.WHFolderNo.HeaderText = "Folder No";
            this.WHFolderNo.Name = "WHFolderNo";
            this.WHFolderNo.ReadOnly = true;
            // 
            // WHFormNo
            // 
            this.WHFormNo.DataPropertyName = "WHFormNo";
            this.WHFormNo.FillWeight = 93.27411F;
            this.WHFormNo.HeaderText = "Form No";
            this.WHFormNo.Name = "WHFormNo";
            this.WHFormNo.ReadOnly = true;
            // 
            // CustomerName
            // 
            this.CustomerName.DataPropertyName = "CustomerName";
            this.CustomerName.FillWeight = 126.9036F;
            this.CustomerName.HeaderText = "Customer Name";
            this.CustomerName.Name = "CustomerName";
            this.CustomerName.ReadOnly = true;
            // 
            // RetrievedDate
            // 
            this.RetrievedDate.DataPropertyName = "RetrievedDate";
            this.RetrievedDate.HeaderText = "RetrievedDate";
            this.RetrievedDate.Name = "RetrievedDate";
            this.RetrievedDate.ReadOnly = true;
            this.RetrievedDate.Visible = false;
            // 
            // IsRetrieved
            // 
            this.IsRetrieved.DataPropertyName = "IsRetrieved";
            this.IsRetrieved.HeaderText = "IsRetrieved";
            this.IsRetrieved.Name = "IsRetrieved";
            this.IsRetrieved.ReadOnly = true;
            this.IsRetrieved.Visible = false;
            // 
            // CAFStatusID
            // 
            this.CAFStatusID.DataPropertyName = "CAFStatusID";
            this.CAFStatusID.HeaderText = "CAFStatusID";
            this.CAFStatusID.Name = "CAFStatusID";
            this.CAFStatusID.ReadOnly = true;
            this.CAFStatusID.Visible = false;
            // 
            // CAFStatus
            // 
            this.CAFStatus.DataPropertyName = "CAFStatus";
            this.CAFStatus.HeaderText = "CAF Status";
            this.CAFStatus.Name = "CAFStatus";
            this.CAFStatus.ReadOnly = true;
            // 
            // frmMultipleMobileDetails_Wh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(794, 162);
            this.Controls.Add(this.groupBox1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMultipleMobileDetails_Wh";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Warehous Receipt Details";
            this.Load += new System.EventHandler(this.frmMultipleMobileDetails_Wh_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReceiptDetails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dgvReceiptDetails;
        private System.Windows.Forms.DataGridViewTextBoxColumn WarehouseID;
        private System.Windows.Forms.DataGridViewTextBoxColumn MobileNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn CAFBarcode;
        private System.Windows.Forms.DataGridViewTextBoxColumn WHCartonNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn WHFolderNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn WHFormNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn CustomerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn RetrievedDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn IsRetrieved;
        private System.Windows.Forms.DataGridViewTextBoxColumn CAFStatusID;
        private System.Windows.Forms.DataGridViewTextBoxColumn CAFStatus;
    }
}