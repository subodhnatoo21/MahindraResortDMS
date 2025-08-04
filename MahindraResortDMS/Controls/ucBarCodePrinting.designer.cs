namespace MPWarehouseChurn.UI.Controls
{
    partial class ucBarCodePrinting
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucBarCodePrinting));
            this.tsToolBox = new System.Windows.Forms.ToolStrip();
            this.tClose = new System.Windows.Forms.ToolStripButton();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.Inputepanel = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cmbAgency = new System.Windows.Forms.ComboBox();
            this.txtCartonNo = new System.Windows.Forms.TextBox();
            this.btnGenerateBarCode = new System.Windows.Forms.Button();
            this.lblAgency = new System.Windows.Forms.Label();
            this.lblCartonNo = new System.Windows.Forms.Label();
            this.pnlContaint = new System.Windows.Forms.Panel();
//            this.crViewer = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.tsToolBox.SuspendLayout();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.Inputepanel.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tsToolBox
            // 
            this.tsToolBox.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("tsToolBox.BackgroundImage")));
            this.tsToolBox.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tsToolBox.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tClose,
            this.toolStripLabel1});
            this.tsToolBox.Location = new System.Drawing.Point(0, 0);
            this.tsToolBox.Name = "tsToolBox";
            this.tsToolBox.Size = new System.Drawing.Size(1000, 25);
            this.tsToolBox.TabIndex = 71;
            this.tsToolBox.Text = "toolStrip1";
            // 
            // tClose
            // 
            this.tClose.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tClose.AutoSize = false;
            this.tClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.tClose.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tClose.Image = global::MPWarehouseChurn.UI.Properties.Resources.Close;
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
            this.toolStripLabel1.Size = new System.Drawing.Size(100, 22);
            this.toolStripLabel1.Text = "Barcode Printing";
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 25);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.Inputepanel);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.pnlContaint);
            this.splitContainer1.Size = new System.Drawing.Size(1000, 725);
            this.splitContainer1.SplitterDistance = 133;
            this.splitContainer1.TabIndex = 72;
            // 
            // Inputepanel
            // 
            this.Inputepanel.Controls.Add(this.groupBox1);
            this.Inputepanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Inputepanel.Location = new System.Drawing.Point(0, 0);
            this.Inputepanel.Name = "Inputepanel";
            this.Inputepanel.Size = new System.Drawing.Size(1000, 133);
            this.Inputepanel.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.groupBox1.Controls.Add(this.cmbAgency);
            this.groupBox1.Controls.Add(this.txtCartonNo);
            this.groupBox1.Controls.Add(this.btnGenerateBarCode);
            this.groupBox1.Controls.Add(this.lblAgency);
            this.groupBox1.Controls.Add(this.lblCartonNo);
            this.groupBox1.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(96, 9);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(881, 102);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Info";
            // 
            // cmbAgency
            // 
            this.cmbAgency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAgency.FormattingEnabled = true;
            this.cmbAgency.Items.AddRange(new object[] {
            "Postpaid Box- 50",
            "Prepaid  Box- 100"});
            this.cmbAgency.Location = new System.Drawing.Point(261, 29);
            this.cmbAgency.Name = "cmbAgency";
            this.cmbAgency.Size = new System.Drawing.Size(170, 22);
            this.cmbAgency.TabIndex = 6;
            this.cmbAgency.Visible = false;
            // 
            // txtCartonNo
            // 
            this.txtCartonNo.Location = new System.Drawing.Point(565, 30);
            this.txtCartonNo.MaxLength = 7;
            this.txtCartonNo.Multiline = true;
            this.txtCartonNo.Name = "txtCartonNo";
            this.txtCartonNo.Size = new System.Drawing.Size(162, 21);
            this.txtCartonNo.TabIndex = 2;
            this.txtCartonNo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtBoxNoFrom_KeyPress);
            // 
            // btnGenerateBarCode
            // 
            this.btnGenerateBarCode.Location = new System.Drawing.Point(308, 64);
            this.btnGenerateBarCode.Name = "btnGenerateBarCode";
            this.btnGenerateBarCode.Size = new System.Drawing.Size(257, 32);
            this.btnGenerateBarCode.TabIndex = 7;
            this.btnGenerateBarCode.Text = "&Generate Barcodes";
            this.btnGenerateBarCode.UseVisualStyleBackColor = true;
            this.btnGenerateBarCode.Click += new System.EventHandler(this.btnGenerateBarCode_Click);
            // 
            // lblAgency
            // 
            this.lblAgency.AutoSize = true;
            this.lblAgency.Location = new System.Drawing.Point(153, 33);
            this.lblAgency.Name = "lblAgency";
            this.lblAgency.Size = new System.Drawing.Size(69, 14);
            this.lblAgency.TabIndex = 5;
            this.lblAgency.Text = "Agency* :";
            this.lblAgency.Visible = false;
            // 
            // lblCartonNo
            // 
            this.lblCartonNo.AutoSize = true;
            this.lblCartonNo.Location = new System.Drawing.Point(467, 33);
            this.lblCartonNo.Name = "lblCartonNo";
            this.lblCartonNo.Size = new System.Drawing.Size(88, 14);
            this.lblCartonNo.TabIndex = 1;
            this.lblCartonNo.Text = "Carton No* :";
            // 
            // pnlContaint
            // 
            //this.pnlContaint.Controls.Add(this.crViewer);
            this.pnlContaint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContaint.Location = new System.Drawing.Point(0, 0);
            this.pnlContaint.Name = "pnlContaint";
            this.pnlContaint.Size = new System.Drawing.Size(1000, 588);
            this.pnlContaint.TabIndex = 0;
            // 
            //// crViewer
            //// 
            //this.crViewer.ActiveViewIndex = -1;
            //this.crViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            //this.crViewer.Cursor = System.Windows.Forms.Cursors.Default;
            //this.crViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            //this.crViewer.Location = new System.Drawing.Point(0, 0);
            //this.crViewer.Name = "crViewer";
            //this.crViewer.SelectionFormula = "";
            //this.crViewer.ShowTextSearchButton = false;
            //this.crViewer.Size = new System.Drawing.Size(1000, 588);
            //this.crViewer.TabIndex = 0;
            //this.crViewer.ViewTimeSelectionFormula = "";
            // 
            // ucBarCodePrinting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.tsToolBox);
            this.Name = "ucBarCodePrinting";
            this.Size = new System.Drawing.Size(1000, 750);
            this.Load += new System.EventHandler(this.ucBarCodePrinting_Load);
            this.tsToolBox.ResumeLayout(false);
            this.tsToolBox.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.ResumeLayout(false);
            this.Inputepanel.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip tsToolBox;
        private System.Windows.Forms.ToolStripButton tClose;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Panel Inputepanel;
        private System.Windows.Forms.Panel pnlContaint;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cmbAgency;
        private System.Windows.Forms.TextBox txtCartonNo;
        private System.Windows.Forms.Button btnGenerateBarCode;
        private System.Windows.Forms.Label lblAgency;
        private System.Windows.Forms.Label lblCartonNo;
      //  private CrystalDecisions.Windows.Forms.CrystalReportViewer crViewer;
    }
}
