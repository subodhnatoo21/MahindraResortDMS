namespace MahindraResortDMS.UI.Controls
{
    partial class ucWareHouseRetrival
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucWareHouseRetrival));
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dgvDetails = new System.Windows.Forms.DataGridView();
            this.CAFBarcode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MobileNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CartonNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FolderNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FormNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CustomerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.WarehouseID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GivenTo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Reason = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GivenDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtCartonNo = new KaireeSystemsNumberTextBox.NumberTextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtCustomerName = new System.Windows.Forms.TextBox();
            this.Label7 = new System.Windows.Forms.Label();
            this.Label4 = new System.Windows.Forms.Label();
            this.Label5 = new System.Windows.Forms.Label();
            this.Label6 = new System.Windows.Forms.Label();
            this.txtFolderNo = new KaireeSystemsNumberTextBox.NumberTextBox();
            this.txtFormNo = new KaireeSystemsNumberTextBox.NumberTextBox();
            this.txtMobileNo = new KaireeSystemsNumberTextBox.NumberTextBox();
            this.lblGivenTo = new System.Windows.Forms.Label();
            this.txtGivenTo = new System.Windows.Forms.TextBox();
            this.lblReasonForRetrival = new System.Windows.Forms.Label();
            this.txtResonForRetrival = new System.Windows.Forms.TextBox();
            this.btnremove = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.tsToolBox = new System.Windows.Forms.ToolStrip();
            this.tClose = new System.Windows.Forms.ToolStripButton();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.txtCAFBarcode = new System.Windows.Forms.TextBox();
            this.groupBox2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.tsToolBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.groupBox2.Controls.Add(this.btnExit);
            this.groupBox2.Controls.Add(this.btnSave);
            this.groupBox2.Controls.Add(this.btnReset);
            this.groupBox2.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(284, 504);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(366, 48);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(248, 15);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(85, 23);
            this.btnExit.TabIndex = 2;
            this.btnExit.Text = "E&xit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(30, 15);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(85, 23);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "&Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(137, 15);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(85, 23);
            this.btnReset.TabIndex = 1;
            this.btnReset.Text = "&Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // panel1
            // 
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.dgvDetails);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Controls.Add(this.btnremove);
            this.panel1.Controls.Add(this.btnAdd);
            this.panel1.Location = new System.Drawing.Point(11, 33);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(951, 470);
            this.panel1.TabIndex = 1;
            // 
            // dgvDetails
            // 
            this.dgvDetails.AllowUserToAddRows = false;
            this.dgvDetails.AllowUserToDeleteRows = false;
            this.dgvDetails.AllowUserToResizeColumns = false;
            this.dgvDetails.AllowUserToResizeRows = false;
            this.dgvDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetails.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvDetails.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.CAFBarcode,
            this.MobileNo,
            this.CartonNo,
            this.FolderNo,
            this.FormNo,
            this.CustomerName,
            this.WarehouseID,
            this.GivenTo,
            this.Reason,
            this.GivenDate});
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDetails.DefaultCellStyle = dataGridViewCellStyle9;
            this.dgvDetails.Location = new System.Drawing.Point(6, 271);
            this.dgvDetails.MultiSelect = false;
            this.dgvDetails.Name = "dgvDetails";
            this.dgvDetails.ReadOnly = true;
            this.dgvDetails.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDetails.RowHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.dgvDetails.RowHeadersVisible = false;
            this.dgvDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetails.Size = new System.Drawing.Size(935, 187);
            this.dgvDetails.TabIndex = 0;
            this.dgvDetails.TabStop = false;
            // 
            // CAFBarcode
            // 
            this.CAFBarcode.FillWeight = 82.91034F;
            this.CAFBarcode.HeaderText = "CAF Barcode";
            this.CAFBarcode.Name = "CAFBarcode";
            this.CAFBarcode.ReadOnly = true;
            // 
            // MobileNo
            // 
            this.MobileNo.FillWeight = 82.91034F;
            this.MobileNo.HeaderText = "Mobile No.";
            this.MobileNo.Name = "MobileNo";
            this.MobileNo.ReadOnly = true;
            // 
            // CartonNo
            // 
            this.CartonNo.FillWeight = 82.91034F;
            this.CartonNo.HeaderText = "Carton No.";
            this.CartonNo.Name = "CartonNo";
            this.CartonNo.ReadOnly = true;
            // 
            // FolderNo
            // 
            this.FolderNo.FillWeight = 82.91034F;
            this.FolderNo.HeaderText = "Folder No.";
            this.FolderNo.Name = "FolderNo";
            this.FolderNo.ReadOnly = true;
            // 
            // FormNo
            // 
            this.FormNo.FillWeight = 82.91034F;
            this.FormNo.HeaderText = "Form No.";
            this.FormNo.Name = "FormNo";
            this.FormNo.ReadOnly = true;
            // 
            // CustomerName
            // 
            this.CustomerName.FillWeight = 253.8071F;
            this.CustomerName.HeaderText = "Customer Name";
            this.CustomerName.Name = "CustomerName";
            this.CustomerName.ReadOnly = true;
            // 
            // WarehouseID
            // 
            this.WarehouseID.HeaderText = "WarehouseID";
            this.WarehouseID.Name = "WarehouseID";
            this.WarehouseID.ReadOnly = true;
            this.WarehouseID.Visible = false;
            // 
            // GivenTo
            // 
            this.GivenTo.FillWeight = 82.91034F;
            this.GivenTo.HeaderText = "Given To";
            this.GivenTo.Name = "GivenTo";
            this.GivenTo.ReadOnly = true;
            // 
            // Reason
            // 
            this.Reason.FillWeight = 82.91034F;
            this.Reason.HeaderText = "Reason";
            this.Reason.Name = "Reason";
            this.Reason.ReadOnly = true;
            // 
            // GivenDate
            // 
            this.GivenDate.FillWeight = 82.91034F;
            this.GivenDate.HeaderText = "Given Date";
            this.GivenDate.Name = "GivenDate";
            this.GivenDate.ReadOnly = true;
            this.GivenDate.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(423, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 14);
            this.label1.TabIndex = 0;
            this.label1.Text = "Retrieval ";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtCAFBarcode);
            this.groupBox1.Controls.Add(this.txtCartonNo);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.txtCustomerName);
            this.groupBox1.Controls.Add(this.Label7);
            this.groupBox1.Controls.Add(this.Label4);
            this.groupBox1.Controls.Add(this.Label5);
            this.groupBox1.Controls.Add(this.Label6);
            this.groupBox1.Controls.Add(this.txtFolderNo);
            this.groupBox1.Controls.Add(this.txtFormNo);
            this.groupBox1.Controls.Add(this.txtMobileNo);
            this.groupBox1.Controls.Add(this.lblGivenTo);
            this.groupBox1.Controls.Add(this.txtGivenTo);
            this.groupBox1.Controls.Add(this.lblReasonForRetrival);
            this.groupBox1.Controls.Add(this.txtResonForRetrival);
            this.groupBox1.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(43, 27);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(852, 209);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // txtCartonNo
            // 
            this.txtCartonNo.AllowDecimal = false;
            this.txtCartonNo.AllowMinusSign = false;
            this.txtCartonNo.BackColor = System.Drawing.SystemColors.Info;
            this.txtCartonNo.DecimalPlaces = 0;
            this.txtCartonNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCartonNo.Location = new System.Drawing.Point(236, 59);
            this.txtCartonNo.MaxLength = 10;
            this.txtCartonNo.Name = "txtCartonNo";
            this.txtCartonNo.ReadOnly = true;
            this.txtCartonNo.Size = new System.Drawing.Size(103, 20);
            this.txtCartonNo.TabIndex = 5;
            this.txtCartonNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(120, 27);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(95, 14);
            this.label9.TabIndex = 0;
            this.label9.Text = "CAF Barcode :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(135, 61);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(80, 14);
            this.label8.TabIndex = 4;
            this.label8.Text = "Carton No :";
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCustomerName.Location = new System.Drawing.Point(236, 93);
            this.txtCustomerName.MaxLength = 200;
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.Size = new System.Drawing.Size(512, 22);
            this.txtCustomerName.TabIndex = 11;
            this.txtCustomerName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCustomerName_KeyPress);
            // 
            // Label7
            // 
            this.Label7.AutoSize = true;
            this.Label7.Location = new System.Drawing.Point(90, 96);
            this.Label7.Name = "Label7";
            this.Label7.Size = new System.Drawing.Size(125, 14);
            this.Label7.TabIndex = 10;
            this.Label7.Text = "Customer Name* :";
            // 
            // Label4
            // 
            this.Label4.AutoSize = true;
            this.Label4.Location = new System.Drawing.Point(365, 27);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(77, 14);
            this.Label4.TabIndex = 2;
            this.Label4.Text = "Mobile No :";
            // 
            // Label5
            // 
            this.Label5.AutoSize = true;
            this.Label5.Location = new System.Drawing.Point(578, 64);
            this.Label5.Name = "Label5";
            this.Label5.Size = new System.Drawing.Size(68, 14);
            this.Label5.TabIndex = 8;
            this.Label5.Text = "Form No :";
            // 
            // Label6
            // 
            this.Label6.AutoSize = true;
            this.Label6.Location = new System.Drawing.Point(366, 64);
            this.Label6.Name = "Label6";
            this.Label6.Size = new System.Drawing.Size(76, 14);
            this.Label6.TabIndex = 6;
            this.Label6.Text = "Folder No :";
            // 
            // txtFolderNo
            // 
            this.txtFolderNo.AllowDecimal = false;
            this.txtFolderNo.AllowMinusSign = false;
            this.txtFolderNo.BackColor = System.Drawing.SystemColors.Info;
            this.txtFolderNo.DecimalPlaces = 0;
            this.txtFolderNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFolderNo.Location = new System.Drawing.Point(458, 61);
            this.txtFolderNo.MaxLength = 10;
            this.txtFolderNo.Name = "txtFolderNo";
            this.txtFolderNo.ReadOnly = true;
            this.txtFolderNo.Size = new System.Drawing.Size(103, 20);
            this.txtFolderNo.TabIndex = 7;
            this.txtFolderNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtFormNo
            // 
            this.txtFormNo.AllowDecimal = false;
            this.txtFormNo.AllowMinusSign = false;
            this.txtFormNo.BackColor = System.Drawing.SystemColors.Info;
            this.txtFormNo.DecimalPlaces = 0;
            this.txtFormNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFormNo.Location = new System.Drawing.Point(656, 61);
            this.txtFormNo.MaxLength = 3;
            this.txtFormNo.Name = "txtFormNo";
            this.txtFormNo.ReadOnly = true;
            this.txtFormNo.Size = new System.Drawing.Size(92, 20);
            this.txtFormNo.TabIndex = 9;
            this.txtFormNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtMobileNo
            // 
            this.txtMobileNo.AllowDecimal = false;
            this.txtMobileNo.AllowMinusSign = false;
            this.txtMobileNo.BackColor = System.Drawing.SystemColors.Info;
            this.txtMobileNo.DecimalPlaces = 0;
            this.txtMobileNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMobileNo.Location = new System.Drawing.Point(458, 24);
            this.txtMobileNo.MaxLength = 10;
            this.txtMobileNo.Name = "txtMobileNo";
            this.txtMobileNo.Size = new System.Drawing.Size(104, 20);
            this.txtMobileNo.TabIndex = 3;
            this.txtMobileNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtMobileNo.TextChanged += new System.EventHandler(this.txtMobileNo_TextChanged);
            // 
            // lblGivenTo
            // 
            this.lblGivenTo.AutoSize = true;
            this.lblGivenTo.Location = new System.Drawing.Point(138, 136);
            this.lblGivenTo.Name = "lblGivenTo";
            this.lblGivenTo.Size = new System.Drawing.Size(77, 14);
            this.lblGivenTo.TabIndex = 12;
            this.lblGivenTo.Text = "Given To* :";
            // 
            // txtGivenTo
            // 
            this.txtGivenTo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtGivenTo.Location = new System.Drawing.Point(236, 133);
            this.txtGivenTo.MaxLength = 100;
            this.txtGivenTo.Name = "txtGivenTo";
            this.txtGivenTo.Size = new System.Drawing.Size(512, 22);
            this.txtGivenTo.TabIndex = 13;
            this.txtGivenTo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtGivenTo_KeyPress);
            // 
            // lblReasonForRetrival
            // 
            this.lblReasonForRetrival.AutoSize = true;
            this.lblReasonForRetrival.Location = new System.Drawing.Point(64, 175);
            this.lblReasonForRetrival.Name = "lblReasonForRetrival";
            this.lblReasonForRetrival.Size = new System.Drawing.Size(151, 14);
            this.lblReasonForRetrival.TabIndex = 14;
            this.lblReasonForRetrival.Text = "Reason for Retrieval* :";
            // 
            // txtResonForRetrival
            // 
            this.txtResonForRetrival.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtResonForRetrival.Location = new System.Drawing.Point(236, 172);
            this.txtResonForRetrival.MaxLength = 200;
            this.txtResonForRetrival.Multiline = true;
            this.txtResonForRetrival.Name = "txtResonForRetrival";
            this.txtResonForRetrival.Size = new System.Drawing.Size(512, 23);
            this.txtResonForRetrival.TabIndex = 15;
            this.txtResonForRetrival.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtResonForRetrival_KeyPress);
            // 
            // btnremove
            // 
            this.btnremove.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnremove.Location = new System.Drawing.Point(459, 241);
            this.btnremove.Name = "btnremove";
            this.btnremove.Size = new System.Drawing.Size(75, 23);
            this.btnremove.TabIndex = 4;
            this.btnremove.Text = "Remove";
            this.btnremove.UseVisualStyleBackColor = true;
            this.btnremove.Click += new System.EventHandler(this.btnremove_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Location = new System.Drawing.Point(358, 241);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(69, 23);
            this.btnAdd.TabIndex = 3;
            this.btnAdd.Text = "&Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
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
            this.tsToolBox.Size = new System.Drawing.Size(975, 25);
            this.tsToolBox.TabIndex = 0;
            this.tsToolBox.Text = "toolStrip1";
            // 
            // tClose
            // 
            this.tClose.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tClose.AutoSize = false;
            this.tClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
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
            this.toolStripLabel1.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripLabel1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(66, 22);
            this.toolStripLabel1.Text = "Retrieval";
            // 
            // txtCAFBarcode
            // 
            this.txtCAFBarcode.Location = new System.Drawing.Point(236, 24);
            this.txtCAFBarcode.MaxLength = 12;
            this.txtCAFBarcode.Name = "txtCAFBarcode";
            this.txtCAFBarcode.Size = new System.Drawing.Size(103, 22);
            this.txtCAFBarcode.TabIndex = 1;
            this.txtCAFBarcode.TextChanged += new System.EventHandler(this.txtCAFBarcode_TextChanged);
            // 
            // ucWareHouseRetrival
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.tsToolBox);
            this.Name = "ucWareHouseRetrival";
            this.Size = new System.Drawing.Size(975, 563);
            this.Load += new System.EventHandler(this.ucAcceptWareHouseRetrival_Load);
            this.groupBox2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tsToolBox.ResumeLayout(false);
            this.tsToolBox.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Panel panel1;
        internal System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.Label Label5;
        internal System.Windows.Forms.Label Label6;
        private KaireeSystemsNumberTextBox.NumberTextBox txtFolderNo;
        private KaireeSystemsNumberTextBox.NumberTextBox txtFormNo;
        private KaireeSystemsNumberTextBox.NumberTextBox txtMobileNo;
        internal System.Windows.Forms.Label lblGivenTo;
        internal System.Windows.Forms.TextBox txtGivenTo;
        internal System.Windows.Forms.Label lblReasonForRetrival;
        internal System.Windows.Forms.TextBox txtResonForRetrival;
        private System.Windows.Forms.Button btnremove;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.ToolStrip tsToolBox;
        private System.Windows.Forms.ToolStripButton tClose;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        internal System.Windows.Forms.TextBox txtCustomerName;
        internal System.Windows.Forms.Label Label7;
        public System.Windows.Forms.DataGridView dgvDetails;
        internal System.Windows.Forms.Label label8;
        internal System.Windows.Forms.Label label9;
        private KaireeSystemsNumberTextBox.NumberTextBox txtCartonNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn CAFBarcode;
        private System.Windows.Forms.DataGridViewTextBoxColumn MobileNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn CartonNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn FolderNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn FormNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn CustomerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn WarehouseID;
        private System.Windows.Forms.DataGridViewTextBoxColumn GivenTo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Reason;
        private System.Windows.Forms.DataGridViewTextBoxColumn GivenDate;
        private System.Windows.Forms.TextBox txtCAFBarcode;
    }
}
