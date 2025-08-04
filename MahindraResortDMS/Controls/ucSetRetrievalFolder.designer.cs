namespace MahindraResortDMS.UI.Controls
{
    partial class ucSetRetrievalFolder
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucSetRetrievalFolder));
            this.gbmain = new System.Windows.Forms.GroupBox();
            this.btnSetBox = new System.Windows.Forms.Button();
            this.btnCancle = new System.Windows.Forms.Button();
            this.dataGridViewOfDs = new System.Windows.Forms.DataGridView();
            this.lblMessage = new System.Windows.Forms.Label();
            this.tsToolBox = new System.Windows.Forms.ToolStrip();
            this.tClose = new System.Windows.Forms.ToolStripButton();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.CartonNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FolderNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FormNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RetriviedBoxID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gbmain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOfDs)).BeginInit();
            this.tsToolBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbmain
            // 
            this.gbmain.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.gbmain.Controls.Add(this.btnSetBox);
            this.gbmain.Controls.Add(this.btnCancle);
            this.gbmain.Controls.Add(this.dataGridViewOfDs);
            this.gbmain.Controls.Add(this.lblMessage);
            this.gbmain.Font = new System.Drawing.Font("Verdana", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbmain.Location = new System.Drawing.Point(15, 26);
            this.gbmain.Name = "gbmain";
            this.gbmain.Size = new System.Drawing.Size(526, 318);
            this.gbmain.TabIndex = 64;
            this.gbmain.TabStop = false;
            // 
            // btnSetBox
            // 
            this.btnSetBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSetBox.Location = new System.Drawing.Point(170, 285);
            this.btnSetBox.Name = "btnSetBox";
            this.btnSetBox.Size = new System.Drawing.Size(80, 22);
            this.btnSetBox.TabIndex = 4;
            this.btnSetBox.Text = "&Set Folder";
            this.btnSetBox.UseVisualStyleBackColor = true;
            this.btnSetBox.Click += new System.EventHandler(this.btnSetBox_Click);
            // 
            // btnCancle
            // 
            this.btnCancle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancle.Location = new System.Drawing.Point(272, 285);
            this.btnCancle.Name = "btnCancle";
            this.btnCancle.Size = new System.Drawing.Size(75, 22);
            this.btnCancle.TabIndex = 6;
            this.btnCancle.Text = "Exit";
            this.btnCancle.UseVisualStyleBackColor = true;
            this.btnCancle.Click += new System.EventHandler(this.btnCancle_Click);
            // 
            // dataGridViewOfDs
            // 
            this.dataGridViewOfDs.AllowUserToAddRows = false;
            this.dataGridViewOfDs.AllowUserToDeleteRows = false;
            this.dataGridViewOfDs.AllowUserToResizeColumns = false;
            this.dataGridViewOfDs.AllowUserToResizeRows = false;
            this.dataGridViewOfDs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewOfDs.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dataGridViewOfDs.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.CartonNo,
            this.FolderNo,
            this.FormNo,
            this.Status,
            this.RetriviedBoxID});
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Verdana", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewOfDs.DefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridViewOfDs.Location = new System.Drawing.Point(19, 38);
            this.dataGridViewOfDs.MultiSelect = false;
            this.dataGridViewOfDs.Name = "dataGridViewOfDs";
            this.dataGridViewOfDs.ReadOnly = true;
            this.dataGridViewOfDs.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dataGridViewOfDs.RowHeadersVisible = false;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewOfDs.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridViewOfDs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewOfDs.Size = new System.Drawing.Size(482, 239);
            this.dataGridViewOfDs.TabIndex = 3;
            // 
            // lblMessage
            // 
            this.lblMessage.AutoSize = true;
            this.lblMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMessage.Location = new System.Drawing.Point(16, 14);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(115, 16);
            this.lblMessage.TabIndex = 2;
            this.lblMessage.Text = "InActive Folder(s):";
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
            this.tsToolBox.Size = new System.Drawing.Size(564, 25);
            this.tsToolBox.TabIndex = 67;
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
            this.toolStripLabel1.Size = new System.Drawing.Size(119, 22);
            this.toolStripLabel1.Text = "Set Retrieval Folder";
            // 
            // CartonNo
            // 
            this.CartonNo.DataPropertyName = "CartonNo";
            this.CartonNo.HeaderText = "Carton No";
            this.CartonNo.Name = "CartonNo";
            this.CartonNo.ReadOnly = true;
            // 
            // FolderNo
            // 
            this.FolderNo.DataPropertyName = "FolderNo";
            this.FolderNo.HeaderText = "Folder No";
            this.FolderNo.Name = "FolderNo";
            this.FolderNo.ReadOnly = true;
            // 
            // FormNo
            // 
            this.FormNo.DataPropertyName = "FormNo";
            this.FormNo.HeaderText = "Form No";
            this.FormNo.Name = "FormNo";
            this.FormNo.ReadOnly = true;
            // 
            // Status
            // 
            this.Status.DataPropertyName = "Status";
            this.Status.HeaderText = "Status";
            this.Status.Name = "Status";
            this.Status.ReadOnly = true;
            // 
            // RetriviedBoxID
            // 
            this.RetriviedBoxID.DataPropertyName = "RetriviedBoxID";
            this.RetriviedBoxID.HeaderText = "WarehouseBoxID";
            this.RetriviedBoxID.Name = "RetriviedBoxID";
            this.RetriviedBoxID.ReadOnly = true;
            this.RetriviedBoxID.Visible = false;
            // 
            // ucSetRetrievalFolder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tsToolBox);
            this.Controls.Add(this.gbmain);
            this.Name = "ucSetRetrievalFolder";
            this.Size = new System.Drawing.Size(564, 358);
            this.Load += new System.EventHandler(this.ucSetReceiptFolder_Load);
            this.gbmain.ResumeLayout(false);
            this.gbmain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOfDs)).EndInit();
            this.tsToolBox.ResumeLayout(false);
            this.tsToolBox.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbmain;
        private System.Windows.Forms.Button btnSetBox;
        private System.Windows.Forms.Button btnCancle;
        public System.Windows.Forms.DataGridView dataGridViewOfDs;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.ToolStrip tsToolBox;
        private System.Windows.Forms.ToolStripButton tClose;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.DataGridViewTextBoxColumn CartonNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn FolderNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn FormNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Status;
        private System.Windows.Forms.DataGridViewTextBoxColumn RetriviedBoxID;
    }
}
