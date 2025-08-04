using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MahindraResortDMS.UI.Style;
using MahindraResortDMS.UI.Classes;

namespace MahindraResortDMS.UI.Controls
{
    public partial class ucWareHouseRetrival : UserControl
    {
        public ucWareHouseRetrival()
        {
            InitializeComponent();
        }

        ServiceRetrivedReceipt.wsRetrivedReceiptSoapClient wsClient = new ServiceRetrivedReceipt.wsRetrivedReceiptSoapClient();
        List<ServiceRetrivedReceipt.STP_WarehouseRetrivalByMobileResult> objlistMobile = new List<ServiceRetrivedReceipt.STP_WarehouseRetrivalByMobileResult>();
        List<ServiceRetrivedReceipt.STP_WarehouseRetrivalByCAFBarcodeResult> objlistCAFBarcode = new List<ServiceRetrivedReceipt.STP_WarehouseRetrivalByCAFBarcodeResult>();
        long Warehouse_ID = 0;
        string _CartonNo = string.Empty;
        DateTime ServerDate;
        string _message = string.Empty;
        bool _SearchByCAFBarcode = false;

        private void ucAcceptWareHouseRetrival_Load(object sender, EventArgs e)
        {
            Painter.Paint(this);

            txtCartonNo.Enabled = false;
            txtFolderNo.Enabled = false;
            txtFormNo.Enabled = false;
            txtCAFBarcode.Enabled = true;
            txtMobileNo.Enabled = true;
            txtCAFBarcode.Focus();
        }

        /// <summary>
        /// Gets the date with server time.
        /// </summary>
        /// <returns></returns>
        private DateTime GetDateWithServerTime(DateTime dt)
        {
            try
            {
                DateTime dtServerdate = wsClient.GetServerDate();
                //DateTime dtRuturnDate = new DateTime(dt.Date.Year, dt.Date.Month, dt.Date.Day, dtServerdate.Hour, dtServerdate.Minute, dtServerdate.Second);
                DateTime dtRuturnDate = new DateTime(dtServerdate.Date.Year, dtServerdate.Date.Month, dtServerdate.Date.Day, dtServerdate.Hour, dtServerdate.Minute, dtServerdate.Second);
                return dtRuturnDate;
            }
            catch (Exception ex)
            {
                DateTime dtServerdate = ServerDate;
                //DateTime dtRuturnDate = new DateTime(dt.Date.Year, dt.Date.Month, dt.Date.Day, dtServerdate.Hour, dtServerdate.Minute, dtServerdate.Second);
                DateTime dtRuturnDate = new DateTime(dtServerdate.Date.Year, dtServerdate.Date.Month, dtServerdate.Date.Day, dtServerdate.Hour, dtServerdate.Minute, dtServerdate.Second);
                return dtRuturnDate;
            }
        }

        // <summary>
        /// Handles the TextChanged event of the txtMobileNo control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void txtMobileNo_TextChanged(object sender, EventArgs e)
        {
            if (txtMobileNo.Text.Length == 10)
            {
                if (_SearchByCAFBarcode == false)
                {
                    objlistMobile = wsClient.GetMobileDetailsFromReceiptWithNotRetrived(Convert.ToInt64(txtMobileNo.Text.Trim()), out _message).ToList();
                    FillMobileData();
                }
            }
            else
            {
                txtCAFBarcode.Text = string.Empty;
                txtFormNo.Text = string.Empty;
                txtFolderNo.Text = string.Empty;
                txtCartonNo.Text = string.Empty;
                txtCustomerName.Text = string.Empty;
                Warehouse_ID = 0;
            }
        }

        public void FillMobileData()
        {
            try
            {
                if (objlistMobile.Count == 0)
                {
                    MessageBox.Show(_message.ToString(), "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtMobileNo.Text = string.Empty;
                    txtCAFBarcode.Text = string.Empty;
                    txtFormNo.Text = string.Empty;
                    txtFolderNo.Text = string.Empty;
                    txtCartonNo.Text = string.Empty;
                    txtCustomerName.Text = string.Empty;
                    txtMobileNo.Focus();
                    return;
                }
                if (objlistMobile.Count == 1)
                {
                    txtMobileNo.Text = Convert.ToString(objlistMobile[0].MobileNo);
                    txtCAFBarcode.Text = Convert.ToString(objlistMobile[0].CAFBarcode);
                    txtFormNo.Text = Convert.ToString(objlistMobile[0].WHFormNo);
                    txtFolderNo.Text = Convert.ToString(objlistMobile[0].WHFolderNo);
                    txtCartonNo.Text = Convert.ToString(objlistMobile[0].WHCartonNo);
                    txtCustomerName.Text = string.IsNullOrEmpty(objlistMobile[0].CustomerName) ? string.Empty : Convert.ToString(objlistMobile[0].CustomerName).Trim();
                    Warehouse_ID = Convert.ToInt64(objlistMobile[0].WarehouseID);
                    if (txtCustomerName.Text.Trim() == string.Empty)
                    {
                        txtCustomerName.Focus();
                    }
                    else
                    {
                        txtGivenTo.Focus();
                    }
                    return;
                }
                if (objlistMobile.Count > 1)
                {
                    frmMultipleMobileDetails_Wh frm = new frmMultipleMobileDetails_Wh(objlistMobile);

                    frm.ShowDialog();
                    if (Global.objlstWhIdeaMainGlobal.Count == 1)
                    {
                        List<ServiceRetrivedReceipt.STP_WarehouseRetrivalByMobileResult> objlstWhIdeaMainGlobal = new List<ServiceRetrivedReceipt.STP_WarehouseRetrivalByMobileResult>();
                        objlstWhIdeaMainGlobal = Global.objlstWhIdeaMainGlobal;
                        txtMobileNo.Text = Convert.ToString(objlstWhIdeaMainGlobal[0].MobileNo);
                        txtCAFBarcode.Text = Convert.ToString(objlstWhIdeaMainGlobal[0].CAFBarcode);
                        txtFormNo.Text = Convert.ToString(objlstWhIdeaMainGlobal[0].WHFormNo);
                        txtFolderNo.Text = Convert.ToString(objlstWhIdeaMainGlobal[0].WHFolderNo);
                        txtCartonNo.Text = Convert.ToString(objlstWhIdeaMainGlobal[0].WHCartonNo);
                        Warehouse_ID = Convert.ToInt64(objlstWhIdeaMainGlobal[0].WarehouseID);
                        txtCustomerName.Text = Convert.ToString(objlstWhIdeaMainGlobal[0].CustomerName);
                        if (txtCustomerName.Text.Trim() == string.Empty)
                        {
                            txtCustomerName.Focus();
                        }
                        else
                        {
                            txtGivenTo.Focus();
                        }
                    }
                    else
                    {
                        txtMobileNo.Text = string.Empty;
                    }

                    txtFolderNo.Focus();
                    txtFolderNo.ReadOnly = false;
                }
                else
                {
                    txtCAFBarcode.Text = string.Empty;
                    txtFormNo.Text = string.Empty;
                    txtFolderNo.Text = string.Empty;
                    txtCartonNo.Text = string.Empty;
                    txtCustomerName.Text = string.Empty;
                    Warehouse_ID = 0;
                    txtFolderNo.ReadOnly = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            finally
            {
            }
        }

        public void FillCAFBarcodeData()
        {
            try
            {
                if (objlistCAFBarcode.Count == 0)
                {
                    MessageBox.Show(_message.ToString(), "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtMobileNo.Text = string.Empty;
                    txtCAFBarcode.Text = string.Empty;
                    txtFormNo.Text = string.Empty;
                    txtFolderNo.Text = string.Empty;
                    txtCartonNo.Text = string.Empty;
                    txtCustomerName.Text = string.Empty;
                    txtCAFBarcode.Focus();
                    return;
                }
                if (objlistCAFBarcode.Count == 1)
                {
                    txtMobileNo.Text = Convert.ToString(objlistCAFBarcode[0].MobileNo);
                    txtFormNo.Text = Convert.ToString(objlistCAFBarcode[0].WHFormNo);
                    txtFolderNo.Text = Convert.ToString(objlistCAFBarcode[0].WHFolderNo);
                    txtCartonNo.Text = Convert.ToString(objlistCAFBarcode[0].WHCartonNo);
                    txtCustomerName.Text = string.IsNullOrEmpty(objlistCAFBarcode[0].CustomerName) ? string.Empty : Convert.ToString(objlistCAFBarcode[0].CustomerName).Trim();
                    Warehouse_ID = Convert.ToInt64(objlistCAFBarcode[0].WarehouseID);
                    if (txtCustomerName.Text.Trim() == string.Empty)
                    {
                        txtCustomerName.Focus();
                    }
                    else
                    {
                        txtGivenTo.Focus();
                    }
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            finally
            {
            }
        }

        /// <summary>
        /// Clears this instance.
        /// </summary>
        public void Clear()
        {
            txtMobileNo.Text = string.Empty;
            txtCAFBarcode.Text = string.Empty;
            txtCartonNo.Text = string.Empty;
            txtFolderNo.Text = string.Empty;
            txtFormNo.Text = string.Empty;
            txtCustomerName.Text = string.Empty;
            txtGivenTo.Text = string.Empty;
            txtResonForRetrival.Text = string.Empty;
            Warehouse_ID = 0;
        }

        /// <summary>
        /// Valids this instance.
        /// </summary>
        /// <returns></returns>
        private bool Valid()
        {

            if (txtCAFBarcode.Text.Trim() == string.Empty && txtMobileNo.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Please enter the CAF Barcode OR Mobile No.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCAFBarcode.Focus();
                return false;
            }
            if (txtCustomerName.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Please enter the Customer Name.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCustomerName.Focus();
                return false;
            }
            if (txtGivenTo.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Please enter Given To", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtGivenTo.Focus();
                return false;
            }
            if (txtResonForRetrival.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Please enter the Reason For Retrieval", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtResonForRetrival.Focus();
                return false;
            }

            return true;
        }

        /// <summary>
        /// Valids the data in grid.
        /// </summary>
        /// <param name="FormNo">The form no.</param>
        /// <param name="_folderno">The _folderno.</param>
        /// <returns></returns>
        public bool ValidDataInGrid(int _formNo, long _folderno)
        {
            bool flag = false;
            foreach (DataGridViewRow dg in dgvDetails.Rows)
            {
                if (Convert.ToInt64(dg.Cells["FormNo"].Value) == _formNo && Convert.ToInt64(dg.Cells["FolderNo"].Value) == _folderno)
                {
                    return flag = true;
                }
                else
                    flag = false;
            }
            return flag;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!Valid())
            {
                return;
            }
            if (ValidDataInGrid(Convert.ToInt32(txtFormNo.Text.Trim()), Convert.ToInt64(txtFolderNo.Text.Trim())))
            {
                MessageBox.Show("FolderNo '" + txtFolderNo.Text.Trim() + "' and  form No '" + txtFormNo.Text + "' is already added");
                Clear();
                //txtWareHouseBarcode.Focus();
                return;
            }
            ///adding the data to the datagridview
            int rowIndex = 0;
            if (dgvDetails.Rows.Count <= 0)
            {
                rowIndex = dgvDetails.NewRowIndex + 1;
            }
            else
            {
                rowIndex = dgvDetails.Rows.Count;
            }


            ServerDate = wsClient.GetServerDate();

            dgvDetails.Rows.Add();
            dgvDetails["MobileNo", rowIndex].Value = txtMobileNo.Text.Trim();
            dgvDetails["CAFBarcode", rowIndex].Value = Convert.ToString(txtCAFBarcode.Text.Trim());
            dgvDetails["CartonNo", rowIndex].Value = txtCartonNo.Text.Trim();
            dgvDetails["FolderNo", rowIndex].Value = txtFolderNo.Text.Trim();
            dgvDetails["FormNo", rowIndex].Value = txtFormNo.Text.Trim();
            dgvDetails["CustomerName", rowIndex].Value = Convert.ToString(txtCustomerName.Text.Trim());
            dgvDetails["WarehouseID", rowIndex].Value = Warehouse_ID;
            dgvDetails["GivenTo", rowIndex].Value = Convert.ToString(txtGivenTo.Text.Trim());
            dgvDetails["Reason", rowIndex].Value = Convert.ToString(txtResonForRetrival.Text.Trim());
            dgvDetails["GivenDate", rowIndex].Value = ServerDate;
            Clear();
        }


        /// <summary>
        /// Valids the special char.
        /// </summary>
        /// <param name="e">The <see cref="System.Windows.Forms.KeyPressEventArgs"/> instance containing the event data.</param>
        private static void ValidSpecialChar(KeyPressEventArgs e)
        {
            if (((e.KeyChar) < 48) | ((e.KeyChar) > 57) & ((e.KeyChar)) < 65 | ((e.KeyChar)) > 90 & ((e.KeyChar)) < 97 | ((e.KeyChar)) > 122)
            {
                e.Handled = true;
            }

            if (((e.KeyChar)) == 8 || (e.KeyChar) == 32 || (e.KeyChar) == 47)
            {
                e.Handled = false;
            }
        }
        /// <summary>
        /// Handles the KeyPress event of the txtCustomerName control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.Forms.KeyPressEventArgs"/> instance containing the event data.</param>
        private void txtCustomerName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
                e.Handled = true;
        }

        /// <summary>
        /// Handles the KeyPress event of the txtGivenTo control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.Forms.KeyPressEventArgs"/> instance containing the event data.</param>
        private void txtGivenTo_KeyPress(object sender, KeyPressEventArgs e)
        {
            ValidSpecialChar(e);
            // e.Handled = !(char.IsLetter(e.KeyChar) || e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Space);

            e.KeyChar = Convert.ToChar(Convert.ToString(e.KeyChar).ToUpper());
        }

        /// <summary>
        /// Handles the KeyPress event of the txtResonForRetrival control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.Forms.KeyPressEventArgs"/> instance containing the event data.</param>
        private void txtResonForRetrival_KeyPress(object sender, KeyPressEventArgs e)
        {
            ValidSpecialChar(e);
            // e.Handled = !(char.IsLetter(e.KeyChar) || e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Space);
            e.KeyChar = Convert.ToChar(Convert.ToString(e.KeyChar).ToUpper());
        }

        private void btnremove_Click(object sender, EventArgs e)
        {
            if (dgvDetails.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Do you really want to remove this row?", "Remove", MessageBoxButtons.YesNo, MessageBoxIcon.Question).Equals(DialogResult.Yes))
                {
                    dgvDetails.Rows.RemoveAt(dgvDetails.CurrentRow.Index);
                    MessageBox.Show("Record removed successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dgvDetails.RowCount <= 0)
            {
                MessageBox.Show("No records for saving,Please add the records");
                return;
            }

            List<ServiceRetrivedReceipt.tblRetrived> retrivedlist = new List<ServiceRetrivedReceipt.tblRetrived>();

            foreach (DataGridViewRow item in dgvDetails.Rows)
            {
                ServiceRetrivedReceipt.tblRetrived objretrived = new ServiceRetrivedReceipt.tblRetrived();
                objretrived.WarehouseID = Convert.ToInt64(item.Cells["WarehouseID"].Value);
                objretrived.MobileNo = Convert.ToInt64(item.Cells["MobileNo"].Value);
                objretrived.CAFBarcode = Convert.ToString(item.Cells["CAFBarcode"].Value);
                objretrived.CartonNo = Convert.ToInt64(item.Cells["CartonNo"].Value);
                objretrived.FolderNo = Convert.ToInt64(item.Cells["FolderNo"].Value);
                objretrived.FormNo = Convert.ToInt64(item.Cells["FormNo"].Value);
                objretrived.CustomerName = Convert.ToString(item.Cells["CustomerName"].Value);
                objretrived.GivenTo = Convert.ToString(item.Cells["GivenTo"].Value);
                objretrived.ReasonForRetrival = Convert.ToString(item.Cells["Reason"].Value);
                objretrived.CreatedBy = FormMDI.LoginId;
                retrivedlist.Add(objretrived);
            }
            string _message = string.Empty;

            ServiceRetrivedReceipt.ArrayOfTblRetrived a = new ServiceRetrivedReceipt.ArrayOfTblRetrived();
            retrivedlist.ForEach(tst => a.Add(tst));
            int i = wsClient.InsertRetrieval(a, FormMDI.LoginId, out _message);
            if (i > 0)
            {
                Clear();
                if (dgvDetails.Rows.Count > 0)
                    dgvDetails.Rows.Clear();
            }
            else
            { }
            MessageBox.Show(_message.ToString(), "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }


        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            Clear();
            if (dgvDetails.Rows.Count > 0)
                dgvDetails.Rows.Clear();
        }

        private void tClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void txtCAFBarcode_TextChanged(object sender, EventArgs e)
        {
            if (txtCAFBarcode.Text.Trim().Length == 8 || txtCAFBarcode.Text.Trim().Length == 9 || txtCAFBarcode.Text.Trim().Length == 10)
            {
                _SearchByCAFBarcode = true;
                objlistCAFBarcode = wsClient.GetCAFBarcodeDetailsFromReceiptWithNotRetrived(Convert.ToString(txtCAFBarcode.Text.Trim()), out _message).ToList();
                FillCAFBarcodeData();
                _SearchByCAFBarcode = false;
            }
        }
    }
}
