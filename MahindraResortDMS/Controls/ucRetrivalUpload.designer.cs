namespace MahindraResortDMS.UI.Controls
{
    partial class ucRetrivalUpload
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucRetrivalUpload));
            this.grbUploadData = new System.Windows.Forms.GroupBox();
            this.lblGivenTo = new System.Windows.Forms.Label();
            this.lblReasonForRetrival = new System.Windows.Forms.Label();
            this.txtResonForRetrival = new System.Windows.Forms.TextBox();
            this.lblTotalRecords = new System.Windows.Forms.Label();
            this.txtGivenTo = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpRetrivalDate = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.lbDownloadStandardFormat = new System.Windows.Forms.LinkLabel();
            this.tsTimeElapsed = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.btnUpload = new System.Windows.Forms.Button();
            this.txtUploadFileName = new System.Windows.Forms.TextBox();
            this.btnBrowes = new System.Windows.Forms.Button();
            this.openExcelFile = new System.Windows.Forms.OpenFileDialog();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.tsToolBox = new System.Windows.Forms.ToolStrip();
            this.tClose = new System.Windows.Forms.ToolStripButton();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.grbUploadData.SuspendLayout();
            this.tsToolBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // grbUploadData
            // 
            this.grbUploadData.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.grbUploadData.Controls.Add(this.lblGivenTo);
            this.grbUploadData.Controls.Add(this.lblReasonForRetrival);
            this.grbUploadData.Controls.Add(this.txtResonForRetrival);
            this.grbUploadData.Controls.Add(this.lblTotalRecords);
            this.grbUploadData.Controls.Add(this.txtGivenTo);
            this.grbUploadData.Controls.Add(this.label2);
            this.grbUploadData.Controls.Add(this.dtpRetrivalDate);
            this.grbUploadData.Controls.Add(this.label1);
            this.grbUploadData.Controls.Add(this.lbDownloadStandardFormat);
            this.grbUploadData.Controls.Add(this.tsTimeElapsed);
            this.grbUploadData.Controls.Add(this.progressBar1);
            this.grbUploadData.Controls.Add(this.btnUpload);
            this.grbUploadData.Controls.Add(this.txtUploadFileName);
            this.grbUploadData.Controls.Add(this.btnBrowes);
            this.grbUploadData.Location = new System.Drawing.Point(14, 71);
            this.grbUploadData.Name = "grbUploadData";
            this.grbUploadData.Size = new System.Drawing.Size(651, 345);
            this.grbUploadData.TabIndex = 0;
            this.grbUploadData.TabStop = false;
            // 
            // lblGivenTo
            // 
            this.lblGivenTo.AutoSize = true;
            this.lblGivenTo.Location = new System.Drawing.Point(66, 123);
            this.lblGivenTo.Name = "lblGivenTo";
            this.lblGivenTo.Size = new System.Drawing.Size(61, 13);
            this.lblGivenTo.TabIndex = 69;
            this.lblGivenTo.Text = "Given To* :";
            // 
            // lblReasonForRetrival
            // 
            this.lblReasonForRetrival.AutoSize = true;
            this.lblReasonForRetrival.Location = new System.Drawing.Point(19, 163);
            this.lblReasonForRetrival.Name = "lblReasonForRetrival";
            this.lblReasonForRetrival.Size = new System.Drawing.Size(108, 13);
            this.lblReasonForRetrival.TabIndex = 68;
            this.lblReasonForRetrival.Text = "Reason for Retrival* :";
            // 
            // txtResonForRetrival
            // 
            this.txtResonForRetrival.Location = new System.Drawing.Point(178, 152);
            this.txtResonForRetrival.MaxLength = 200;
            this.txtResonForRetrival.Multiline = true;
            this.txtResonForRetrival.Name = "txtResonForRetrival";
            this.txtResonForRetrival.Size = new System.Drawing.Size(380, 52);
            this.txtResonForRetrival.TabIndex = 5;
            // 
            // lblTotalRecords
            // 
            this.lblTotalRecords.AutoSize = true;
            this.lblTotalRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalRecords.Location = new System.Drawing.Point(40, 306);
            this.lblTotalRecords.Name = "lblTotalRecords";
            this.lblTotalRecords.Size = new System.Drawing.Size(15, 13);
            this.lblTotalRecords.TabIndex = 67;
            this.lblTotalRecords.Text = "--";
            // 
            // txtGivenTo
            // 
            this.txtGivenTo.Location = new System.Drawing.Point(178, 116);
            this.txtGivenTo.MaxLength = 100;
            this.txtGivenTo.Name = "txtGivenTo";
            this.txtGivenTo.Size = new System.Drawing.Size(380, 20);
            this.txtGivenTo.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(52, 46);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Retrival Date :";
            // 
            // dtpRetrivalDate
            // 
            this.dtpRetrivalDate.CustomFormat = "dd-MMM-yyyy";
            this.dtpRetrivalDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpRetrivalDate.Location = new System.Drawing.Point(178, 42);
            this.dtpRetrivalDate.Name = "dtpRetrivalDate";
            this.dtpRetrivalDate.Size = new System.Drawing.Size(132, 20);
            this.dtpRetrivalDate.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(63, 80);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "File Name* :";
            // 
            // lbDownloadStandardFormat
            // 
            this.lbDownloadStandardFormat.AutoSize = true;
            this.lbDownloadStandardFormat.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDownloadStandardFormat.Location = new System.Drawing.Point(58, 16);
            this.lbDownloadStandardFormat.Name = "lbDownloadStandardFormat";
            this.lbDownloadStandardFormat.Size = new System.Drawing.Size(187, 15);
            this.lbDownloadStandardFormat.TabIndex = 0;
            this.lbDownloadStandardFormat.TabStop = true;
            this.lbDownloadStandardFormat.Text = "Download Standard .XLS Format";
            this.lbDownloadStandardFormat.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lbDownloadStandardFormat_LinkClicked);
            // 
            // tsTimeElapsed
            // 
            this.tsTimeElapsed.AutoSize = true;
            this.tsTimeElapsed.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsTimeElapsed.Location = new System.Drawing.Point(412, 307);
            this.tsTimeElapsed.Name = "tsTimeElapsed";
            this.tsTimeElapsed.Size = new System.Drawing.Size(0, 13);
            this.tsTimeElapsed.TabIndex = 9;
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(22, 271);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(614, 13);
            this.progressBar1.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progressBar1.TabIndex = 8;
            this.progressBar1.Visible = false;
            // 
            // btnUpload
            // 
            this.btnUpload.Location = new System.Drawing.Point(262, 229);
            this.btnUpload.Name = "btnUpload";
            this.btnUpload.Size = new System.Drawing.Size(104, 26);
            this.btnUpload.TabIndex = 6;
            this.btnUpload.Text = "Upload";
            this.btnUpload.UseVisualStyleBackColor = true;
            this.btnUpload.Click += new System.EventHandler(this.btnUpload_Click);
            // 
            // txtUploadFileName
            // 
            this.txtUploadFileName.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtUploadFileName.Location = new System.Drawing.Point(178, 77);
            this.txtUploadFileName.Name = "txtUploadFileName";
            this.txtUploadFileName.ReadOnly = true;
            this.txtUploadFileName.Size = new System.Drawing.Size(379, 20);
            this.txtUploadFileName.TabIndex = 1;
            // 
            // btnBrowes
            // 
            this.btnBrowes.Location = new System.Drawing.Point(570, 75);
            this.btnBrowes.Name = "btnBrowes";
            this.btnBrowes.Size = new System.Drawing.Size(75, 23);
            this.btnBrowes.TabIndex = 3;
            this.btnBrowes.Text = "Browse";
            this.btnBrowes.UseVisualStyleBackColor = true;
            this.btnBrowes.Click += new System.EventHandler(this.btnBrowes_Click);
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.WorkerSupportsCancellation = true;
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            this.backgroundWorker1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorker1_RunWorkerCompleted);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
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
            this.tsToolBox.Size = new System.Drawing.Size(685, 25);
            this.tsToolBox.TabIndex = 63;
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
            this.toolStripLabel1.Text = "Retrival Upload";
            // 
            // ucRetrivalUpload
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tsToolBox);
            this.Controls.Add(this.grbUploadData);
            this.Name = "ucRetrivalUpload";
            this.Size = new System.Drawing.Size(685, 428);
            this.Load += new System.EventHandler(this.ucUploadSkyMail_Load);
            this.grbUploadData.ResumeLayout(false);
            this.grbUploadData.PerformLayout();
            this.tsToolBox.ResumeLayout(false);
            this.tsToolBox.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grbUploadData;
        private System.Windows.Forms.TextBox txtUploadFileName;
        private System.Windows.Forms.Button btnBrowes;
        private System.Windows.Forms.OpenFileDialog openExcelFile;
        private System.Windows.Forms.Button btnUpload;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.ToolStrip tsToolBox;
        private System.Windows.Forms.ToolStripButton tClose;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.LinkLabel lbDownloadStandardFormat;
        private System.Windows.Forms.Label tsTimeElapsed;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpRetrivalDate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTotalRecords;
        internal System.Windows.Forms.TextBox txtGivenTo;
        internal System.Windows.Forms.TextBox txtResonForRetrival;
        internal System.Windows.Forms.Label lblReasonForRetrival;
        internal System.Windows.Forms.Label lblGivenTo;
    }
}
