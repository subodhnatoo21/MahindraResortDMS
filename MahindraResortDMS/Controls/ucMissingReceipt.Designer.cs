namespace MahindraResortDMS.UI.Controls
{
    partial class ucMissingReceipt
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucMissingReceipt));
            this.tsToolBox = new System.Windows.Forms.ToolStrip();
            this.tClose = new System.Windows.Forms.ToolStripButton();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.pnlmain = new System.Windows.Forms.Panel();
            this.lbl_CAFStatusId = new System.Windows.Forms.Label();
            this.lbl_InwardId = new System.Windows.Forms.Label();
            this.pnlDetails = new System.Windows.Forms.Panel();
            this.pnlData = new System.Windows.Forms.Panel();
            this.chkMobileEditable = new System.Windows.Forms.CheckBox();
            this.cmbAgency = new System.Windows.Forms.ComboBox();
            this.lblAgencyName = new System.Windows.Forms.Label();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.txtMobileNo = new KaireeSystemsNumberTextBox.NumberTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtFormNo = new KaireeSystemsNumberTextBox.NumberTextBox();
            this.txtCartonNo = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtFolderNo = new KaireeSystemsNumberTextBox.NumberTextBox();
            this.txtCustomerName = new System.Windows.Forms.TextBox();
            this.lblCartonNo = new System.Windows.Forms.Label();
            this.pnlCafBarcode = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.txtCafBarcode = new System.Windows.Forms.TextBox();
            this.lblSpokeFolderNo = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tsToolBox.SuspendLayout();
            this.pnlmain.SuspendLayout();
            this.pnlDetails.SuspendLayout();
            this.pnlData.SuspendLayout();
            this.pnlCafBarcode.SuspendLayout();
            this.groupBox2.SuspendLayout();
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
            this.tsToolBox.Size = new System.Drawing.Size(1091, 25);
            this.tsToolBox.TabIndex = 0;
            this.tsToolBox.Text = "toolStrip1";
            // 
            // tClose
            // 
            this.tClose.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tClose.AutoSize = false;
            this.tClose.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tClose.Image = global::MahindraResortDMS.UI.Properties.Resources.Close;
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
            this.toolStripLabel1.Size = new System.Drawing.Size(127, 22);
            this.toolStripLabel1.Text = "Missing Form Receipt";
            // 
            // pnlmain
            // 
            this.pnlmain.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pnlmain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlmain.Controls.Add(this.lbl_CAFStatusId);
            this.pnlmain.Controls.Add(this.lbl_InwardId);
            this.pnlmain.Controls.Add(this.pnlDetails);
            this.pnlmain.Controls.Add(this.groupBox2);
            this.pnlmain.Location = new System.Drawing.Point(32, 57);
            this.pnlmain.Name = "pnlmain";
            this.pnlmain.Size = new System.Drawing.Size(1035, 280);
            this.pnlmain.TabIndex = 0;
            // 
            // lbl_CAFStatusId
            // 
            this.lbl_CAFStatusId.AutoSize = true;
            this.lbl_CAFStatusId.Location = new System.Drawing.Point(94, 240);
            this.lbl_CAFStatusId.Name = "lbl_CAFStatusId";
            this.lbl_CAFStatusId.Size = new System.Drawing.Size(35, 13);
            this.lbl_CAFStatusId.TabIndex = 4;
            this.lbl_CAFStatusId.Text = "label1";
            this.lbl_CAFStatusId.Visible = false;
            // 
            // lbl_InwardId
            // 
            this.lbl_InwardId.AutoSize = true;
            this.lbl_InwardId.Location = new System.Drawing.Point(27, 240);
            this.lbl_InwardId.Name = "lbl_InwardId";
            this.lbl_InwardId.Size = new System.Drawing.Size(35, 13);
            this.lbl_InwardId.TabIndex = 3;
            this.lbl_InwardId.Text = "label1";
            this.lbl_InwardId.Visible = false;
            // 
            // pnlDetails
            // 
            this.pnlDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDetails.Controls.Add(this.pnlData);
            this.pnlDetails.Controls.Add(this.pnlCafBarcode);
            this.pnlDetails.Location = new System.Drawing.Point(14, 3);
            this.pnlDetails.Name = "pnlDetails";
            this.pnlDetails.Size = new System.Drawing.Size(1006, 206);
            this.pnlDetails.TabIndex = 10;
            // 
            // pnlData
            // 
            this.pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlData.Controls.Add(this.chkMobileEditable);
            this.pnlData.Controls.Add(this.cmbAgency);
            this.pnlData.Controls.Add(this.lblAgencyName);
            this.pnlData.Controls.Add(this.lblCustomerName);
            this.pnlData.Controls.Add(this.txtMobileNo);
            this.pnlData.Controls.Add(this.label4);
            this.pnlData.Controls.Add(this.label3);
            this.pnlData.Controls.Add(this.txtFormNo);
            this.pnlData.Controls.Add(this.txtCartonNo);
            this.pnlData.Controls.Add(this.label2);
            this.pnlData.Controls.Add(this.txtFolderNo);
            this.pnlData.Controls.Add(this.txtCustomerName);
            this.pnlData.Controls.Add(this.lblCartonNo);
            this.pnlData.Location = new System.Drawing.Point(14, 78);
            this.pnlData.Name = "pnlData";
            this.pnlData.Size = new System.Drawing.Size(977, 116);
            this.pnlData.TabIndex = 1;
            // 
            // chkMobileEditable
            // 
            this.chkMobileEditable.AutoSize = true;
            this.chkMobileEditable.Location = new System.Drawing.Point(6, 18);
            this.chkMobileEditable.Name = "chkMobileEditable";
            this.chkMobileEditable.Size = new System.Drawing.Size(15, 14);
            this.chkMobileEditable.TabIndex = 8;
            this.chkMobileEditable.UseVisualStyleBackColor = true;
            this.chkMobileEditable.CheckedChanged += new System.EventHandler(this.chkMobileEditable_CheckedChanged);
            // 
            // cmbAgency
            // 
            this.cmbAgency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAgency.Enabled = false;
            this.cmbAgency.FormattingEnabled = true;
            this.cmbAgency.Location = new System.Drawing.Point(448, 15);
            this.cmbAgency.Name = "cmbAgency";
            this.cmbAgency.Size = new System.Drawing.Size(163, 21);
            this.cmbAgency.TabIndex = 7;
            // 
            // lblAgencyName
            // 
            this.lblAgencyName.AutoSize = true;
            this.lblAgencyName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAgencyName.Location = new System.Drawing.Point(325, 18);
            this.lblAgencyName.Name = "lblAgencyName";
            this.lblAgencyName.Size = new System.Drawing.Size(100, 16);
            this.lblAgencyName.TabIndex = 6;
            this.lblAgencyName.Text = "Agency Name :";
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerName.Location = new System.Drawing.Point(643, 71);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(111, 16);
            this.lblCustomerName.TabIndex = 2;
            this.lblCustomerName.Text = "Customer Name :";
            // 
            // txtMobileNo
            // 
            this.txtMobileNo.AllowDecimal = false;
            this.txtMobileNo.AllowMinusSign = false;
            this.txtMobileNo.BackColor = System.Drawing.SystemColors.Info;
            this.txtMobileNo.DecimalPlaces = 0;
            this.txtMobileNo.Enabled = false;
            this.txtMobileNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMobileNo.Location = new System.Drawing.Point(131, 15);
            this.txtMobileNo.MaxLength = 10;
            this.txtMobileNo.Name = "txtMobileNo";
            this.txtMobileNo.Size = new System.Drawing.Size(163, 20);
            this.txtMobileNo.TabIndex = 1;
            this.txtMobileNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtMobileNo.TextChanged += new System.EventHandler(this.txtMobileNo_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(31, 18);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(79, 16);
            this.label4.TabIndex = 0;
            this.label4.Text = "Mobile No. :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(359, 69);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(66, 16);
            this.label3.TabIndex = 4;
            this.label3.Text = "Form No.:";
            // 
            // txtFormNo
            // 
            this.txtFormNo.AllowDecimal = false;
            this.txtFormNo.AllowMinusSign = false;
            this.txtFormNo.BackColor = System.Drawing.SystemColors.Info;
            this.txtFormNo.DecimalPlaces = 0;
            this.txtFormNo.Enabled = false;
            this.txtFormNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFormNo.Location = new System.Drawing.Point(448, 66);
            this.txtFormNo.Name = "txtFormNo";
            this.txtFormNo.Size = new System.Drawing.Size(163, 20);
            this.txtFormNo.TabIndex = 5;
            this.txtFormNo.TabStop = false;
            this.txtFormNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtCartonNo
            // 
            this.txtCartonNo.Enabled = false;
            this.txtCartonNo.Location = new System.Drawing.Point(779, 18);
            this.txtCartonNo.Name = "txtCartonNo";
            this.txtCartonNo.ReadOnly = true;
            this.txtCartonNo.Size = new System.Drawing.Size(163, 20);
            this.txtCartonNo.TabIndex = 1;
            this.txtCartonNo.TabStop = false;
            this.txtCartonNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(36, 69);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Folder No.:";
            // 
            // txtFolderNo
            // 
            this.txtFolderNo.AllowDecimal = false;
            this.txtFolderNo.AllowMinusSign = false;
            this.txtFolderNo.BackColor = System.Drawing.SystemColors.Info;
            this.txtFolderNo.DecimalPlaces = 0;
            this.txtFolderNo.Enabled = false;
            this.txtFolderNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFolderNo.Location = new System.Drawing.Point(131, 66);
            this.txtFolderNo.Name = "txtFolderNo";
            this.txtFolderNo.ReadOnly = true;
            this.txtFolderNo.Size = new System.Drawing.Size(163, 20);
            this.txtFolderNo.TabIndex = 3;
            this.txtFolderNo.TabStop = false;
            this.txtFolderNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.Enabled = false;
            this.txtCustomerName.Location = new System.Drawing.Point(779, 68);
            this.txtCustomerName.MaxLength = 12;
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.ReadOnly = true;
            this.txtCustomerName.Size = new System.Drawing.Size(163, 20);
            this.txtCustomerName.TabIndex = 3;
            this.txtCustomerName.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblCartonNo
            // 
            this.lblCartonNo.AutoSize = true;
            this.lblCartonNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCartonNo.Location = new System.Drawing.Point(680, 21);
            this.lblCartonNo.Name = "lblCartonNo";
            this.lblCartonNo.Size = new System.Drawing.Size(74, 16);
            this.lblCartonNo.TabIndex = 0;
            this.lblCartonNo.Text = "Carton No.:";
            // 
            // pnlCafBarcode
            // 
            this.pnlCafBarcode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCafBarcode.Controls.Add(this.label1);
            this.pnlCafBarcode.Controls.Add(this.txtCafBarcode);
            this.pnlCafBarcode.Controls.Add(this.lblSpokeFolderNo);
            this.pnlCafBarcode.Location = new System.Drawing.Point(14, 10);
            this.pnlCafBarcode.Name = "pnlCafBarcode";
            this.pnlCafBarcode.Size = new System.Drawing.Size(977, 57);
            this.pnlCafBarcode.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(589, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 17);
            this.label1.TabIndex = 5;
            this.label1.Text = "(Press Enter Key)";
            // 
            // txtCafBarcode
            // 
            this.txtCafBarcode.Location = new System.Drawing.Point(390, 16);
            this.txtCafBarcode.MaxLength = 12;
            this.txtCafBarcode.Name = "txtCafBarcode";
            this.txtCafBarcode.Size = new System.Drawing.Size(184, 20);
            this.txtCafBarcode.TabIndex = 4;
            this.txtCafBarcode.TextChanged += new System.EventHandler(this.txtOldBarcode_TextChanged);
            this.txtCafBarcode.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtOldBarcode_KeyPress);
            this.txtCafBarcode.Leave += new System.EventHandler(this.txtCafBarcode_Leave);
            // 
            // lblSpokeFolderNo
            // 
            this.lblSpokeFolderNo.AutoSize = true;
            this.lblSpokeFolderNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSpokeFolderNo.Location = new System.Drawing.Point(265, 17);
            this.lblSpokeFolderNo.Name = "lblSpokeFolderNo";
            this.lblSpokeFolderNo.Size = new System.Drawing.Size(104, 17);
            this.lblSpokeFolderNo.TabIndex = 0;
            this.lblSpokeFolderNo.Text = "CAF Barcode :*";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnExit);
            this.groupBox2.Controls.Add(this.btnSave);
            this.groupBox2.Controls.Add(this.btnReset);
            this.groupBox2.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(183, 218);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(659, 45);
            this.groupBox2.TabIndex = 11;
            this.groupBox2.TabStop = false;
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(390, 14);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(85, 23);
            this.btnExit.TabIndex = 2;
            this.btnExit.Text = "E&xit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(184, 14);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(85, 23);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "&Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(287, 14);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(85, 23);
            this.btnReset.TabIndex = 1;
            this.btnReset.Text = "&Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(479, 35);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(143, 17);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "Missing Form Receipt";
            // 
            // ucMissingReceipt
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlmain);
            this.Controls.Add(this.tsToolBox);
            this.Name = "ucMissingReceipt";
            this.Size = new System.Drawing.Size(1091, 348);
            this.Load += new System.EventHandler(this.ucMissingReceipt_Load);
            this.tsToolBox.ResumeLayout(false);
            this.tsToolBox.PerformLayout();
            this.pnlmain.ResumeLayout(false);
            this.pnlmain.PerformLayout();
            this.pnlDetails.ResumeLayout(false);
            this.pnlData.ResumeLayout(false);
            this.pnlData.PerformLayout();
            this.pnlCafBarcode.ResumeLayout(false);
            this.pnlCafBarcode.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip tsToolBox;
        private System.Windows.Forms.ToolStripButton tClose;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.Panel pnlmain;
        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.Panel pnlCafBarcode;
        private System.Windows.Forms.Label lblSpokeFolderNo;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Panel pnlDetails;
        private KaireeSystemsNumberTextBox.NumberTextBox txtMobileNo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel pnlData;
        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtCafBarcode;
        private System.Windows.Forms.TextBox txtCartonNo;
        private System.Windows.Forms.Label label3;
        private KaireeSystemsNumberTextBox.NumberTextBox txtFormNo;
        private System.Windows.Forms.Label label2;
        private KaireeSystemsNumberTextBox.NumberTextBox txtFolderNo;
        private System.Windows.Forms.Label lblCartonNo;
        private System.Windows.Forms.Label lblAgencyName;
        private System.Windows.Forms.ComboBox cmbAgency;
        private System.Windows.Forms.Label lbl_InwardId;
        private System.Windows.Forms.Label lbl_CAFStatusId;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox chkMobileEditable;
    }
}
