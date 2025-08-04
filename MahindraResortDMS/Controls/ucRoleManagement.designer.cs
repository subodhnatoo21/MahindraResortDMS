namespace MahindraResortDMS.UI.Controls
{
    partial class ucRoleManagement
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucRoleManagement));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tsToolBoxUsr = new System.Windows.Forms.ToolStrip();
            this.tClose = new System.Windows.Forms.ToolStripButton();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.pnlUSR = new System.Windows.Forms.Panel();
            this.groupbox1 = new System.Windows.Forms.GroupBox();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.grdMenu = new System.Windows.Forms.DataGridView();
            this.chkSelectAll = new System.Windows.Forms.CheckBox();
            this.cmbRoleName = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tsToolBoxUsr.SuspendLayout();
            this.pnlUSR.SuspendLayout();
            this.groupbox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdMenu)).BeginInit();
            this.SuspendLayout();
            // 
            // tsToolBoxUsr
            // 
            this.tsToolBoxUsr.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("tsToolBoxUsr.BackgroundImage")));
            this.tsToolBoxUsr.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tsToolBoxUsr.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tClose,
            this.toolStripLabel1});
            this.tsToolBoxUsr.Location = new System.Drawing.Point(0, 0);
            this.tsToolBoxUsr.Name = "tsToolBoxUsr";
            this.tsToolBoxUsr.Size = new System.Drawing.Size(544, 25);
            this.tsToolBoxUsr.TabIndex = 66;
            this.tsToolBoxUsr.Text = "toolStrip1";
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
            this.toolStripLabel1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.toolStripLabel1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(110, 22);
            this.toolStripLabel1.Text = "Role Management";
            // 
            // pnlUSR
            // 
            this.pnlUSR.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pnlUSR.Controls.Add(this.groupbox1);
            this.pnlUSR.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.pnlUSR.Location = new System.Drawing.Point(3, 28);
            this.pnlUSR.Name = "pnlUSR";
            this.pnlUSR.Size = new System.Drawing.Size(531, 476);
            this.pnlUSR.TabIndex = 66;
            // 
            // groupbox1
            // 
            this.groupbox1.Controls.Add(this.btnExit);
            this.groupbox1.Controls.Add(this.btnSave);
            this.groupbox1.Controls.Add(this.groupBox2);
            this.groupbox1.Controls.Add(this.chkSelectAll);
            this.groupbox1.Controls.Add(this.cmbRoleName);
            this.groupbox1.Controls.Add(this.label2);
            this.groupbox1.Font = new System.Drawing.Font("Verdana", 9F);
            this.groupbox1.Location = new System.Drawing.Point(18, 14);
            this.groupbox1.Name = "groupbox1";
            this.groupbox1.Size = new System.Drawing.Size(495, 462);
            this.groupbox1.TabIndex = 0;
            this.groupbox1.TabStop = false;
            this.groupbox1.Text = "Role Management";
            // 
            // btnExit
            // 
            this.btnExit.Font = new System.Drawing.Font("Verdana", 9F);
            this.btnExit.Location = new System.Drawing.Point(238, 416);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(85, 25);
            this.btnExit.TabIndex = 7;
            this.btnExit.Text = "E&xit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Verdana", 9F);
            this.btnSave.Location = new System.Drawing.Point(136, 415);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(85, 25);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "&Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.grdMenu);
            this.groupBox2.Location = new System.Drawing.Point(16, 57);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(463, 348);
            this.groupBox2.TabIndex = 5;
            this.groupBox2.TabStop = false;
            // 
            // grdMenu
            // 
            this.grdMenu.AllowUserToAddRows = false;
            this.grdMenu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Verdana", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grdMenu.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.grdMenu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdMenu.Location = new System.Drawing.Point(6, 19);
            this.grdMenu.MultiSelect = false;
            this.grdMenu.Name = "grdMenu";
            this.grdMenu.RowHeadersVisible = false;
            this.grdMenu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdMenu.Size = new System.Drawing.Size(451, 323);
            this.grdMenu.TabIndex = 0;
            // 
            // chkSelectAll
            // 
            this.chkSelectAll.AutoSize = true;
            this.chkSelectAll.Location = new System.Drawing.Point(370, 15);
            this.chkSelectAll.Name = "chkSelectAll";
            this.chkSelectAll.Size = new System.Drawing.Size(82, 18);
            this.chkSelectAll.TabIndex = 9;
            this.chkSelectAll.Text = "Select All";
            this.chkSelectAll.UseVisualStyleBackColor = true;
            this.chkSelectAll.CheckedChanged += new System.EventHandler(this.chkSelectAll_CheckedChanged);
            // 
            // cmbRoleName
            // 
            this.cmbRoleName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRoleName.FormattingEnabled = true;
            this.cmbRoleName.Location = new System.Drawing.Point(189, 13);
            this.cmbRoleName.Name = "cmbRoleName";
            this.cmbRoleName.Size = new System.Drawing.Size(146, 22);
            this.cmbRoleName.TabIndex = 4;
            this.cmbRoleName.SelectedIndexChanged += new System.EventHandler(this.cmbUserName_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(114, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 14);
            this.label2.TabIndex = 1;
            this.label2.Text = "Role Name";
            // 
            // ucRoleManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlUSR);
            this.Controls.Add(this.tsToolBoxUsr);
            this.Name = "ucRoleManagement";
            this.Size = new System.Drawing.Size(544, 495);
            this.Load += new System.EventHandler(this.ucRoleManag_Load);
            this.tsToolBoxUsr.ResumeLayout(false);
            this.tsToolBoxUsr.PerformLayout();
            this.pnlUSR.ResumeLayout(false);
            this.groupbox1.ResumeLayout(false);
            this.groupbox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdMenu)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip tsToolBoxUsr;
        private System.Windows.Forms.ToolStripButton tClose;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.Panel pnlUSR;
        private System.Windows.Forms.GroupBox groupbox1;
        private System.Windows.Forms.CheckBox chkSelectAll;
        private System.Windows.Forms.ComboBox cmbRoleName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox2;
        public System.Windows.Forms.DataGridView grdMenu;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnExit;

    }
}
