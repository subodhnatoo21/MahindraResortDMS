namespace MahindraResortDMS.UI.Controls
{
    partial class ucInwardBarcodePrinting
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucInwardBarcodePrinting));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cmbBoxCategory = new System.Windows.Forms.ComboBox();
            this.lblBoxCategory = new System.Windows.Forms.Label();
            this.cmbWHName = new System.Windows.Forms.ComboBox();
            this.lblWHName = new System.Windows.Forms.Label();
            this.cmbAgency = new System.Windows.Forms.ComboBox();
            this.txtCartonNo = new System.Windows.Forms.TextBox();
            this.btnGenerateBarCode = new System.Windows.Forms.Button();
            this.lblAgency = new System.Windows.Forms.Label();
            this.lblCartonNoFrom = new System.Windows.Forms.Label();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.tsToolBox = new System.Windows.Forms.ToolStrip();
            this.tClose = new System.Windows.Forms.ToolStripButton();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.tsbtnGetimage = new System.Windows.Forms.ToolStripButton();
            this.toolStripLabel2 = new System.Windows.Forms.ToolStripLabel();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.tsToolBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Location = new System.Drawing.Point(19, 28);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1242, 196);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.groupBox2.Controls.Add(this.cmbBoxCategory);
            this.groupBox2.Controls.Add(this.lblBoxCategory);
            this.groupBox2.Controls.Add(this.cmbWHName);
            this.groupBox2.Controls.Add(this.lblWHName);
            this.groupBox2.Controls.Add(this.cmbAgency);
            this.groupBox2.Controls.Add(this.txtCartonNo);
            this.groupBox2.Controls.Add(this.btnGenerateBarCode);
            this.groupBox2.Controls.Add(this.lblAgency);
            this.groupBox2.Controls.Add(this.lblCartonNoFrom);
            this.groupBox2.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(6, 15);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1230, 164);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            // 
            // cmbBoxCategory
            // 
            this.cmbBoxCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBoxCategory.FormattingEnabled = true;
            this.cmbBoxCategory.Location = new System.Drawing.Point(819, 34);
            this.cmbBoxCategory.Name = "cmbBoxCategory";
            this.cmbBoxCategory.Size = new System.Drawing.Size(148, 22);
            this.cmbBoxCategory.TabIndex = 9;
            this.cmbBoxCategory.Visible = false;
            // 
            // lblBoxCategory
            // 
            this.lblBoxCategory.AutoSize = true;
            this.lblBoxCategory.Location = new System.Drawing.Point(703, 37);
            this.lblBoxCategory.Name = "lblBoxCategory";
            this.lblBoxCategory.Size = new System.Drawing.Size(101, 14);
            this.lblBoxCategory.TabIndex = 8;
            this.lblBoxCategory.Text = "Box Category :";
            this.lblBoxCategory.Visible = false;
            // 
            // cmbWHName
            // 
            this.cmbWHName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbWHName.FormattingEnabled = true;
            this.cmbWHName.Location = new System.Drawing.Point(482, 33);
            this.cmbWHName.Name = "cmbWHName";
            this.cmbWHName.Size = new System.Drawing.Size(167, 22);
            this.cmbWHName.TabIndex = 7;
            this.cmbWHName.Visible = false;
            this.cmbWHName.SelectedIndexChanged += new System.EventHandler(this.cmbWHName_SelectedIndexChanged);
            // 
            // lblWHName
            // 
            this.lblWHName.AutoSize = true;
            this.lblWHName.Location = new System.Drawing.Point(383, 36);
            this.lblWHName.Name = "lblWHName";
            this.lblWHName.Size = new System.Drawing.Size(82, 14);
            this.lblWHName.TabIndex = 6;
            this.lblWHName.Text = "WH Name. :";
            this.lblWHName.Visible = false;
            // 
            // cmbAgency
            // 
            this.cmbAgency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAgency.FormattingEnabled = true;
            this.cmbAgency.Items.AddRange(new object[] {
            "Postpaid Box- 50",
            "Prepaid  Box- 100"});
            this.cmbAgency.Location = new System.Drawing.Point(145, 33);
            this.cmbAgency.Name = "cmbAgency";
            this.cmbAgency.Size = new System.Drawing.Size(170, 22);
            this.cmbAgency.TabIndex = 1;
            this.cmbAgency.SelectedIndexChanged += new System.EventHandler(this.cmbAgency_SelectedIndexChanged);
            // 
            // txtCartonNo
            // 
            this.txtCartonNo.Location = new System.Drawing.Point(145, 77);
            this.txtCartonNo.MaxLength = 2000;
            this.txtCartonNo.Multiline = true;
            this.txtCartonNo.Name = "txtCartonNo";
            this.txtCartonNo.Size = new System.Drawing.Size(504, 58);
            this.txtCartonNo.TabIndex = 3;
            this.txtCartonNo.TextChanged += new System.EventHandler(this.txtCartonNo_TextChanged);
            this.txtCartonNo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCartonNoFrom_KeyPress);
            // 
            // btnGenerateBarCode
            // 
            this.btnGenerateBarCode.Location = new System.Drawing.Point(703, 91);
            this.btnGenerateBarCode.Name = "btnGenerateBarCode";
            this.btnGenerateBarCode.Size = new System.Drawing.Size(116, 32);
            this.btnGenerateBarCode.TabIndex = 4;
            this.btnGenerateBarCode.Text = "&Show";
            this.btnGenerateBarCode.UseVisualStyleBackColor = true;
            this.btnGenerateBarCode.Click += new System.EventHandler(this.btnsave_Click);
            // 
            // lblAgency
            // 
            this.lblAgency.AutoSize = true;
            this.lblAgency.Location = new System.Drawing.Point(60, 37);
            this.lblAgency.Name = "lblAgency";
            this.lblAgency.Size = new System.Drawing.Size(69, 14);
            this.lblAgency.TabIndex = 0;
            this.lblAgency.Text = "Agency* :";
            // 
            // lblCartonNoFrom
            // 
            this.lblCartonNoFrom.AutoSize = true;
            this.lblCartonNoFrom.Location = new System.Drawing.Point(37, 91);
            this.lblCartonNoFrom.Name = "lblCartonNoFrom";
            this.lblCartonNoFrom.Size = new System.Drawing.Size(92, 14);
            this.lblCartonNoFrom.TabIndex = 2;
            this.lblCartonNoFrom.Text = "Carton No * :";
            // 
            // reportViewer1
            // 
            this.reportViewer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.reportViewer1.Location = new System.Drawing.Point(15, 235);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(1246, 320);
            this.reportViewer1.TabIndex = 1;
            this.reportViewer1.Print += new Microsoft.Reporting.WinForms.ReportPrintEventHandler(this.reportViewer1_Print);
            this.reportViewer1.PrintingBegin += new Microsoft.Reporting.WinForms.ReportPrintEventHandler(this.reportViewer1_PrintingBegin);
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
            this.tsToolBox.Size = new System.Drawing.Size(1279, 25);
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
            this.toolStripLabel1.Size = new System.Drawing.Size(143, 22);
            this.toolStripLabel1.Text = "Inward Barcode Printing";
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
            // ucInwardBarcodePrinting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.reportViewer1);
            this.Controls.Add(this.tsToolBox);
            this.Name = "ucInwardBarcodePrinting";
            this.Size = new System.Drawing.Size(1279, 562);
            this.Load += new System.EventHandler(this.ucInwardBarcodePrinting_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.tsToolBox.ResumeLayout(false);
            this.tsToolBox.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.ToolStrip tsToolBox;
        private System.Windows.Forms.ToolStripButton tClose;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.ToolStripButton tsbtnGetimage;
        private System.Windows.Forms.ToolStripLabel toolStripLabel2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox cmbAgency;
        private System.Windows.Forms.TextBox txtCartonNo;
        private System.Windows.Forms.Button btnGenerateBarCode;
        private System.Windows.Forms.Label lblAgency;
        private System.Windows.Forms.Label lblCartonNoFrom;
        private System.Windows.Forms.ComboBox cmbWHName;
        private System.Windows.Forms.Label lblWHName;
        private System.Windows.Forms.ComboBox cmbBoxCategory;
        private System.Windows.Forms.Label lblBoxCategory;
    }
}
