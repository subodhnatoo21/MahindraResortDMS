namespace MahindraResortDMS.UI.Controls
{
    partial class ucSegregation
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucSegregation));
            this.pnlMain = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cmbBoxCategory = new System.Windows.Forms.ComboBox();
            this.lblBoxCategory = new System.Windows.Forms.Label();
            this.lblORForm = new System.Windows.Forms.Label();
            this.cmbWHName = new System.Windows.Forms.ComboBox();
            this.lblWHName = new System.Windows.Forms.Label();
            this.cmbAgency = new System.Windows.Forms.ComboBox();
            this.lblAgencyName = new System.Windows.Forms.Label();
            this.txtCartonNo = new System.Windows.Forms.TextBox();
            this.txtBarcode = new System.Windows.Forms.TextBox();
            this.lblSpokeFolderNo = new System.Windows.Forms.Label();
            this.lblCartonNo = new System.Windows.Forms.Label();
            this.tsToolBox = new System.Windows.Forms.ToolStrip();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.tsmWarehouseReceiptViewer = new System.Windows.Forms.ToolStripLabel();
            this.pnlMain.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tsToolBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pnlMain.Controls.Add(this.groupBox2);
            this.pnlMain.Controls.Add(this.groupBox1);
            this.pnlMain.Location = new System.Drawing.Point(27, 28);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(993, 233);
            this.pnlMain.TabIndex = 1;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnExit);
            this.groupBox2.Controls.Add(this.btnReset);
            this.groupBox2.Controls.Add(this.btnSave);
            this.groupBox2.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(53, 160);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(886, 45);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(497, 16);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(85, 23);
            this.btnExit.TabIndex = 2;
            this.btnExit.Text = "E&xit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(401, 16);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(85, 23);
            this.btnReset.TabIndex = 1;
            this.btnReset.Text = "&Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(305, 16);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(85, 23);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "&Submit";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cmbBoxCategory);
            this.groupBox1.Controls.Add(this.lblBoxCategory);
            this.groupBox1.Controls.Add(this.lblORForm);
            this.groupBox1.Controls.Add(this.cmbWHName);
            this.groupBox1.Controls.Add(this.lblWHName);
            this.groupBox1.Controls.Add(this.cmbAgency);
            this.groupBox1.Controls.Add(this.lblAgencyName);
            this.groupBox1.Controls.Add(this.txtCartonNo);
            this.groupBox1.Controls.Add(this.txtBarcode);
            this.groupBox1.Controls.Add(this.lblSpokeFolderNo);
            this.groupBox1.Controls.Add(this.lblCartonNo);
            this.groupBox1.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(17, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(939, 142);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Segregation";
            // 
            // cmbBoxCategory
            // 
            this.cmbBoxCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBoxCategory.FormattingEnabled = true;
            this.cmbBoxCategory.Location = new System.Drawing.Point(783, 24);
            this.cmbBoxCategory.Name = "cmbBoxCategory";
            this.cmbBoxCategory.Size = new System.Drawing.Size(89, 22);
            this.cmbBoxCategory.TabIndex = 5;
            this.cmbBoxCategory.Visible = false;
            // 
            // lblBoxCategory
            // 
            this.lblBoxCategory.AutoSize = true;
            this.lblBoxCategory.Location = new System.Drawing.Point(667, 27);
            this.lblBoxCategory.Name = "lblBoxCategory";
            this.lblBoxCategory.Size = new System.Drawing.Size(101, 14);
            this.lblBoxCategory.TabIndex = 4;
            this.lblBoxCategory.Text = "Box Category :";
            this.lblBoxCategory.Visible = false;
            // 
            // lblORForm
            // 
            this.lblORForm.AutoSize = true;
            this.lblORForm.Font = new System.Drawing.Font("Verdana", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblORForm.Location = new System.Drawing.Point(530, 87);
            this.lblORForm.Name = "lblORForm";
            this.lblORForm.Size = new System.Drawing.Size(31, 17);
            this.lblORForm.TabIndex = 8;
            this.lblORForm.Text = "OR";
            // 
            // cmbWHName
            // 
            this.cmbWHName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbWHName.FormattingEnabled = true;
            this.cmbWHName.Location = new System.Drawing.Point(484, 24);
            this.cmbWHName.Name = "cmbWHName";
            this.cmbWHName.Size = new System.Drawing.Size(162, 22);
            this.cmbWHName.TabIndex = 3;
            this.cmbWHName.Visible = false;
            this.cmbWHName.SelectedIndexChanged += new System.EventHandler(this.cmbWHName_SelectedIndexChanged);
            // 
            // lblWHName
            // 
            this.lblWHName.AutoSize = true;
            this.lblWHName.Location = new System.Drawing.Point(388, 27);
            this.lblWHName.Name = "lblWHName";
            this.lblWHName.Size = new System.Drawing.Size(82, 14);
            this.lblWHName.TabIndex = 2;
            this.lblWHName.Text = "WH Name. :";
            this.lblWHName.Visible = false;
            // 
            // cmbAgency
            // 
            this.cmbAgency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAgency.FormattingEnabled = true;
            this.cmbAgency.Location = new System.Drawing.Point(210, 24);
            this.cmbAgency.Name = "cmbAgency";
            this.cmbAgency.Size = new System.Drawing.Size(162, 22);
            this.cmbAgency.TabIndex = 1;
            this.cmbAgency.SelectedIndexChanged += new System.EventHandler(this.cmbAgency_SelectedIndexChanged);
            // 
            // lblAgencyName
            // 
            this.lblAgencyName.AutoSize = true;
            this.lblAgencyName.Location = new System.Drawing.Point(93, 27);
            this.lblAgencyName.Name = "lblAgencyName";
            this.lblAgencyName.Size = new System.Drawing.Size(101, 14);
            this.lblAgencyName.TabIndex = 0;
            this.lblAgencyName.Text = "Agency Name :";
            // 
            // txtCartonNo
            // 
            this.txtCartonNo.Location = new System.Drawing.Point(210, 61);
            this.txtCartonNo.MaxLength = 15;
            this.txtCartonNo.Name = "txtCartonNo";
            this.txtCartonNo.Size = new System.Drawing.Size(162, 22);
            this.txtCartonNo.TabIndex = 7;
            this.txtCartonNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtCartonNo.Leave += new System.EventHandler(this.txtCartonNo_Leave);
            // 
            // txtBarcode
            // 
            this.txtBarcode.Location = new System.Drawing.Point(210, 103);
            this.txtBarcode.MaxLength = 12;
            this.txtBarcode.Name = "txtBarcode";
            this.txtBarcode.Size = new System.Drawing.Size(162, 22);
            this.txtBarcode.TabIndex = 10;
            this.txtBarcode.Leave += new System.EventHandler(this.txtBarcode_Leave);
            // 
            // lblSpokeFolderNo
            // 
            this.lblSpokeFolderNo.AutoSize = true;
            this.lblSpokeFolderNo.Location = new System.Drawing.Point(78, 106);
            this.lblSpokeFolderNo.Name = "lblSpokeFolderNo";
            this.lblSpokeFolderNo.Size = new System.Drawing.Size(116, 14);
            this.lblSpokeFolderNo.TabIndex = 9;
            this.lblSpokeFolderNo.Text = "Printed Barcode :";
            // 
            // lblCartonNo
            // 
            this.lblCartonNo.AutoSize = true;
            this.lblCartonNo.Location = new System.Drawing.Point(110, 64);
            this.lblCartonNo.Name = "lblCartonNo";
            this.lblCartonNo.Size = new System.Drawing.Size(84, 14);
            this.lblCartonNo.TabIndex = 6;
            this.lblCartonNo.Text = "Carton No. :";
            // 
            // tsToolBox
            // 
            this.tsToolBox.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("tsToolBox.BackgroundImage")));
            this.tsToolBox.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tsToolBox.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButton1,
            this.tsmWarehouseReceiptViewer});
            this.tsToolBox.Location = new System.Drawing.Point(0, 0);
            this.tsToolBox.Name = "tsToolBox";
            this.tsToolBox.Size = new System.Drawing.Size(1046, 25);
            this.tsToolBox.TabIndex = 0;
            this.tsToolBox.Text = "toolStrip1";
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripButton1.AutoSize = false;
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton1.Image = global::MahindraResortDMS.UI.Properties.Resources.Close;
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton1.Text = "Close";
            this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // tsmWarehouseReceiptViewer
            // 
            this.tsmWarehouseReceiptViewer.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.tsmWarehouseReceiptViewer.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.tsmWarehouseReceiptViewer.Name = "tsmWarehouseReceiptViewer";
            this.tsmWarehouseReceiptViewer.Size = new System.Drawing.Size(76, 22);
            this.tsmWarehouseReceiptViewer.Text = "Segregation";
            // 
            // ucSegregation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tsToolBox);
            this.Controls.Add(this.pnlMain);
            this.Name = "ucSegregation";
            this.Size = new System.Drawing.Size(1046, 279);
            this.Load += new System.EventHandler(this.ucSegregation_Load);
            this.pnlMain.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tsToolBox.ResumeLayout(false);
            this.tsToolBox.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ToolStrip tsToolBox;
        private System.Windows.Forms.ToolStripLabel tsmWarehouseReceiptViewer;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.Label lblCartonNo;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.TextBox txtBarcode;
        private System.Windows.Forms.Label lblSpokeFolderNo;
        private System.Windows.Forms.TextBox txtCartonNo;
        private System.Windows.Forms.ComboBox cmbAgency;
        private System.Windows.Forms.Label lblAgencyName;
        private System.Windows.Forms.ComboBox cmbWHName;
        private System.Windows.Forms.Label lblWHName;
        private System.Windows.Forms.Label lblORForm;
        private System.Windows.Forms.ComboBox cmbBoxCategory;
        private System.Windows.Forms.Label lblBoxCategory;
    }
}
