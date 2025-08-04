namespace MahindraResortDMS.UI.Controls
{
    partial class ucGenerateWarehouseRetrivedCarton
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucGenerateWarehouseRetrivedCarton));
            this.gbMain = new System.Windows.Forms.GroupBox();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnNewCarton = new System.Windows.Forms.Button();
            this.dataGridViewOfDs = new System.Windows.Forms.DataGridView();
            this.CartonNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BoxNO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FileNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tsToolBox = new System.Windows.Forms.ToolStrip();
            this.tClose = new System.Windows.Forms.ToolStripButton();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.gbMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOfDs)).BeginInit();
            this.tsToolBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbMain
            // 
            this.gbMain.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.gbMain.Controls.Add(this.btnExit);
            this.gbMain.Controls.Add(this.btnReset);
            this.gbMain.Controls.Add(this.btnNewCarton);
            this.gbMain.Controls.Add(this.dataGridViewOfDs);
            this.gbMain.Location = new System.Drawing.Point(13, 28);
            this.gbMain.Name = "gbMain";
            this.gbMain.Size = new System.Drawing.Size(488, 470);
            this.gbMain.TabIndex = 1;
            this.gbMain.TabStop = false;
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(194, 430);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 23);
            this.btnExit.TabIndex = 1;
            this.btnExit.Text = "E&xit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(45, 430);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(75, 23);
            this.btnReset.TabIndex = 10;
            this.btnReset.TabStop = false;
            this.btnReset.Text = "&Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Visible = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnNewCarton
            // 
            this.btnNewCarton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNewCarton.Location = new System.Drawing.Point(194, 19);
            this.btnNewCarton.Name = "btnNewCarton";
            this.btnNewCarton.Size = new System.Drawing.Size(91, 23);
            this.btnNewCarton.TabIndex = 0;
            this.btnNewCarton.Text = "&New Carton";
            this.btnNewCarton.UseVisualStyleBackColor = true;
            this.btnNewCarton.Click += new System.EventHandler(this.btnNewCarton_Click);
            // 
            // dataGridViewOfDs
            // 
            this.dataGridViewOfDs.AllowUserToAddRows = false;
            this.dataGridViewOfDs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewOfDs.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.CartonNo,
            this.BoxNO,
            this.FileNo,
            this.id});
            this.dataGridViewOfDs.Location = new System.Drawing.Point(17, 59);
            this.dataGridViewOfDs.MultiSelect = false;
            this.dataGridViewOfDs.Name = "dataGridViewOfDs";
            this.dataGridViewOfDs.ReadOnly = true;
            this.dataGridViewOfDs.RowHeadersVisible = false;
            this.dataGridViewOfDs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewOfDs.Size = new System.Drawing.Size(455, 365);
            this.dataGridViewOfDs.TabIndex = 4;
            this.dataGridViewOfDs.TabStop = false;
            // 
            // CartonNo
            // 
            this.CartonNo.DataPropertyName = "CartonNo";
            this.CartonNo.HeaderText = "Carton No.";
            this.CartonNo.Name = "CartonNo";
            this.CartonNo.ReadOnly = true;
            // 
            // BoxNO
            // 
            this.BoxNO.DataPropertyName = "FolderNo";
            this.BoxNO.HeaderText = "Folder No.";
            this.BoxNO.Name = "BoxNO";
            this.BoxNO.ReadOnly = true;
            // 
            // FileNo
            // 
            this.FileNo.DataPropertyName = "FormNo";
            this.FileNo.HeaderText = "Form No";
            this.FileNo.Name = "FileNo";
            this.FileNo.ReadOnly = true;
            // 
            // id
            // 
            this.id.DataPropertyName = "ReceiptBoxID";
            this.id.HeaderText = "id";
            this.id.Name = "id";
            this.id.ReadOnly = true;
            this.id.Visible = false;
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
            this.tsToolBox.Size = new System.Drawing.Size(546, 25);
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
            this.toolStripLabel1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.toolStripLabel1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(159, 22);
            this.toolStripLabel1.Text = "Generate Retrived Cartons";
            // 
            // ucGenerateWarehouseRetrivedCarton
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gbMain);
            this.Controls.Add(this.tsToolBox);
            this.Name = "ucGenerateWarehouseRetrivedCarton";
            this.Size = new System.Drawing.Size(546, 512);
            this.Load += new System.EventHandler(this.ucGenerateWarehouseRetrivedCarton_Load);
            this.gbMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOfDs)).EndInit();
            this.tsToolBox.ResumeLayout(false);
            this.tsToolBox.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbMain;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnNewCarton;
        public System.Windows.Forms.DataGridView dataGridViewOfDs;
        private System.Windows.Forms.DataGridViewTextBoxColumn CartonNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn BoxNO;
        private System.Windows.Forms.DataGridViewTextBoxColumn FileNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn id;
        private System.Windows.Forms.ToolStrip tsToolBox;
        private System.Windows.Forms.ToolStripButton tClose;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
    }
}
