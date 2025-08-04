using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using MahindraResortDMS.UI.ServiceRetrivedReceipt;
using MahindraResortDMS.UI.Style;
using MahindraResortDMS.UI.Classes;

namespace MahindraResortDMS.UI.Controls
{
    public partial class frmRetrivedGenerateBox : Form
    {
        wsRetrivedReceiptSoapClient wsAcceptClient = new wsRetrivedReceiptSoapClient();
        List<V_RetrivedBox> BoxList = new List<V_RetrivedBox>();
        public frmRetrivedGenerateBox(List<V_RetrivedBox> recpt)
        {
            InitializeComponent();
            if (recpt.Count > 0)
            {
                ////if one of the folder contains form no equal to  Zero then New Carton is not allowed
                foreach (V_RetrivedBox item in recpt)
                {
                    if (item.FormNo == 0)
                    {
                        btnNewCarton.Enabled = false;
                    }
                    else
                    {
                        btnNewCarton.Enabled = true;
                    }
                }
            }
            else
            {
                btnNewCarton.Enabled = true;
            }
            cmbActiveBox.DataSource = recpt;
            cmbActiveBox.DisplayMember = "Display";
            cmbActiveBox.ValueMember = "RetriviedBoxID";
            BoxList = recpt;
            Painter.Paint(this);
        }
        //public GenerateBox()
        //{ }
        /// <summary>
        /// Handles the Load event of the GenerateBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void GenerateBox_Load(object sender, EventArgs e)
        {
            if (BoxList.Count == 0)
            {
                btnSelect.Enabled = false;
                MessageBox.Show("No Active Folders are Present,Click on OK if you want to proceed");
            }
            else
            {
                cmbActiveBox.SelectedIndex = 0;
                cmbActiveBox.Focus();
            }
        }

        /// <summary>
        /// Handles the Click event of the btnCancle control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void btnCancle_Click(object sender, EventArgs e)
        {
            Global.R_FolderNo = 0;
            Global.R_FormNo = 0;
            Global.R_CatronNo = 0;
            this.Dispose();
        }

        /// <summary>
        /// Handles the Click event of the btnSelect control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void btnSelect_Click(object sender, EventArgs e)
        {

            V_RetrivedBox s = (from c in BoxList
                               where c.RetriviedBoxID == Convert.ToInt32(cmbActiveBox.SelectedValue)
                               select c).FirstOrDefault();
            if (s != null)
            {
                if (wsAcceptClient.CheckFolderIsOpen(Convert.ToInt64(s.CartonNo), Convert.ToInt64(s.FolderNo)))
                {
                    MessageBox.Show("This folder is already Open,Please select another folder", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    BindCombo();
                    return;
                }
                Global.R_FolderNo = Convert.ToInt64(s.FolderNo);
                Global.R_FormNo = Convert.ToInt64(s.FormNo) + 1;
                Global.R_CatronNo = Convert.ToInt64(s.CartonNo);
            }
            else
            {
                Global.R_FolderNo = 0;
                Global.R_FormNo = 0;
                Global.R_CatronNo = 0;
            }
            this.Close();
            this.Dispose();
            this.DialogResult = DialogResult.OK;

        }

        /// <summary>
        /// Binds the combo.
        /// </summary>
        private void BindCombo()
        {
            BoxList = new List<V_RetrivedBox>();
            BoxList = wsAcceptClient.GetAllopenBox().ToList();
            cmbActiveBox.DataSource = BoxList;
            cmbActiveBox.DisplayMember = "Display";
            cmbActiveBox.ValueMember = "RetriviedBoxID";
        }
    }
}