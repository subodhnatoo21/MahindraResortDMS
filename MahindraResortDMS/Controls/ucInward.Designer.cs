namespace MahindraResortDMS.UI.Controls
{
    partial class ucInward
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucInward));
            this.pnlMain = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnInward = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cmbBoxCategory = new System.Windows.Forms.ComboBox();
            this.lblBoxCategory = new System.Windows.Forms.Label();
            this.cmbAgency = new System.Windows.Forms.ComboBox();
            this.cmbWHName = new System.Windows.Forms.ComboBox();
            this.lblWHName = new System.Windows.Forms.Label();
            this.txtCartonNo = new System.Windows.Forms.TextBox();
            this.lblAgencyName = new System.Windows.Forms.Label();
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
            this.pnlMain.Location = new System.Drawing.Point(28, 29);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1098, 178);
            this.pnlMain.TabIndex = 1;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnExit);
            this.groupBox2.Controls.Add(this.btnReset);
            this.groupBox2.Controls.Add(this.btnInward);
            this.groupBox2.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(164, 123);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(770, 45);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(473, 16);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(85, 23);
            this.btnExit.TabIndex = 2;
            this.btnExit.Text = "E&xit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(353, 16);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(85, 23);
            this.btnReset.TabIndex = 1;
            this.btnReset.Text = "&Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnInward
            // 
            this.btnInward.Location = new System.Drawing.Point(233, 16);
            this.btnInward.Name = "btnInward";
            this.btnInward.Size = new System.Drawing.Size(85, 23);
            this.btnInward.TabIndex = 0;
            this.btnInward.Text = "&Inward";
            this.btnInward.UseVisualStyleBackColor = true;
            this.btnInward.Click += new System.EventHandler(this.btnInward_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cmbBoxCategory);
            this.groupBox1.Controls.Add(this.lblBoxCategory);
            this.groupBox1.Controls.Add(this.cmbAgency);
            this.groupBox1.Controls.Add(this.cmbWHName);
            this.groupBox1.Controls.Add(this.lblWHName);
            this.groupBox1.Controls.Add(this.txtCartonNo);
            this.groupBox1.Controls.Add(this.lblAgencyName);
            this.groupBox1.Controls.Add(this.lblCartonNo);
            this.groupBox1.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(19, 19);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1059, 98);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Inward";
            // 
            // cmbBoxCategory
            // 
            this.cmbBoxCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBoxCategory.FormattingEnabled = true;
            this.cmbBoxCategory.Location = new System.Drawing.Point(951, 27);
            this.cmbBoxCategory.Name = "cmbBoxCategory";
            this.cmbBoxCategory.Size = new System.Drawing.Size(89, 22);
            this.cmbBoxCategory.TabIndex = 5;
            this.cmbBoxCategory.Visible = false;
            // 
            // lblBoxCategory
            // 
            this.lblBoxCategory.AutoSize = true;
            this.lblBoxCategory.Location = new System.Drawing.Point(829, 30);
            this.lblBoxCategory.Name = "lblBoxCategory";
            this.lblBoxCategory.Size = new System.Drawing.Size(101, 14);
            this.lblBoxCategory.TabIndex = 4;
            this.lblBoxCategory.Text = "Box Category :";
            this.lblBoxCategory.Visible = false;
            // 
            // cmbAgency
            // 
            this.cmbAgency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAgency.FormattingEnabled = true;
            this.cmbAgency.Location = new System.Drawing.Point(392, 28);
            this.cmbAgency.Name = "cmbAgency";
            this.cmbAgency.Size = new System.Drawing.Size(160, 22);
            this.cmbAgency.TabIndex = 1;
            this.cmbAgency.SelectedIndexChanged += new System.EventHandler(this.cmbAgency_SelectedIndexChanged);
            // 
            // cmbWHName
            // 
            this.cmbWHName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbWHName.FormattingEnabled = true;
            this.cmbWHName.Location = new System.Drawing.Point(662, 28);
            this.cmbWHName.Name = "cmbWHName";
            this.cmbWHName.Size = new System.Drawing.Size(160, 22);
            this.cmbWHName.TabIndex = 3;
            this.cmbWHName.Visible = false;
            this.cmbWHName.SelectedIndexChanged += new System.EventHandler(this.cmbWHName_SelectedIndexChanged);
            // 
            // lblWHName
            // 
            this.lblWHName.AutoSize = true;
            this.lblWHName.Location = new System.Drawing.Point(563, 31);
            this.lblWHName.Name = "lblWHName";
            this.lblWHName.Size = new System.Drawing.Size(82, 14);
            this.lblWHName.TabIndex = 2;
            this.lblWHName.Text = "WH Name. :";
            this.lblWHName.Visible = false;
            // 
            // txtCartonNo
            // 
            this.txtCartonNo.Location = new System.Drawing.Point(392, 67);
            this.txtCartonNo.MaxLength = 15;
            this.txtCartonNo.Name = "txtCartonNo";
            this.txtCartonNo.Size = new System.Drawing.Size(162, 22);
            this.txtCartonNo.TabIndex = 7;
            this.txtCartonNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtCartonNo.Leave += new System.EventHandler(this.txtCartonNo_Leave);
            // 
            // lblAgencyName
            // 
            this.lblAgencyName.AutoSize = true;
            this.lblAgencyName.Location = new System.Drawing.Point(270, 31);
            this.lblAgencyName.Name = "lblAgencyName";
            this.lblAgencyName.Size = new System.Drawing.Size(101, 14);
            this.lblAgencyName.TabIndex = 0;
            this.lblAgencyName.Text = "Agency Name :";
            // 
            // lblCartonNo
            // 
            this.lblCartonNo.AutoSize = true;
            this.lblCartonNo.Location = new System.Drawing.Point(287, 67);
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
            this.tsToolBox.Size = new System.Drawing.Size(1147, 25);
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
            this.tsmWarehouseReceiptViewer.Size = new System.Drawing.Size(47, 22);
            this.tsmWarehouseReceiptViewer.Text = "Inward";
            // 
            // ucInward
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tsToolBox);
            this.Controls.Add(this.pnlMain);
            this.Name = "ucInward";
            this.Size = new System.Drawing.Size(1147, 216);
            this.Load += new System.EventHandler(this.ucInward_Load);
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
        private System.Windows.Forms.Button btnInward;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblAgencyName;
        private System.Windows.Forms.TextBox txtCartonNo;
        private System.Windows.Forms.Label lblWHName;
        private System.Windows.Forms.ComboBox cmbWHName;
        private System.Windows.Forms.ComboBox cmbAgency;
        private System.Windows.Forms.ComboBox cmbBoxCategory;
        private System.Windows.Forms.Label lblBoxCategory;
    }
}
