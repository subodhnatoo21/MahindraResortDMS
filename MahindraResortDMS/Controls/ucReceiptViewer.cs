using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MahindraResortDMS.UI.Style;
using MahindraResortDMS.UI.ServicewsWarehouseReceiptViewer;


namespace MahindraResortDMS.UI.Controls
{
    public partial class ucReceiptViewer : UserControl
    {
        public ucReceiptViewer()
        {
            InitializeComponent();
            Painter.Paint(this);
        }
        wsWarehouseReceiptViewerSoapClient wsClient = new wsWarehouseReceiptViewerSoapClient();
        List<STP_GetWarehouseDetailsResult> listWarehouseReceipt = new List<STP_GetWarehouseDetailsResult>();
        List<STP_Viewer_GetInwardDetailsResult> listInwardDetails = new List<STP_Viewer_GetInwardDetailsResult>();
        List<STP_GetChurnDumpDetailsResult> listChurnDumpDetails = new List<STP_GetChurnDumpDetailsResult>();
        List<STP_GetManualWarehouseDetailsResult> listManualWarehouseReceipt = new List<STP_GetManualWarehouseDetailsResult>();

        private void tClose_Click(object sender, EventArgs e)
        {
            // this.Dispose();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        /// <summary>
        /// Handles Load event of user Control
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ucRoleMaster_Load(object sender, EventArgs e)
        {
            txtCAFBarcode.Focus();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        //private void txtRoleName_KeyPress(object sender, KeyPressEventArgs e)
        //{
        //    e.Handled = !(char.IsLetter(e.KeyChar) || e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Space);
        //    //e.KeyChar = Convert.ToChar(Convert.ToString(e.KeyChar).ToUpper());
        //}


        private void btnReset_Click(object sender, EventArgs e)
        {
            txtCAFBarcode.Text = string.Empty;
            txtMobileNo.Text = string.Empty;

            listChurnDumpDetails = new List<STP_GetChurnDumpDetailsResult>();
            dgvChurnDetails.AutoGenerateColumns = false;
            dgvChurnDetails.DataSource = listChurnDumpDetails;

            listInwardDetails = new List<STP_Viewer_GetInwardDetailsResult>();
            dgvInwardDetails.AutoGenerateColumns = false;
            dgvInwardDetails.DataSource = listInwardDetails;

            listWarehouseReceipt = new List<STP_GetWarehouseDetailsResult>();
            dgvWarehouseReceiptDetails.AutoGenerateColumns = false;
            dgvWarehouseReceiptDetails.DataSource = listWarehouseReceipt;

            listManualWarehouseReceipt = new List<STP_GetManualWarehouseDetailsResult>();
            dgvManualReceiptDetails.AutoGenerateColumns = false;
            dgvManualReceiptDetails.DataSource = listManualWarehouseReceipt;

            txtCAFBarcode.Focus();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if(txtCAFBarcode.Text == string.Empty && txtMobileNo.Text == string.Empty)
                {
                    MessageBox.Show("Enter the CAF Barcode or Mobile No.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtCAFBarcode.Focus();
                    return;
                }

                long mobileNo = string.IsNullOrEmpty(txtMobileNo.Text) ? 0 : Convert.ToInt64(txtMobileNo.Text);


                listChurnDumpDetails = new List<STP_GetChurnDumpDetailsResult>();
                listChurnDumpDetails = wsClient.GetChurnDumpDetails(txtCAFBarcode.Text.Trim(), mobileNo).ToList();
                dgvChurnDetails.AutoGenerateColumns = false;
                dgvChurnDetails.DataSource = listChurnDumpDetails;

                listInwardDetails = new List<STP_Viewer_GetInwardDetailsResult>();
                listInwardDetails = wsClient.GetInwardDetails(txtCAFBarcode.Text.Trim(), mobileNo).ToList();
                dgvInwardDetails.AutoGenerateColumns = false;
                dgvInwardDetails.DataSource = listInwardDetails;

                listWarehouseReceipt = new List<STP_GetWarehouseDetailsResult>();
                listWarehouseReceipt = wsClient.GetWarehouseReceiptDetails(txtCAFBarcode.Text.Trim(), mobileNo).ToList();
                dgvWarehouseReceiptDetails.AutoGenerateColumns = false;
                dgvWarehouseReceiptDetails.DataSource = listWarehouseReceipt;

                listManualWarehouseReceipt = new List<STP_GetManualWarehouseDetailsResult>();
                listManualWarehouseReceipt = wsClient.GetManualWarehouseReceiptDetails(txtCAFBarcode.Text.Trim(), mobileNo).ToList();
                dgvManualReceiptDetails.AutoGenerateColumns = false;
                dgvManualReceiptDetails.DataSource = listManualWarehouseReceipt;

                if(listInwardDetails.Count == 0 && listWarehouseReceipt.Count == 0 && listChurnDumpDetails.Count == 0 && listManualWarehouseReceipt.Count == 0)
                {
                    MessageBox.Show("Record Not Found", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtCAFBarcode.Text = string.Empty;
                    txtMobileNo.Text = string.Empty;
                    txtCAFBarcode.Focus();
                    return;
                }

            }
            catch(Exception ex)
            {

                throw;
            }
        }


    }
}
