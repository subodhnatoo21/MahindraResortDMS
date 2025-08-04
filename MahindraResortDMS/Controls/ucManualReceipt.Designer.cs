namespace MahindraResortDMS.UI.Controls
{
    partial class ucManualReceipt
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucManualReceipt));
            this.tsToolBox = new System.Windows.Forms.ToolStrip();
            this.tClose = new System.Windows.Forms.ToolStripButton();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.pnlmain = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.lbl_CAFStatusId = new System.Windows.Forms.Label();
            this.lbl_DumpId = new System.Windows.Forms.Label();
            this.pnlDetails = new System.Windows.Forms.Panel();
            this.pnlData = new System.Windows.Forms.Panel();
            this.txtDumpFolderNo = new KaireeSystemsNumberTextBox.NumberTextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtCAFStatus = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtBoxCat = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtMobileNoUser = new KaireeSystemsNumberTextBox.NumberTextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtWHName = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtFormNo = new KaireeSystemsNumberTextBox.NumberTextBox();
            this.txtCartonNo = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtFolderNo = new KaireeSystemsNumberTextBox.NumberTextBox();
            this.txtCustomerName = new System.Windows.Forms.TextBox();
            this.lblCartonNo = new System.Windows.Forms.Label();
            this.pnlCafBarcode = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.txtMobileNo = new KaireeSystemsNumberTextBox.NumberTextBox();
            this.rbCAFBarcode = new System.Windows.Forms.RadioButton();
            this.rbMobileNo = new System.Windows.Forms.RadioButton();
            this.txtCafBarcode = new System.Windows.Forms.TextBox();
            this.lblMobileNo = new System.Windows.Forms.Label();
            this.lblCAFBarcode = new System.Windows.Forms.Label();
            this.lblPressEnterKey = new System.Windows.Forms.Label();
            this.lblProductivityCount = new System.Windows.Forms.Label();
            this.lblProductivity = new System.Windows.Forms.Label();
            this.lblWHFormNo = new System.Windows.Forms.Label();
            this.lblWHFolderNo = new System.Windows.Forms.Label();
            this.lblReceiptDoneCount = new System.Windows.Forms.Label();
            this.lblReceiptDone = new System.Windows.Forms.Label();
            this.cmbActiveCartons = new System.Windows.Forms.ComboBox();
            this.lblFrm = new System.Windows.Forms.Label();
            this.lblFolder = new System.Windows.Forms.Label();
            this.lblCarton = new System.Windows.Forms.Label();
            this.lblDisplayCAFStatus = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.timerUnlockConfirmation = new System.Windows.Forms.Timer(this.components);
            this.txtCAFBarcodeUser = new System.Windows.Forms.TextBox();
            this.tsToolBox.SuspendLayout();
            this.pnlmain.SuspendLayout();
            this.panel3.SuspendLayout();
            this.pnlDetails.SuspendLayout();
            this.pnlData.SuspendLayout();
            this.pnlCafBarcode.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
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
            this.toolStripLabel1.Size = new System.Drawing.Size(94, 22);
            this.toolStripLabel1.Text = "Manual Receipt";
            // 
            // pnlmain
            // 
            this.pnlmain.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pnlmain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlmain.Controls.Add(this.panel3);
            this.pnlmain.Controls.Add(this.lbl_CAFStatusId);
            this.pnlmain.Controls.Add(this.lbl_DumpId);
            this.pnlmain.Controls.Add(this.pnlDetails);
            this.pnlmain.Location = new System.Drawing.Point(28, 57);
            this.pnlmain.Name = "pnlmain";
            this.pnlmain.Size = new System.Drawing.Size(1043, 404);
            this.pnlmain.TabIndex = 0;
            // 
            // panel3
            // 
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.btnExit);
            this.panel3.Controls.Add(this.btnReset);
            this.panel3.Controls.Add(this.btnSave);
            this.panel3.Location = new System.Drawing.Point(250, 351);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(544, 46);
            this.panel3.TabIndex = 11;
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(330, 14);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(85, 23);
            this.btnExit.TabIndex = 2;
            this.btnExit.Text = "E&xit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(227, 14);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(85, 23);
            this.btnReset.TabIndex = 1;
            this.btnReset.Text = "&Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(124, 14);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(84, 23);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "&Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lbl_CAFStatusId
            // 
            this.lbl_CAFStatusId.AutoSize = true;
            this.lbl_CAFStatusId.Location = new System.Drawing.Point(123, 356);
            this.lbl_CAFStatusId.Name = "lbl_CAFStatusId";
            this.lbl_CAFStatusId.Size = new System.Drawing.Size(35, 13);
            this.lbl_CAFStatusId.TabIndex = 4;
            this.lbl_CAFStatusId.Text = "label1";
            this.lbl_CAFStatusId.Visible = false;
            // 
            // lbl_DumpId
            // 
            this.lbl_DumpId.AutoSize = true;
            this.lbl_DumpId.Location = new System.Drawing.Point(56, 356);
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
            this.pnlDetails.Size = new System.Drawing.Size(1003, 342);
            this.pnlDetails.TabIndex = 10;
            // 
            // pnlData
            // 
            this.pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlData.Controls.Add(this.txtCAFBarcodeUser);
            this.pnlData.Controls.Add(this.txtDumpFolderNo);
            this.pnlData.Controls.Add(this.label9);
            this.pnlData.Controls.Add(this.txtCAFStatus);
            this.pnlData.Controls.Add(this.label8);
            this.pnlData.Controls.Add(this.txtBoxCat);
            this.pnlData.Controls.Add(this.label7);
            this.pnlData.Controls.Add(this.txtMobileNoUser);
            this.pnlData.Controls.Add(this.label6);
            this.pnlData.Controls.Add(this.txtWHName);
            this.pnlData.Controls.Add(this.label4);
            this.pnlData.Controls.Add(this.label5);
            this.pnlData.Controls.Add(this.lblCustomerName);
            this.pnlData.Controls.Add(this.label3);
            this.pnlData.Controls.Add(this.txtFormNo);
            this.pnlData.Controls.Add(this.txtCartonNo);
            this.pnlData.Controls.Add(this.label2);
            this.pnlData.Controls.Add(this.txtFolderNo);
            this.pnlData.Controls.Add(this.txtCustomerName);
            this.pnlData.Controls.Add(this.lblCartonNo);
            this.pnlData.Location = new System.Drawing.Point(12, 224);
            this.pnlData.Name = "pnlData";
            this.pnlData.Size = new System.Drawing.Size(977, 109);
            this.pnlData.TabIndex = 0;
            // 
            // txtDumpFolderNo
            // 
            this.txtDumpFolderNo.AllowDecimal = false;
            this.txtDumpFolderNo.AllowMinusSign = false;
            this.txtDumpFolderNo.BackColor = System.Drawing.SystemColors.Info;
            this.txtDumpFolderNo.DecimalPlaces = 0;
            this.txtDumpFolderNo.Enabled = false;
            this.txtDumpFolderNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDumpFolderNo.Location = new System.Drawing.Point(368, 76);
            this.txtDumpFolderNo.Name = "txtDumpFolderNo";
            this.txtDumpFolderNo.ReadOnly = true;
            this.txtDumpFolderNo.Size = new System.Drawing.Size(80, 20);
            this.txtDumpFolderNo.TabIndex = 19;
            this.txtDumpFolderNo.TabStop = false;
            this.txtDumpFolderNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(238, 77);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(113, 16);
            this.label9.TabIndex = 18;
            this.label9.Text = "Dump Folder No.:";
            // 
            // txtCAFStatus
            // 
            this.txtCAFStatus.Enabled = false;
            this.txtCAFStatus.Location = new System.Drawing.Point(134, 76);
            this.txtCAFStatus.MaxLength = 12;
            this.txtCAFStatus.Name = "txtCAFStatus";
            this.txtCAFStatus.ReadOnly = true;
            this.txtCAFStatus.Size = new System.Drawing.Size(84, 20);
            this.txtCAFStatus.TabIndex = 17;
            this.txtCAFStatus.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(33, 77);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(80, 16);
            this.label8.TabIndex = 16;
            this.label8.Text = "CAF Status :";
            // 
            // txtBoxCat
            // 
            this.txtBoxCat.Enabled = false;
            this.txtBoxCat.Location = new System.Drawing.Point(770, 42);
            this.txtBoxCat.MaxLength = 12;
            this.txtBoxCat.Name = "txtBoxCat";
            this.txtBoxCat.ReadOnly = true;
            this.txtBoxCat.Size = new System.Drawing.Size(72, 20);
            this.txtBoxCat.TabIndex = 15;
            this.txtBoxCat.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(692, 43);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(60, 16);
            this.label7.TabIndex = 14;
            this.label7.Text = "Box Cat :";
            // 
            // txtMobileNoUser
            // 
            this.txtMobileNoUser.AllowDecimal = false;
            this.txtMobileNoUser.AllowMinusSign = false;
            this.txtMobileNoUser.BackColor = System.Drawing.SystemColors.Info;
            this.txtMobileNoUser.DecimalPlaces = 0;
            this.txtMobileNoUser.Enabled = false;
            this.txtMobileNoUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMobileNoUser.Location = new System.Drawing.Point(328, 43);
            this.txtMobileNoUser.MaxLength = 10;
            this.txtMobileNoUser.Name = "txtMobileNoUser";
            this.txtMobileNoUser.Size = new System.Drawing.Size(116, 20);
            this.txtMobileNoUser.TabIndex = 11;
            this.txtMobileNoUser.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(238, 44);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(79, 16);
            this.label6.TabIndex = 10;
            this.label6.Text = "Mobile No. :";
            // 
            // txtWHName
            // 
            this.txtWHName.Enabled = false;
            this.txtWHName.Location = new System.Drawing.Point(551, 43);
            this.txtWHName.MaxLength = 12;
            this.txtWHName.Name = "txtWHName";
            this.txtWHName.ReadOnly = true;
            this.txtWHName.Size = new System.Drawing.Size(80, 20);
            this.txtWHName.TabIndex = 13;
            this.txtWHName.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(460, 44);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 16);
            this.label4.TabIndex = 12;
            this.label4.Text = "WH Name :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(21, 44);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(95, 16);
            this.label5.TabIndex = 8;
            this.label5.Text = "CAF Barcode.:";
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerName.Location = new System.Drawing.Point(641, 13);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(111, 16);
            this.lblCustomerName.TabIndex = 6;
            this.lblCustomerName.Text = "Customer Name :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(471, 13);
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
            this.txtFormNo.Location = new System.Drawing.Point(551, 12);
            this.txtFormNo.Name = "txtFormNo";
            this.txtFormNo.Size = new System.Drawing.Size(80, 20);
            this.txtFormNo.TabIndex = 5;
            this.txtFormNo.TabStop = false;
            this.txtFormNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtCartonNo
            // 
            this.txtCartonNo.Enabled = false;
            this.txtCartonNo.Location = new System.Drawing.Point(133, 12);
            this.txtCartonNo.Name = "txtCartonNo";
            this.txtCartonNo.ReadOnly = true;
            this.txtCartonNo.Size = new System.Drawing.Size(85, 20);
            this.txtCartonNo.TabIndex = 1;
            this.txtCartonNo.TabStop = false;
            this.txtCartonNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(238, 13);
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
            this.txtFolderNo.Location = new System.Drawing.Point(328, 13);
            this.txtFolderNo.Name = "txtFolderNo";
            this.txtFolderNo.ReadOnly = true;
            this.txtFolderNo.Size = new System.Drawing.Size(116, 20);
            this.txtFolderNo.TabIndex = 3;
            this.txtFolderNo.TabStop = false;
            this.txtFolderNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.Enabled = false;
            this.txtCustomerName.Location = new System.Drawing.Point(772, 12);
            this.txtCustomerName.MaxLength = 12;
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.ReadOnly = true;
            this.txtCustomerName.Size = new System.Drawing.Size(196, 20);
            this.txtCustomerName.TabIndex = 7;
            this.txtCustomerName.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblCartonNo
            // 
            this.lblCartonNo.AutoSize = true;
            this.lblCartonNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCartonNo.Location = new System.Drawing.Point(39, 13);
            this.lblCartonNo.Name = "lblCartonNo";
            this.lblCartonNo.Size = new System.Drawing.Size(74, 16);
            this.lblCartonNo.TabIndex = 0;
            this.lblCartonNo.Text = "Carton No.:";
            // 
            // pnlCafBarcode
            // 
            this.pnlCafBarcode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCafBarcode.Controls.Add(this.panel2);
            this.pnlCafBarcode.Controls.Add(this.lblProductivityCount);
            this.pnlCafBarcode.Controls.Add(this.lblProductivity);
            this.pnlCafBarcode.Controls.Add(this.lblWHFormNo);
            this.pnlCafBarcode.Controls.Add(this.lblWHFolderNo);
            this.pnlCafBarcode.Controls.Add(this.lblReceiptDoneCount);
            this.pnlCafBarcode.Controls.Add(this.lblReceiptDone);
            this.pnlCafBarcode.Controls.Add(this.cmbActiveCartons);
            this.pnlCafBarcode.Controls.Add(this.lblFrm);
            this.pnlCafBarcode.Controls.Add(this.lblFolder);
            this.pnlCafBarcode.Controls.Add(this.lblCarton);
            this.pnlCafBarcode.Location = new System.Drawing.Point(12, 10);
            this.pnlCafBarcode.Name = "pnlCafBarcode";
            this.pnlCafBarcode.Size = new System.Drawing.Size(977, 208);
            this.pnlCafBarcode.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.txtMobileNo);
            this.panel2.Controls.Add(this.rbCAFBarcode);
            this.panel2.Controls.Add(this.rbMobileNo);
            this.panel2.Controls.Add(this.txtCafBarcode);
            this.panel2.Controls.Add(this.lblMobileNo);
            this.panel2.Controls.Add(this.lblCAFBarcode);
            this.panel2.Controls.Add(this.lblPressEnterKey);
            this.panel2.Location = new System.Drawing.Point(134, 10);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(659, 73);
            this.panel2.TabIndex = 19;
            // 
            // txtMobileNo
            // 
            this.txtMobileNo.AllowDecimal = false;
            this.txtMobileNo.AllowMinusSign = false;
            this.txtMobileNo.BackColor = System.Drawing.SystemColors.Info;
            this.txtMobileNo.DecimalPlaces = 0;
            this.txtMobileNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMobileNo.Location = new System.Drawing.Point(273, 40);
            this.txtMobileNo.MaxLength = 10;
            this.txtMobileNo.Name = "txtMobileNo";
            this.txtMobileNo.Size = new System.Drawing.Size(95, 20);
            this.txtMobileNo.TabIndex = 11;
            this.txtMobileNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtMobileNo.TextChanged += new System.EventHandler(this.txtMobileNo_TextChanged);
            // 
            // rbCAFBarcode
            // 
            this.rbCAFBarcode.AutoSize = true;
            this.rbCAFBarcode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbCAFBarcode.Location = new System.Drawing.Point(328, 5);
            this.rbCAFBarcode.Name = "rbCAFBarcode";
            this.rbCAFBarcode.Size = new System.Drawing.Size(107, 20);
            this.rbCAFBarcode.TabIndex = 1;
            this.rbCAFBarcode.Text = "CAF Barcode";
            this.rbCAFBarcode.UseVisualStyleBackColor = true;
            this.rbCAFBarcode.CheckedChanged += new System.EventHandler(this.rbCAFBarcode_CheckedChanged);
            // 
            // rbMobileNo
            // 
            this.rbMobileNo.AutoSize = true;
            this.rbMobileNo.Checked = true;
            this.rbMobileNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbMobileNo.Location = new System.Drawing.Point(207, 5);
            this.rbMobileNo.Name = "rbMobileNo";
            this.rbMobileNo.Size = new System.Drawing.Size(91, 20);
            this.rbMobileNo.TabIndex = 0;
            this.rbMobileNo.TabStop = true;
            this.rbMobileNo.Text = "Mobile No.";
            this.rbMobileNo.UseVisualStyleBackColor = true;
            this.rbMobileNo.CheckedChanged += new System.EventHandler(this.rbMobileNo_CheckedChanged);
            // 
            // txtCafBarcode
            // 
            this.txtCafBarcode.Location = new System.Drawing.Point(273, 40);
            this.txtCafBarcode.MaxLength = 12;
            this.txtCafBarcode.Name = "txtCafBarcode";
            this.txtCafBarcode.Size = new System.Drawing.Size(95, 20);
            this.txtCafBarcode.TabIndex = 4;
            this.txtCafBarcode.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtBarcode_KeyPress);
            // 
            // lblMobileNo
            // 
            this.lblMobileNo.AutoSize = true;
            this.lblMobileNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMobileNo.Location = new System.Drawing.Point(166, 41);
            this.lblMobileNo.Name = "lblMobileNo";
            this.lblMobileNo.Size = new System.Drawing.Size(84, 16);
            this.lblMobileNo.TabIndex = 0;
            this.lblMobileNo.Text = "Mobile No. :*";
            // 
            // lblCAFBarcode
            // 
            this.lblCAFBarcode.AutoSize = true;
            this.lblCAFBarcode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCAFBarcode.Location = new System.Drawing.Point(150, 41);
            this.lblCAFBarcode.Name = "lblCAFBarcode";
            this.lblCAFBarcode.Size = new System.Drawing.Size(100, 16);
            this.lblCAFBarcode.TabIndex = 0;
            this.lblCAFBarcode.Text = "CAF Barcode :*";
            // 
            // lblPressEnterKey
            // 
            this.lblPressEnterKey.AutoSize = true;
            this.lblPressEnterKey.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPressEnterKey.Location = new System.Drawing.Point(389, 41);
            this.lblPressEnterKey.Name = "lblPressEnterKey";
            this.lblPressEnterKey.Size = new System.Drawing.Size(111, 16);
            this.lblPressEnterKey.TabIndex = 5;
            this.lblPressEnterKey.Text = "(Press Enter Key)";
            // 
            // lblProductivityCount
            // 
            this.lblProductivityCount.AutoSize = true;
            this.lblProductivityCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProductivityCount.Location = new System.Drawing.Point(638, 162);
            this.lblProductivityCount.Name = "lblProductivityCount";
            this.lblProductivityCount.Size = new System.Drawing.Size(30, 31);
            this.lblProductivityCount.TabIndex = 18;
            this.lblProductivityCount.Text = "0";
            // 
            // lblProductivity
            // 
            this.lblProductivity.AutoSize = true;
            this.lblProductivity.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProductivity.Location = new System.Drawing.Point(331, 162);
            this.lblProductivity.Name = "lblProductivity";
            this.lblProductivity.Size = new System.Drawing.Size(271, 31);
            this.lblProductivity.TabIndex = 17;
            this.lblProductivity.Text = "Productivity Count :";
            // 
            // lblWHFormNo
            // 
            this.lblWHFormNo.AutoSize = true;
            this.lblWHFormNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWHFormNo.Location = new System.Drawing.Point(857, 101);
            this.lblWHFormNo.Name = "lblWHFormNo";
            this.lblWHFormNo.Size = new System.Drawing.Size(30, 31);
            this.lblWHFormNo.TabIndex = 16;
            this.lblWHFormNo.Text = "0";
            // 
            // lblWHFolderNo
            // 
            this.lblWHFolderNo.AutoSize = true;
            this.lblWHFolderNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWHFolderNo.Location = new System.Drawing.Point(574, 101);
            this.lblWHFolderNo.Name = "lblWHFolderNo";
            this.lblWHFolderNo.Size = new System.Drawing.Size(30, 31);
            this.lblWHFolderNo.TabIndex = 15;
            this.lblWHFolderNo.Text = "0";
            // 
            // lblReceiptDoneCount
            // 
            this.lblReceiptDoneCount.AutoSize = true;
            this.lblReceiptDoneCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReceiptDoneCount.Location = new System.Drawing.Point(250, 162);
            this.lblReceiptDoneCount.Name = "lblReceiptDoneCount";
            this.lblReceiptDoneCount.Size = new System.Drawing.Size(30, 31);
            this.lblReceiptDoneCount.TabIndex = 14;
            this.lblReceiptDoneCount.Text = "0";
            // 
            // lblReceiptDone
            // 
            this.lblReceiptDone.AutoSize = true;
            this.lblReceiptDone.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReceiptDone.Location = new System.Drawing.Point(18, 162);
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
            this.cmbActiveCartons.Location = new System.Drawing.Point(217, 98);
            this.cmbActiveCartons.Name = "cmbActiveCartons";
            this.cmbActiveCartons.Size = new System.Drawing.Size(133, 39);
            this.cmbActiveCartons.TabIndex = 12;
            this.cmbActiveCartons.SelectedIndexChanged += new System.EventHandler(this.cmbActiveCartons_SelectedIndexChanged);
            // 
            // lblFrm
            // 
            this.lblFrm.AutoSize = true;
            this.lblFrm.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFrm.Location = new System.Drawing.Point(688, 101);
            this.lblFrm.Name = "lblFrm";
            this.lblFrm.Size = new System.Drawing.Size(152, 31);
            this.lblFrm.TabIndex = 8;
            this.lblFrm.Text = "Form No. :";
            // 
            // lblFolder
            // 
            this.lblFolder.AutoSize = true;
            this.lblFolder.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFolder.Location = new System.Drawing.Point(380, 101);
            this.lblFolder.Name = "lblFolder";
            this.lblFolder.Size = new System.Drawing.Size(168, 31);
            this.lblFolder.TabIndex = 7;
            this.lblFolder.Text = "Folder No. :";
            // 
            // lblCarton
            // 
            this.lblCarton.AutoSize = true;
            this.lblCarton.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCarton.Location = new System.Drawing.Point(18, 101);
            this.lblCarton.Name = "lblCarton";
            this.lblCarton.Size = new System.Drawing.Size(173, 31);
            this.lblCarton.TabIndex = 6;
            this.lblCarton.Text = "Carton No. :";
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
            this.lblTitle.Size = new System.Drawing.Size(108, 15);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "Manual Receipt";
            // 
            // panel1
            // 
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.panel1.Controls.Add(this.lblDisplayCAFStatus);
            this.panel1.Location = new System.Drawing.Point(28, 467);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1043, 132);
            this.panel1.TabIndex = 3;
            // 
            // timerUnlockConfirmation
            // 
            this.timerUnlockConfirmation.Interval = 1000;
            this.timerUnlockConfirmation.Tick += new System.EventHandler(this.timerUnlockConfirmation_Tick);
            // 
            // txtCAFBarcodeUser
            // 
            this.txtCAFBarcodeUser.Enabled = false;
            this.txtCAFBarcodeUser.Location = new System.Drawing.Point(133, 43);
            this.txtCAFBarcodeUser.MaxLength = 12;
            this.txtCAFBarcodeUser.Name = "txtCAFBarcodeUser";
            this.txtCAFBarcodeUser.ReadOnly = true;
            this.txtCAFBarcodeUser.Size = new System.Drawing.Size(85, 20);
            this.txtCAFBarcodeUser.TabIndex = 9;
            this.txtCAFBarcodeUser.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // ucManualReceipt
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlmain);
            this.Controls.Add(this.tsToolBox);
            this.Name = "ucManualReceipt";
            this.Size = new System.Drawing.Size(1098, 605);
            this.Load += new System.EventHandler(this.ucManualReceipt_Load);
            this.tsToolBox.ResumeLayout(false);
            this.tsToolBox.PerformLayout();
            this.pnlmain.ResumeLayout(false);
            this.pnlmain.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.pnlDetails.ResumeLayout(false);
            this.pnlData.ResumeLayout(false);
            this.pnlData.PerformLayout();
            this.pnlCafBarcode.ResumeLayout(false);
            this.pnlCafBarcode.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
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
        private System.Windows.Forms.Label lblCAFBarcode;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Panel pnlDetails;
        private System.Windows.Forms.Label lblMobileNo;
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
        private System.Windows.Forms.Label lbl_DumpId;
        private System.Windows.Forms.Label lbl_CAFStatusId;
        private System.Windows.Forms.Label lblPressEnterKey;
        private System.Windows.Forms.Label lblFrm;
        private System.Windows.Forms.Label lblFolder;
        private System.Windows.Forms.Label lblCarton;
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
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.RadioButton rbCAFBarcode;
        private System.Windows.Forms.RadioButton rbMobileNo;
        private KaireeSystemsNumberTextBox.NumberTextBox txtMobileNo;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.TextBox txtWHName;
        private System.Windows.Forms.Label label4;
        private KaireeSystemsNumberTextBox.NumberTextBox txtMobileNoUser;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtBoxCat;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtCAFStatus;
        private KaireeSystemsNumberTextBox.NumberTextBox txtDumpFolderNo;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtCAFBarcodeUser;
    }
}
