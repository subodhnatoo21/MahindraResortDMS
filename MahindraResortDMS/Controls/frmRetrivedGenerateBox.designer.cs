namespace MahindraResortDMS.UI.Controls
{
    partial class frmRetrivedGenerateBox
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnCancle = new System.Windows.Forms.Button();
            this.btnSelect = new System.Windows.Forms.Button();
            this.lblMessage = new System.Windows.Forms.Label();
            this.btnNewCarton = new System.Windows.Forms.Button();
            this.cmbActiveBox = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // btnCancle
            // 
            this.btnCancle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancle.Location = new System.Drawing.Point(321, 69);
            this.btnCancle.Name = "btnCancle";
            this.btnCancle.Size = new System.Drawing.Size(90, 23);
            this.btnCancle.TabIndex = 7;
            this.btnCancle.Text = "&Cancel";
            this.btnCancle.UseVisualStyleBackColor = true;
            this.btnCancle.Click += new System.EventHandler(this.btnCancle_Click);
            // 
            // btnSelect
            // 
            this.btnSelect.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSelect.Location = new System.Drawing.Point(193, 69);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(88, 23);
            this.btnSelect.TabIndex = 6;
            this.btnSelect.Text = "&Select";
            this.btnSelect.UseVisualStyleBackColor = true;
            this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // lblMessage
            // 
            this.lblMessage.AutoSize = true;
            this.lblMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMessage.Location = new System.Drawing.Point(2, 5);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(128, 17);
            this.lblMessage.TabIndex = 4;
            this.lblMessage.Text = "Active Folder(s):";
            // 
            // btnNewCarton
            // 
            this.btnNewCarton.Enabled = false;
            this.btnNewCarton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNewCarton.Location = new System.Drawing.Point(41, 69);
            this.btnNewCarton.Name = "btnNewCarton";
            this.btnNewCarton.Size = new System.Drawing.Size(89, 23);
            this.btnNewCarton.TabIndex = 8;
            this.btnNewCarton.Text = "&New Carton";
            this.btnNewCarton.UseVisualStyleBackColor = true;
            this.btnNewCarton.Visible = false;
            // 
            // cmbActiveBox
            // 
            this.cmbActiveBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbActiveBox.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbActiveBox.FormattingEnabled = true;
            this.cmbActiveBox.Location = new System.Drawing.Point(5, 30);
            this.cmbActiveBox.Name = "cmbActiveBox";
            this.cmbActiveBox.Size = new System.Drawing.Size(572, 22);
            this.cmbActiveBox.TabIndex = 9;
            // 
            // frmRetrivedGenerateBox
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(603, 104);
            this.ControlBox = false;
            this.Controls.Add(this.cmbActiveBox);
            this.Controls.Add(this.btnNewCarton);
            this.Controls.Add(this.btnCancle);
            this.Controls.Add(this.btnSelect);
            this.Controls.Add(this.lblMessage);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmRetrivedGenerateBox";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Retrived Generated  Box";
            this.Load += new System.EventHandler(this.GenerateBox_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnCancle;
        private System.Windows.Forms.Button btnSelect;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Button btnNewCarton;
        private System.Windows.Forms.ComboBox cmbActiveBox;
    }
}