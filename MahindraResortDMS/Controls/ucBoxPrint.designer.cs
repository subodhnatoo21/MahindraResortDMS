namespace MahindraResortDMS.UI.Controls
{
    partial class ucBoxPrint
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucBoxPrint));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtCartonNo = new System.Windows.Forms.TextBox();
            this.btnShow = new System.Windows.Forms.Button();
            this.lblCartonNo = new System.Windows.Forms.Label();
            this.tsToolBox = new System.Windows.Forms.ToolStrip();
            this.tClose = new System.Windows.Forms.ToolStripButton();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.tsbtnGetimage = new System.Windows.Forms.ToolStripButton();
            this.toolStripLabel2 = new System.Windows.Forms.ToolStripLabel();
            this.grpActivation = new System.Windows.Forms.GroupBox();
            this.chkAll = new System.Windows.Forms.CheckBox();
            this.btnGenerateBoxPrint = new System.Windows.Forms.Button();
            this.dgvFolderDetails = new System.Windows.Forms.DataGridView();
            this.Select = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ReceiptBoxID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CartonNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FolderNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NoOfForms = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CAFStatusID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.pnlDetails = new System.Windows.Forms.Panel();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.tsToolBox.SuspendLayout();
            this.grpActivation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFolderDetails)).BeginInit();
            this.pnlDetails.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Location = new System.Drawing.Point(16, 28);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1158, 67);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.groupBox2.Controls.Add(this.txtCartonNo);
            this.groupBox2.Controls.Add(this.btnShow);
            this.groupBox2.Controls.Add(this.lblCartonNo);
            this.groupBox2.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(126, 7);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(906, 52);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            // 
            // txtCartonNo
            // 
            this.txtCartonNo.Location = new System.Drawing.Point(350, 16);
            this.txtCartonNo.MaxLength = 7;
            this.txtCartonNo.Name = "txtCartonNo";
            this.txtCartonNo.Size = new System.Drawing.Size(162, 22);
            this.txtCartonNo.TabIndex = 1;
            this.txtCartonNo.TextChanged += new System.EventHandler(this.txtCartonNo_TextChanged);
            // 
            // btnShow
            // 
            this.btnShow.Location = new System.Drawing.Point(538, 12);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(116, 32);
            this.btnShow.TabIndex = 2;
            this.btnShow.Text = "&Show";
            this.btnShow.UseVisualStyleBackColor = true;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // lblCartonNo
            // 
            this.lblCartonNo.AutoSize = true;
            this.lblCartonNo.Location = new System.Drawing.Point(252, 19);
            this.lblCartonNo.Name = "lblCartonNo";
            this.lblCartonNo.Size = new System.Drawing.Size(88, 14);
            this.lblCartonNo.TabIndex = 0;
            this.lblCartonNo.Text = "Carton No* :";
            // 
            // tsToolBox
            // 
            this.tsToolBox.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("tsToolBox.BackgroundImage")));
            this.tsToolBox.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tsToolBox.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tClose,
            this.toolStripLabel1,
            this.tsbtnGetimage,
            this.toolStripLabel2});
            this.tsToolBox.Location = new System.Drawing.Point(0, 0);
            this.tsToolBox.Name = "tsToolBox";
            this.tsToolBox.Size = new System.Drawing.Size(1191, 25);
            this.tsToolBox.TabIndex = 0;
            this.tsToolBox.Text = "toolStrip1";
            // 
            // tClose
            // 
            this.tClose.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tClose.AutoSize = false;
            this.tClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.tClose.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tClose.Image = ((System.Drawing.Image)(resources.GetObject("tClose.Image")));
            this.tClose.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tClose.Name = "tClose";
            this.tClose.Size = new System.Drawing.Size(23, 22);
            this.tClose.Text = "Close";
            this.tClose.Click += new System.EventHandler(this.tClose_Click);
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.toolStripLabel1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(58, 22);
            this.toolStripLabel1.Text = "Box Print";
            // 
            // tsbtnGetimage
            // 
            this.tsbtnGetimage.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnGetimage.Image = ((System.Drawing.Image)(resources.GetObject("tsbtnGetimage.Image")));
            this.tsbtnGetimage.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnGetimage.Name = "tsbtnGetimage";
            this.tsbtnGetimage.Size = new System.Drawing.Size(23, 22);
            this.tsbtnGetimage.Text = "toolStripButton1";
            this.tsbtnGetimage.Visible = false;
            // 
            // toolStripLabel2
            // 
            this.toolStripLabel2.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripLabel2.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripLabel2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.toolStripLabel2.Name = "toolStripLabel2";
            this.toolStripLabel2.Size = new System.Drawing.Size(0, 22);
            // 
            // grpActivation
            // 
            this.grpActivation.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.grpActivation.Controls.Add(this.chkAll);
            this.grpActivation.Controls.Add(this.btnGenerateBoxPrint);
            this.grpActivation.Controls.Add(this.dgvFolderDetails);
            this.grpActivation.Location = new System.Drawing.Point(292, 101);
            this.grpActivation.Name = "grpActivation";
            this.grpActivation.Size = new System.Drawing.Size(550, 255);
            this.grpActivation.TabIndex = 2;
            this.grpActivation.TabStop = false;
            this.grpActivation.Text = "Select Folders";
            // 
            // chkAll
            // 
            this.chkAll.AutoSize = true;
            this.chkAll.Location = new System.Drawing.Point(33, 18);
            this.chkAll.Name = "chkAll";
            this.chkAll.Size = new System.Drawing.Size(70, 17);
            this.chkAll.TabIndex = 0;
            this.chkAll.Text = "Select All";
            this.chkAll.UseVisualStyleBackColor = true;
            this.chkAll.CheckedChanged += new System.EventHandler(this.chkAll_CheckedChanged);
            // 
            // btnGenerateBoxPrint
            // 
            this.btnGenerateBoxPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerateBoxPrint.Location = new System.Drawing.Point(208, 216);
            this.btnGenerateBoxPrint.Name = "btnGenerateBoxPrint";
            this.btnGenerateBoxPrint.Size = new System.Drawing.Size(134, 36);
            this.btnGenerateBoxPrint.TabIndex = 2;
            this.btnGenerateBoxPrint.Text = "&Generate Box Print";
            this.btnGenerateBoxPrint.UseVisualStyleBackColor = true;
            this.btnGenerateBoxPrint.Click += new System.EventHandler(this.btnGenerateBoxPrint_Click);
            // 
            // dgvFolderDetails
            // 
            this.dgvFolderDetails.AllowUserToAddRows = false;
            this.dgvFolderDetails.AllowUserToDeleteRows = false;
            this.dgvFolderDetails.AllowUserToResizeColumns = false;
            this.dgvFolderDetails.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvFolderDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFolderDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFolderDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Select,
            this.ReceiptBoxID,
            this.CartonNo,
            this.FolderNo,
            this.NoOfForms,
            this.CAFStatusID});
            this.dgvFolderDetails.Location = new System.Drawing.Point(33, 39);
            this.dgvFolderDetails.MultiSelect = false;
            this.dgvFolderDetails.Name = "dgvFolderDetails";
            this.dgvFolderDetails.RowHeadersVisible = false;
            this.dgvFolderDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFolderDetails.Size = new System.Drawing.Size(490, 172);
            this.dgvFolderDetails.TabIndex = 1;
            // 
            // Select
            // 
            this.Select.FillWeight = 36.01227F;
            this.Select.HeaderText = "Select";
            this.Select.Name = "Select";
            this.Select.TrueValue = "true";
            // 
            // ReceiptBoxID
            // 
            this.ReceiptBoxID.DataPropertyName = "ReceiptBoxID";
            this.ReceiptBoxID.HeaderText = "ReceiptBoxID";
            this.ReceiptBoxID.Name = "ReceiptBoxID";
            this.ReceiptBoxID.Visible = false;
            // 
            // CartonNo
            // 
            this.CartonNo.DataPropertyName = "CartonNo";
            this.CartonNo.FillWeight = 84.17867F;
            this.CartonNo.HeaderText = "Carton No";
            this.CartonNo.Name = "CartonNo";
            this.CartonNo.ReadOnly = true;
            // 
            // FolderNo
            // 
            this.FolderNo.DataPropertyName = "FolderNo";
            this.FolderNo.FillWeight = 84.17867F;
            this.FolderNo.HeaderText = "Folder No";
            this.FolderNo.Name = "FolderNo";
            this.FolderNo.ReadOnly = true;
            // 
            // NoOfForms
            // 
            this.NoOfForms.DataPropertyName = "NoOfForms";
            this.NoOfForms.HeaderText = "No. Of Forms";
            this.NoOfForms.Name = "NoOfForms";
            this.NoOfForms.ReadOnly = true;
            // 
            // CAFStatusID
            // 
            this.CAFStatusID.DataPropertyName = "CAFStatusID";
            this.CAFStatusID.HeaderText = "CAFStatusID";
            this.CAFStatusID.Name = "CAFStatusID";
            this.CAFStatusID.ReadOnly = true;
            this.CAFStatusID.Visible = false;
            // 
            // reportViewer1
            // 
            this.reportViewer1.Location = new System.Drawing.Point(0, 0);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(1191, 800);
            this.reportViewer1.TabIndex = 0;
            // 
            // pnlDetails
            // 
            this.pnlDetails.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pnlDetails.AutoScroll = true;
            this.pnlDetails.Controls.Add(this.reportViewer1);
            this.pnlDetails.Location = new System.Drawing.Point(45, 362);
            this.pnlDetails.Name = "pnlDetails";
            this.pnlDetails.Size = new System.Drawing.Size(1100, 330);
            this.pnlDetails.TabIndex = 3;
            // 
            // ucBoxPrint
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.pnlDetails);
            this.Controls.Add(this.grpActivation);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.tsToolBox);
            this.Name = "ucBoxPrint";
            this.Size = new System.Drawing.Size(1191, 707);
            this.Load += new System.EventHandler(this.ucBoxPrint_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.tsToolBox.ResumeLayout(false);
            this.tsToolBox.PerformLayout();
            this.grpActivation.ResumeLayout(false);
            this.grpActivation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFolderDetails)).EndInit();
            this.pnlDetails.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ToolStrip tsToolBox;
        private System.Windows.Forms.ToolStripButton tClose;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.ToolStripButton tsbtnGetimage;
        private System.Windows.Forms.ToolStripLabel toolStripLabel2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtCartonNo;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.Label lblCartonNo;
        private System.Windows.Forms.GroupBox grpActivation;
        private System.Windows.Forms.DataGridView dgvFolderDetails;
        private System.Windows.Forms.Button btnGenerateBoxPrint;
        private System.Windows.Forms.CheckBox chkAll;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Select;
        private System.Windows.Forms.DataGridViewTextBoxColumn ReceiptBoxID;
        private System.Windows.Forms.DataGridViewTextBoxColumn CartonNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn FolderNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn NoOfForms;
        private System.Windows.Forms.DataGridViewTextBoxColumn CAFStatusID;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.Panel pnlDetails;
    }
}
