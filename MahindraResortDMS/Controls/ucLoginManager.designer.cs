namespace MahindraResortDMS.UI.Controls
{
    partial class ucLoginManager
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucLoginManager));
            this.pnlTop = new System.Windows.Forms.Panel();
            this.tsToolBox = new System.Windows.Forms.ToolStrip();
            this.tBoxTitle = new System.Windows.Forms.ToolStripLabel();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.pnlMiddle = new System.Windows.Forms.Panel();
            this.chkIP = new System.Windows.Forms.CheckBox();
            this.cmbIP = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.txtErrorMessage = new System.Windows.Forms.TextBox();
            this.lblLoginName = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtLoginName = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.tClose = new System.Windows.Forms.ToolStripButton();
            this.pnlTop.SuspendLayout();
            this.pnlMiddle.SuspendLayout();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.tsToolBox);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(250, 26);
            this.pnlTop.TabIndex = 7;
            // 
            // tsToolBox
            // 
            this.tsToolBox.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("tsToolBox.BackgroundImage")));
            this.tsToolBox.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tsToolBox.Location = new System.Drawing.Point(0, 0);
            this.tsToolBox.Name = "tsToolBox";
            this.tsToolBox.Size = new System.Drawing.Size(250, 25);
            this.tsToolBox.TabIndex = 66;
            this.tsToolBox.Text = "toolStrip1";
            // 
            // tBoxTitle
            // 
            this.tBoxTitle.AutoSize = false;
            this.tBoxTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tBoxTitle.Margin = new System.Windows.Forms.Padding(10, 1, 0, 2);
            this.tBoxTitle.Name = "tBoxTitle";
            this.tBoxTitle.Size = new System.Drawing.Size(150, 22);
            this.tBoxTitle.Text = "Login";
            this.tBoxTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlBottom
            // 
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 525);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(250, 25);
            this.pnlBottom.TabIndex = 8;
            // 
            // pnlMiddle
            // 
            this.pnlMiddle.AutoScroll = true;
            this.pnlMiddle.Controls.Add(this.chkIP);
            this.pnlMiddle.Controls.Add(this.cmbIP);
            this.pnlMiddle.Controls.Add(this.label1);
            this.pnlMiddle.Controls.Add(this.panelButtons);
            this.pnlMiddle.Controls.Add(this.txtErrorMessage);
            this.pnlMiddle.Controls.Add(this.lblLoginName);
            this.pnlMiddle.Controls.Add(this.lblPassword);
            this.pnlMiddle.Controls.Add(this.txtLoginName);
            this.pnlMiddle.Controls.Add(this.txtPassword);
            this.pnlMiddle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMiddle.Location = new System.Drawing.Point(0, 26);
            this.pnlMiddle.Name = "pnlMiddle";
            this.pnlMiddle.Size = new System.Drawing.Size(250, 499);
            this.pnlMiddle.TabIndex = 9;
            this.pnlMiddle.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMiddle_Paint);
            // 
            // chkIP
            // 
            this.chkIP.AutoSize = true;
            this.chkIP.Enabled = false;
            this.chkIP.Location = new System.Drawing.Point(21, 246);
            this.chkIP.Name = "chkIP";
            this.chkIP.Size = new System.Drawing.Size(143, 17);
            this.chkIP.TabIndex = 19;
            this.chkIP.Text = "Change Connection Link";
            this.chkIP.UseVisualStyleBackColor = true;
            this.chkIP.Visible = false;
            this.chkIP.CheckedChanged += new System.EventHandler(this.chkIP_CheckedChanged);
            // 
            // cmbIP
            // 
            this.cmbIP.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbIP.FormattingEnabled = true;
            this.cmbIP.Items.AddRange(new object[] {
            "IP1",
            "IP2"});
            this.cmbIP.Location = new System.Drawing.Point(87, 272);
            this.cmbIP.Name = "cmbIP";
            this.cmbIP.Size = new System.Drawing.Size(47, 21);
            this.cmbIP.TabIndex = 18;
            this.cmbIP.Visible = false;
            this.cmbIP.SelectedIndexChanged += new System.EventHandler(this.cmbIP_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(18, 276);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 13);
            this.label1.TabIndex = 17;
            this.label1.Text = "Select IP :";
            this.label1.Visible = false;
            // 
            // panelButtons
            // 
            this.panelButtons.Controls.Add(this.btnLogin);
            this.panelButtons.Controls.Add(this.btnClear);
            this.panelButtons.Location = new System.Drawing.Point(7, 149);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(213, 54);
            this.panelButtons.TabIndex = 9;
            // 
            // btnLogin
            // 
            this.btnLogin.Location = new System.Drawing.Point(12, 16);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(95, 23);
            this.btnLogin.TabIndex = 9;
            this.btnLogin.Text = "&Login";
            this.btnLogin.UseVisualStyleBackColor = true;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(113, 16);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(95, 23);
            this.btnClear.TabIndex = 10;
            this.btnClear.Text = "&Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // txtErrorMessage
            // 
            this.txtErrorMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(230)))), ((int)(((byte)(254)))));
            this.txtErrorMessage.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtErrorMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtErrorMessage.ForeColor = System.Drawing.Color.Red;
            this.txtErrorMessage.Location = new System.Drawing.Point(20, 203);
            this.txtErrorMessage.Multiline = true;
            this.txtErrorMessage.Name = "txtErrorMessage";
            this.txtErrorMessage.ReadOnly = true;
            this.txtErrorMessage.Size = new System.Drawing.Size(195, 28);
            this.txtErrorMessage.TabIndex = 13;
            // 
            // lblLoginName
            // 
            this.lblLoginName.AutoSize = true;
            this.lblLoginName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoginName.Location = new System.Drawing.Point(13, 36);
            this.lblLoginName.Name = "lblLoginName";
            this.lblLoginName.Size = new System.Drawing.Size(74, 13);
            this.lblLoginName.TabIndex = 12;
            this.lblLoginName.Text = "Login Name";
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPassword.Location = new System.Drawing.Point(13, 97);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(61, 13);
            this.lblPassword.TabIndex = 11;
            this.lblPassword.Text = "Password";
            // 
            // txtLoginName
            // 
            this.txtLoginName.Location = new System.Drawing.Point(16, 64);
            this.txtLoginName.Name = "txtLoginName";
            this.txtLoginName.Size = new System.Drawing.Size(195, 20);
            this.txtLoginName.TabIndex = 7;
            this.txtLoginName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtLoginName_KeyPress);
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(16, 123);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(195, 20);
            this.txtPassword.TabIndex = 8;
            this.txtPassword.TextChanged += new System.EventHandler(this.txtPassword_TextChanged);
            this.txtPassword.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPassword_KeyPress);
            // 
            // tClose
            // 
            this.tClose.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tClose.AutoSize = false;
            this.tClose.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tClose.Image = ((System.Drawing.Image)(resources.GetObject("tClose.Image")));
            this.tClose.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tClose.Name = "tClose";
            this.tClose.Size = new System.Drawing.Size(23, 22);
            this.tClose.Text = "Close";
            this.tClose.Visible = false;
            // 
            // ucLoginManager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMiddle);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlTop);
            this.Name = "ucLoginManager";
            this.Size = new System.Drawing.Size(250, 550);
            this.Load += new System.EventHandler(this.ucLoginManager_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlMiddle.ResumeLayout(false);
            this.pnlMiddle.PerformLayout();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Panel pnlMiddle;
        private System.Windows.Forms.Label lblLoginName;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtLoginName;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.ToolStripLabel tBoxTitle;
        private System.Windows.Forms.ToolStripButton tClose;
        public System.Windows.Forms.Button btnLogin;
        public System.Windows.Forms.Button btnClear;
        public System.Windows.Forms.TextBox txtErrorMessage;
        public System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.ToolStrip tsToolBox;
        private System.Windows.Forms.CheckBox chkIP;
        private System.Windows.Forms.ComboBox cmbIP;
        private System.Windows.Forms.Label label1;

    }
}