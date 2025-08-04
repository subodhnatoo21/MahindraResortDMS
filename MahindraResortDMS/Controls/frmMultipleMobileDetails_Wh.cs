using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
using System.Linq;
using System.Text;
using MahindraResortDMS.UI.Style;
using MahindraResortDMS.UI.Classes;

namespace MahindraResortDMS.UI.Controls
{

    public partial class frmMultipleMobileDetails_Wh : Form
    {
        List<ServiceRetrivedReceipt.STP_WarehouseRetrivalByMobileResult> IdeaList = new List<ServiceRetrivedReceipt.STP_WarehouseRetrivalByMobileResult>();

        //  int isBeforeDe = 0;

        /// <summary>
        /// Initializes a new instance of the <see cref="frmReceiptDetails"/> class.
        /// </summary>
        public frmMultipleMobileDetails_Wh()
        {
            InitializeComponent();
            Painter.Paint(this);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="frmReceiptDetails"/> class.
        /// </summary>
        /// <param name="lstReceipt">The LST receipt.</param>


        public frmMultipleMobileDetails_Wh(List<ServiceRetrivedReceipt.STP_WarehouseRetrivalByMobileResult> lstWhReceipt)
        {
            InitializeComponent();
            Painter.Paint(this);
            IdeaList = lstWhReceipt;
            dgvReceiptDetails.DataSource = null;
            dgvReceiptDetails.DataSource = IdeaList;
            this.DialogResult = DialogResult.Ignore;
        }


        /// <summary>
        /// Handles the Load event of the frmReceiptDetails control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void frmMultipleMobileDetails_Wh_Load(object sender, EventArgs e)
        {
            BindReceiptDetails();
        }

        /// <summary>
        /// Binds the receipt details.
        /// </summary>
        private void BindReceiptDetails()
        {
            dgvReceiptDetails.AutoGenerateColumns = false;
            //if (isBeforeDe == 1)
            //{
            dgvReceiptDetails.DataSource = IdeaList;
            //}
            //else
            //{
            //    dgvReceiptDetails.DataSource = ReceiptListAfterDe;
            //}
        }

        /// <summary>
        /// Handles the Click event of the btnYes control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void btnYes_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Yes;
            this.Dispose();
        }

        /// <summary>
        /// Handles the Click event of the btnNo control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void btnNo_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.No;
            this.Dispose();
        }
        List<ServiceRetrivedReceipt.STP_WarehouseRetrivalByMobileResult> objlstWhIdeaMainGlobal = new List<ServiceRetrivedReceipt.STP_WarehouseRetrivalByMobileResult>();

        private void dgvReceiptDetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // dgvReceiptDetails_CellContentClick(sender, e);
            ServiceRetrivedReceipt.STP_WarehouseRetrivalByMobileResult objtblWhIdeaMain = new ServiceRetrivedReceipt.STP_WarehouseRetrivalByMobileResult();
            if (dgvReceiptDetails.RowCount > 0)
            {
                foreach (DataGridViewRow item in dgvReceiptDetails.SelectedRows)
                {
                    if (Convert.ToInt32(item.Cells["IsRetrieved"].Value) == 1)
                    {
                        MessageBox.Show("This number is already Retrived", "Information", MessageBoxButtons.OK);
                        break;
                    }
                    if (Convert.ToInt32(item.Cells["CAFStatusID"].Value) != 1)
                    {
                        MessageBox.Show("Form Status is not Active but its Status: " + Convert.ToString(item.Cells["CAFStatus"].Value), "Information", MessageBoxButtons.OK);
                        break;
                    }

                    objtblWhIdeaMain.MobileNo = Convert.ToInt64(item.Cells["MobileNo"].Value);
                    objtblWhIdeaMain.WarehouseID = Convert.ToInt64(item.Cells["WarehouseID"].Value);
                    objtblWhIdeaMain.CAFBarcode = Convert.ToString(item.Cells["CAFBarcode"].Value);
                    objtblWhIdeaMain.WHFolderNo = Convert.ToInt64(item.Cells["WHFolderNo"].Value);
                    objtblWhIdeaMain.WHFormNo = Convert.ToInt64(item.Cells["WHFormNo"].Value);
                    objtblWhIdeaMain.WHCartonNo = Convert.ToInt64(item.Cells["WHCartonNo"].Value);
                    objtblWhIdeaMain.CustomerName = Convert.ToString(item.Cells["CustomerName"].Value);
                    objlstWhIdeaMainGlobal.Add(objtblWhIdeaMain);
                    break;
                }
                Global.objlstWhIdeaMainGlobal = objlstWhIdeaMainGlobal;
                this.Close();
            }
            else
            {
                Global.objlstWhIdeaMainGlobal = null;
            }
        }


    }
}
