namespace MahindraResortDMS.UI.Controls
{
    partial class ucReceipt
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucReceipt));
            this.tsToolBox = new System.Windows.Forms.ToolStrip();
            this.tClose = new System.Windows.Forms.ToolStripButton();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.pnlmain = new System.Windows.Forms.Panel();
            this.lbl_CAFStatusId = new System.Windows.Forms.Label();
            this.lbl_DumpId = new System.Windows.Forms.Label();
            this.pnlDetails = new System.Windows.Forms.Panel();
            this.pnlData = new System.Windows.Forms.Panel();
            this.gbAudit = new System.Windows.Forms.GroupBox();
            this.clbRejectReasons = new System.Windows.Forms.CheckedListBox();
            this.rbtnAccept = new System.Windows.Forms.RadioButton();
            this.rbtnReject = new System.Windows.Forms.RadioButton();
            this.label5 = new System.Windows.Forms.Label();
            this.txtCAFBarcodeUser = new KaireeSystemsNumberTextBox.NumberTextBox();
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
            this.lblProductivityCount = new System.Windows.Forms.Label();
            this.lblProductivity = new System.Windows.Forms.Label();
            this.lblWHFormNo = new System.Windows.Forms.Label();
            this.lblWHFolderNo = new System.Windows.Forms.Label();
            this.lblReceiptDoneCount = new System.Windows.Forms.Label();
            this.lblReceiptDone = new System.Windows.Forms.Label();
            this.cmbActiveCartons = new System.Windows.Forms.ComboBox();
            this.txtWHCartonNo = new KaireeSystemsNumberTextBox.NumberTextBox();
            this.lblFrm = new System.Windows.Forms.Label();
            this.lblFolder = new System.Windows.Forms.Label();
            this.lblCarton = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtCafBarcode = new System.Windows.Forms.TextBox();
            this.lblSpokeFolderNo = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lblDisplayCAFStatus = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.timerUnlockConfirmation = new System.Windows.Forms.Timer(this.components);
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.tsToolBox.SuspendLayout();
            this.pnlmain.SuspendLayout();
            this.pnlDetails.SuspendLayout();
            this.pnlData.SuspendLayout();
            this.gbAudit.SuspendLayout();
            this.pnlCafBarcode.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tsToolBox
            // 
            this.tsToolBox.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("tsToolBox.BackgroundImage")));
            this.tsToolBox.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tsToolBox.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.tsToolBox.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tClose,
            this.toolStripLabel1});
            this.tsToolBox.Location = new System.Drawing.Point(0, 0);
            this.tsToolBox.Name = "tsToolBox";
            this.tsToolBox.Padding = new System.Windows.Forms.Padding(0, 0, 2, 0);
            this.tsToolBox.Size = new System.Drawing.Size(1098, 25);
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
            this.toolStripLabel1.Size = new System.Drawing.Size(117, 22);
            this.toolStripLabel1.Text = "Warehouse Receipt";
            // 
            // pnlmain
            // 
            this.pnlmain.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pnlmain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlmain.Controls.Add(this.lbl_CAFStatusId);
            this.pnlmain.Controls.Add(this.lbl_DumpId);
            this.pnlmain.Controls.Add(this.pnlDetails);
            this.pnlmain.Controls.Add(this.groupBox2);
            this.pnlmain.Location = new System.Drawing.Point(28, 57);
            this.pnlmain.Name = "pnlmain";
            this.pnlmain.Size = new System.Drawing.Size(1043, 375);
            this.pnlmain.TabIndex = 0;
            // 
            // lbl_CAFStatusId
            // 
            this.lbl_CAFStatusId.AutoSize = true;
            this.lbl_CAFStatusId.Location = new System.Drawing.Point(93, 344);
            this.lbl_CAFStatusId.Name = "lbl_CAFStatusId";
            this.lbl_CAFStatusId.Size = new System.Drawing.Size(35, 13);
            this.lbl_CAFStatusId.TabIndex = 4;
            this.lbl_CAFStatusId.Text = "label1";
            this.lbl_CAFStatusId.Visible = false;
            // 
            // lbl_DumpId
            // 
            this.lbl_DumpId.AutoSize = true;
            this.lbl_DumpId.Location = new System.Drawing.Point(26, 344);
            this.lbl_DumpId.Name = "lbl_DumpId";
            this.lbl_DumpId.Size = new System.Drawing.Size(35, 13);
            this.lbl_DumpId.TabIndex = 3;
            this.lbl_DumpId.Text = "label1";
            this.lbl_DumpId.Visible = false;
            // 
            // pnlDetails
            // 
            this.pnlDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDetails.Controls.Add(this.pnlData);
            this.pnlDetails.Controls.Add(this.pnlCafBarcode);
            this.pnlDetails.Location = new System.Drawing.Point(19, 3);
            this.pnlDetails.Name = "pnlDetails";
            this.pnlDetails.Size = new System.Drawing.Size(1003, 320);
            this.pnlDetails.TabIndex = 10;
            // 
            // pnlData
            // 
            this.pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlData.Controls.Add(this.gbAudit);
            this.pnlData.Controls.Add(this.label5);
            this.pnlData.Controls.Add(this.txtCAFBarcodeUser);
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
            this.pnlData.Location = new System.Drawing.Point(12, 182);
            this.pnlData.Name = "pnlData";
            this.pnlData.Size = new System.Drawing.Size(977, 133);
            this.pnlData.TabIndex = 1;
            // 
            // gbAudit
            // 
            this.gbAudit.Controls.Add(this.clbRejectReasons);
            this.gbAudit.Controls.Add(this.rbtnAccept);
            this.gbAudit.Controls.Add(this.rbtnReject);
            this.gbAudit.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbAudit.Location = new System.Drawing.Point(321, 62);
            this.gbAudit.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.gbAudit.Name = "gbAudit";
            this.gbAudit.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.gbAudit.Size = new System.Drawing.Size(651, 66);
            this.gbAudit.TabIndex = 13;
            this.gbAudit.TabStop = false;
            this.gbAudit.Visible = false;
            // 
            // clbRejectReasons
            // 
            this.clbRejectReasons.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clbRejectReasons.FormattingEnabled = true;
            this.clbRejectReasons.Location = new System.Drawing.Point(275, 10);
            this.clbRejectReasons.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.clbRejectReasons.Name = "clbRejectReasons";
            this.clbRejectReasons.Size = new System.Drawing.Size(364, 46);
            this.clbRejectReasons.TabIndex = 13;
            this.clbRejectReasons.Visible = false;
            // 
            // rbtnAccept
            // 
            this.rbtnAccept.AutoSize = true;
            this.rbtnAccept.Checked = true;
            this.rbtnAccept.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnAccept.Location = new System.Drawing.Point(15, 16);
            this.rbtnAccept.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.rbtnAccept.Name = "rbtnAccept";
            this.rbtnAccept.Size = new System.Drawing.Size(87, 28);
            this.rbtnAccept.TabIndex = 11;
            this.rbtnAccept.TabStop = true;
            this.rbtnAccept.Text = "Accept";
            this.rbtnAccept.UseVisualStyleBackColor = true;
            this.rbtnAccept.CheckedChanged += new System.EventHandler(this.rbtnAccept_CheckedChanged);
            // 
            // rbtnReject
            // 
            this.rbtnReject.AutoSize = true;
            this.rbtnReject.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnReject.Location = new System.Drawing.Point(156, 16);
            this.rbtnReject.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.rbtnReject.Name = "rbtnReject";
            this.rbtnReject.Size = new System.Drawing.Size(81, 28);
            this.rbtnReject.TabIndex = 12;
            this.rbtnReject.Text = "Reject";
            this.rbtnReject.UseVisualStyleBackColor = true;
            this.rbtnReject.CheckedChanged += new System.EventHandler(this.rbtnReject_CheckedChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(4, 68);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(134, 24);
            this.label5.TabIndex = 9;
            this.label5.Text = "CAF Barcode.:";
            // 
            // txtCAFBarcodeUser
            // 
            this.txtCAFBarcodeUser.AllowDecimal = false;
            this.txtCAFBarcodeUser.AllowMinusSign = false;
            this.txtCAFBarcodeUser.BackColor = System.Drawing.SystemColors.Info;
            this.txtCAFBarcodeUser.DecimalPlaces = 0;
            this.txtCAFBarcodeUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCAFBarcodeUser.Location = new System.Drawing.Point(147, 66);
            this.txtCAFBarcodeUser.MaxLength = 9;
            this.txtCAFBarcodeUser.Multiline = true;
            this.txtCAFBarcodeUser.Name = "txtCAFBarcodeUser";
            this.txtCAFBarcodeUser.Size = new System.Drawing.Size(164, 22);
            this.txtCAFBarcodeUser.TabIndex = 10;
            this.txtCAFBarcodeUser.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // chkMobileEditable
            // 
            this.chkMobileEditable.AutoSize = true;
            this.chkMobileEditable.Location = new System.Drawing.Point(6, 14);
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
            this.cmbAgency.Location = new System.Drawing.Point(469, 14);
            this.cmbAgency.Name = "cmbAgency";
            this.cmbAgency.Size = new System.Drawing.Size(164, 21);
            this.cmbAgency.TabIndex = 7;
            // 
            // lblAgencyName
            // 
            this.lblAgencyName.AutoSize = true;
            this.lblAgencyName.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAgencyName.Location = new System.Drawing.Point(316, 14);
            this.lblAgencyName.Name = "lblAgencyName";
            this.lblAgencyName.Size = new System.Drawing.Size(141, 24);
            this.lblAgencyName.TabIndex = 6;
            this.lblAgencyName.Text = "Agency Name :";
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerName.Location = new System.Drawing.Point(635, 35);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(157, 24);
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
            this.txtMobileNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMobileNo.Location = new System.Drawing.Point(147, 13);
            this.txtMobileNo.MaxLength = 10;
            this.txtMobileNo.Multiline = true;
            this.txtMobileNo.Name = "txtMobileNo";
            this.txtMobileNo.Size = new System.Drawing.Size(164, 23);
            this.txtMobileNo.TabIndex = 1;
            this.txtMobileNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtMobileNo.TextChanged += new System.EventHandler(this.txtMobileNo_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(26, 11);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(112, 24);
            this.label4.TabIndex = 0;
            this.label4.Text = "Mobile No. :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(362, 39);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 24);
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
            this.txtFormNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFormNo.Location = new System.Drawing.Point(469, 38);
            this.txtFormNo.Multiline = true;
            this.txtFormNo.Name = "txtFormNo";
            this.txtFormNo.Size = new System.Drawing.Size(164, 22);
            this.txtFormNo.TabIndex = 5;
            this.txtFormNo.TabStop = false;
            this.txtFormNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtCartonNo
            // 
            this.txtCartonNo.Enabled = false;
            this.txtCartonNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCartonNo.Location = new System.Drawing.Point(797, 12);
            this.txtCartonNo.Multiline = true;
            this.txtCartonNo.Name = "txtCartonNo";
            this.txtCartonNo.ReadOnly = true;
            this.txtCartonNo.Size = new System.Drawing.Size(164, 22);
            this.txtCartonNo.TabIndex = 1;
            this.txtCartonNo.TabStop = false;
            this.txtCartonNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(33, 40);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(105, 24);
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
            this.txtFolderNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFolderNo.Location = new System.Drawing.Point(147, 39);
            this.txtFolderNo.Multiline = true;
            this.txtFolderNo.Name = "txtFolderNo";
            this.txtFolderNo.ReadOnly = true;
            this.txtFolderNo.Size = new System.Drawing.Size(164, 22);
            this.txtFolderNo.TabIndex = 3;
            this.txtFolderNo.TabStop = false;
            this.txtFolderNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.Enabled = false;
            this.txtCustomerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerName.Location = new System.Drawing.Point(797, 37);
            this.txtCustomerName.MaxLength = 12;
            this.txtCustomerName.Multiline = true;
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.ReadOnly = true;
            this.txtCustomerName.Size = new System.Drawing.Size(164, 22);
            this.txtCustomerName.TabIndex = 3;
            this.txtCustomerName.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblCartonNo
            // 
            this.lblCartonNo.AutoSize = true;
            this.lblCartonNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCartonNo.Location = new System.Drawing.Point(687, 10);
            this.lblCartonNo.Name = "lblCartonNo";
            this.lblCartonNo.Size = new System.Drawing.Size(105, 24);
            this.lblCartonNo.TabIndex = 0;
            this.lblCartonNo.Text = "Carton No.:";
            // 
            // pnlCafBarcode
            // 
            this.pnlCafBarcode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCafBarcode.Controls.Add(this.lblProductivityCount);
            this.pnlCafBarcode.Controls.Add(this.lblProductivity);
            this.pnlCafBarcode.Controls.Add(this.lblWHFormNo);
            this.pnlCafBarcode.Controls.Add(this.lblWHFolderNo);
            this.pnlCafBarcode.Controls.Add(this.lblReceiptDoneCount);
            this.pnlCafBarcode.Controls.Add(this.lblReceiptDone);
            this.pnlCafBarcode.Controls.Add(this.cmbActiveCartons);
            this.pnlCafBarcode.Controls.Add(this.txtWHCartonNo);
            this.pnlCafBarcode.Controls.Add(this.lblFrm);
            this.pnlCafBarcode.Controls.Add(this.lblFolder);
            this.pnlCafBarcode.Controls.Add(this.lblCarton);
            this.pnlCafBarcode.Controls.Add(this.label1);
            this.pnlCafBarcode.Controls.Add(this.txtCafBarcode);
            this.pnlCafBarcode.Controls.Add(this.lblSpokeFolderNo);
            this.pnlCafBarcode.Location = new System.Drawing.Point(12, 10);
            this.pnlCafBarcode.Name = "pnlCafBarcode";
            this.pnlCafBarcode.Size = new System.Drawing.Size(977, 160);
            this.pnlCafBarcode.TabIndex = 0;
            // 
            // lblProductivityCount
            // 
            this.lblProductivityCount.AutoSize = true;
            this.lblProductivityCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProductivityCount.Location = new System.Drawing.Point(638, 115);
            this.lblProductivityCount.Name = "lblProductivityCount";
            this.lblProductivityCount.Size = new System.Drawing.Size(30, 31);
            this.lblProductivityCount.TabIndex = 18;
            this.lblProductivityCount.Text = "0";
            // 
            // lblProductivity
            // 
            this.lblProductivity.AutoSize = true;
            this.lblProductivity.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProductivity.Location = new System.Drawing.Point(331, 115);
            this.lblProductivity.Name = "lblProductivity";
            this.lblProductivity.Size = new System.Drawing.Size(271, 31);
            this.lblProductivity.TabIndex = 17;
            this.lblProductivity.Text = "Productivity Count :";
            // 
            // lblWHFormNo
            // 
            this.lblWHFormNo.AutoSize = true;
            this.lblWHFormNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWHFormNo.Location = new System.Drawing.Point(857, 54);
            this.lblWHFormNo.Name = "lblWHFormNo";
            this.lblWHFormNo.Size = new System.Drawing.Size(30, 31);
            this.lblWHFormNo.TabIndex = 16;
            this.lblWHFormNo.Text = "0";
            // 
            // lblWHFolderNo
            // 
            this.lblWHFolderNo.AutoSize = true;
            this.lblWHFolderNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWHFolderNo.Location = new System.Drawing.Point(574, 54);
            this.lblWHFolderNo.Name = "lblWHFolderNo";
            this.lblWHFolderNo.Size = new System.Drawing.Size(30, 31);
            this.lblWHFolderNo.TabIndex = 15;
            this.lblWHFolderNo.Text = "0";
            // 
            // lblReceiptDoneCount
            // 
            this.lblReceiptDoneCount.AutoSize = true;
            this.lblReceiptDoneCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReceiptDoneCount.Location = new System.Drawing.Point(250, 115);
            this.lblReceiptDoneCount.Name = "lblReceiptDoneCount";
            this.lblReceiptDoneCount.Size = new System.Drawing.Size(30, 31);
            this.lblReceiptDoneCount.TabIndex = 14;
            this.lblReceiptDoneCount.Text = "0";
            // 
            // lblReceiptDone
            // 
            this.lblReceiptDone.AutoSize = true;
            this.lblReceiptDone.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReceiptDone.Location = new System.Drawing.Point(18, 115);
            this.lblReceiptDone.Name = "lblReceiptDone";
            this.lblReceiptDone.Size = new System.Drawing.Size(217, 31);
            this.lblReceiptDone.TabIndex = 13;
            this.lblReceiptDone.Text = "Receipt Count :";
            // 
            // cmbActiveCartons
            // 
            this.cmbActiveCartons.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbActiveCartons.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbActiveCartons.FormattingEnabled = true;
            this.cmbActiveCartons.Location = new System.Drawing.Point(217, 51);
            this.cmbActiveCartons.Name = "cmbActiveCartons";
            this.cmbActiveCartons.Size = new System.Drawing.Size(133, 39);
            this.cmbActiveCartons.TabIndex = 12;
            this.cmbActiveCartons.SelectedIndexChanged += new System.EventHandler(this.cmbActiveCartons_SelectedIndexChanged);
            // 
            // txtWHCartonNo
            // 
            this.txtWHCartonNo.AllowDecimal = false;
            this.txtWHCartonNo.AllowMinusSign = false;
            this.txtWHCartonNo.BackColor = System.Drawing.SystemColors.Info;
            this.txtWHCartonNo.DecimalPlaces = 0;
            this.txtWHCartonNo.Enabled = false;
            this.txtWHCartonNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtWHCartonNo.Location = new System.Drawing.Point(158, 13);
            this.txtWHCartonNo.MaxLength = 10;
            this.txtWHCartonNo.Name = "txtWHCartonNo";
            this.txtWHCartonNo.Size = new System.Drawing.Size(32, 20);
            this.txtWHCartonNo.TabIndex = 9;
            this.txtWHCartonNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtWHCartonNo.Visible = false;
            // 
            // lblFrm
            // 
            this.lblFrm.AutoSize = true;
            this.lblFrm.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFrm.Location = new System.Drawing.Point(688, 54);
            this.lblFrm.Name = "lblFrm";
            this.lblFrm.Size = new System.Drawing.Size(152, 31);
            this.lblFrm.TabIndex = 8;
            this.lblFrm.Text = "Form No. :";
            // 
            // lblFolder
            // 
            this.lblFolder.AutoSize = true;
            this.lblFolder.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFolder.Location = new System.Drawing.Point(380, 54);
            this.lblFolder.Name = "lblFolder";
            this.lblFolder.Size = new System.Drawing.Size(168, 31);
            this.lblFolder.TabIndex = 7;
            this.lblFolder.Text = "Folder No. :";
            // 
            // lblCarton
            // 
            this.lblCarton.AutoSize = true;
            this.lblCarton.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCarton.Location = new System.Drawing.Point(18, 54);
            this.lblCarton.Name = "lblCarton";
            this.lblCarton.Size = new System.Drawing.Size(173, 31);
            this.lblCarton.TabIndex = 6;
            this.lblCarton.Text = "Carton No. :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(593, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(111, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "(Press Enter Key)";
            // 
            // txtCafBarcode
            // 
            this.txtCafBarcode.Location = new System.Drawing.Point(394, 16);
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
            this.lblSpokeFolderNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSpokeFolderNo.Location = new System.Drawing.Point(271, 17);
            this.lblSpokeFolderNo.Name = "lblSpokeFolderNo";
            this.lblSpokeFolderNo.Size = new System.Drawing.Size(100, 16);
            this.lblSpokeFolderNo.TabIndex = 0;
            this.lblSpokeFolderNo.Text = "CAF Barcode :*";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnExit);
            this.groupBox2.Controls.Add(this.btnSave);
            this.groupBox2.Controls.Add(this.btnReset);
            this.groupBox2.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(190, 325);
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
            this.btnSave.Size = new System.Drawing.Size(84, 23);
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
            // lblDisplayCAFStatus
            // 
            this.lblDisplayCAFStatus.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblDisplayCAFStatus.AutoSize = true;
            this.lblDisplayCAFStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 72F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDisplayCAFStatus.Location = new System.Drawing.Point(380, 12);
            this.lblDisplayCAFStatus.Name = "lblDisplayCAFStatus";
            this.lblDisplayCAFStatus.Size = new System.Drawing.Size(78, 108);
            this.lblDisplayCAFStatus.TabIndex = 13;
            this.lblDisplayCAFStatus.Text = "-";
            this.lblDisplayCAFStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(483, 35);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(132, 15);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "Warehouse Receipt";
            // 
            // panel1
            // 
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.panel1.Controls.Add(this.lblDisplayCAFStatus);
            this.panel1.Location = new System.Drawing.Point(28, 438);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1043, 132);
            this.panel1.TabIndex = 3;
            // 
            // timerUnlockConfirmation
            // 
            this.timerUnlockConfirmation.Interval = 1000;
            this.timerUnlockConfirmation.Tick += new System.EventHandler(this.timerUnlockConfirmation_Tick);
            // 
            // ucReceipt
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlmain);
            this.Controls.Add(this.tsToolBox);
            this.Name = "ucReceipt";
            this.Size = new System.Drawing.Size(1098, 573);
            this.Load += new System.EventHandler(this.ucReceipt_Load);
            this.tsToolBox.ResumeLayout(false);
            this.tsToolBox.PerformLayout();
            this.pnlmain.ResumeLayout(false);
            this.pnlmain.PerformLayout();
            this.pnlDetails.ResumeLayout(false);
            this.pnlData.ResumeLayout(false);
            this.pnlData.PerformLayout();
            this.gbAudit.ResumeLayout(false);
            this.gbAudit.PerformLayout();
            this.pnlCafBarcode.ResumeLayout(false);
            this.pnlCafBarcode.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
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
        private System.Windows.Forms.Label lbl_DumpId;
        private System.Windows.Forms.Label lbl_CAFStatusId;
        private System.Windows.Forms.Label label1;
        private KaireeSystemsNumberTextBox.NumberTextBox txtWHCartonNo;
        private System.Windows.Forms.Label lblFrm;
        private System.Windows.Forms.Label lblFolder;
        private System.Windows.Forms.Label lblCarton;
        private System.Windows.Forms.CheckBox chkMobileEditable;
        private System.Windows.Forms.ComboBox cmbActiveCartons;
        private System.Windows.Forms.Label lblDisplayCAFStatus;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Timer timerUnlockConfirmation;
        private System.Windows.Forms.Label lblReceiptDone;
        private System.Windows.Forms.Label lblReceiptDoneCount;
        private System.Windows.Forms.Label lblWHFormNo;
        private System.Windows.Forms.Label lblWHFolderNo;
        private System.Windows.Forms.Label lblProductivityCount;
        private System.Windows.Forms.Label lblProductivity;
        private System.Windows.Forms.Label label5;
        private KaireeSystemsNumberTextBox.NumberTextBox txtCAFBarcodeUser;
        private System.Windows.Forms.RadioButton rbtnReject;
        private System.Windows.Forms.RadioButton rbtnAccept;
        private System.Windows.Forms.GroupBox gbAudit;
        private System.Windows.Forms.CheckedListBox clbRejectReasons;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
    }
}
