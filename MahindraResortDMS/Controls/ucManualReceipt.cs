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
using MahindraResortDMS.UI.ServiceManualReceipt;
using System.Diagnostics;

namespace MahindraResortDMS.UI.Controls
{
    public partial class ucManualReceipt : UserControl
    {

        /// <summary>
        /// Code Created By: Subodh
        /// Code Created On: 04-Mar-2019
        /// Desc:This form used for doing Manual Receipt
        /// </summary>
        FrmMessagebox Msg;
        System.Windows.Forms.Timer MyTimer = new System.Windows.Forms.Timer();

        ServiceManualReceipt.wsManualReceiptSoapClient wsManualReceiptClient = new ServiceManualReceipt.wsManualReceiptSoapClient();
        List<STP_ManualReceipt_GetMultipleDumpDetailsOnCafBarcodeResult> lstDumpDetailsOnCAFBarcode = new List<STP_ManualReceipt_GetMultipleDumpDetailsOnCafBarcodeResult>();
        List<STP_ManualReceipt_GetMultipleDumpDetailsOnMobileNoResult> lstDumpDetailOnMobile = new List<STP_ManualReceipt_GetMultipleDumpDetailsOnMobileNoResult>();
        STP_ManaulReceipt_GetCartonResult objCartonDetails = new STP_ManaulReceipt_GetCartonResult();
        List<STP_ManualReceipt_GetActiveCartonLisTOnUserIdResult> objActiveCartons = new List<STP_ManualReceipt_GetActiveCartonLisTOnUserIdResult>();
        Stopwatch swUnlock = new Stopwatch();

        public ucManualReceipt()
        {
            InitializeComponent();
            Painter.Paint(this);
        }

        private void ucManualReceipt_Load(object sender, EventArgs e)
        {
            btnSave.Enabled = false;
            lbl_DumpId.Text = string.Empty;
            lbl_CAFStatusId.Text = string.Empty;
            lblDisplayCAFStatus.Font = new Font("Verdana", 72f);
            lblFolder.Font = new Font("Verdana", 20f, FontStyle.Bold);
            lblFrm.Font = new Font("Verdana", 20f, FontStyle.Bold);
            lblCarton.Font = new Font("Verdana", 20f, FontStyle.Bold);
            lblReceiptDone.Font = new Font("Verdana", 20f, FontStyle.Bold);
            lblReceiptDoneCount.Font = new Font("Verdana", 20f, FontStyle.Bold);
            lblWHFolderNo.Font = new Font("Verdana", 20f, FontStyle.Bold);
            lblWHFormNo.Font = new Font("Verdana", 20f, FontStyle.Bold);
            lblProductivityCount.Font = new Font("Verdana", 20f, FontStyle.Bold);
            lblProductivity.Font = new Font("Verdana", 20f, FontStyle.Bold);

            GetDailyUserwiseProductivityCount();
            SetVisibleControls();

            lblDisplayCAFStatus.Text = string.Empty;
            txtCafBarcode.Focus();
        }

        public void SetVisibleControls()
        {
            if(rbMobileNo.Checked)
            {
                lblCAFBarcode.Visible = false;
                txtCafBarcode.Visible = false;
                lblPressEnterKey.Visible = false;
                txtCafBarcode.Text = string.Empty;
                lblMobileNo.Visible = true;
                txtMobileNo.Visible = true;
                txtMobileNo.Text = string.Empty;
                txtMobileNo.Focus();
            }
            else if(rbCAFBarcode.Checked)
            {
                lblCAFBarcode.Visible = true;
                txtCafBarcode.Visible = true;
                lblPressEnterKey.Visible = true;
                txtCafBarcode.Text = string.Empty;
                lblMobileNo.Visible = false;
                txtMobileNo.Visible = false;
                txtMobileNo.Text = string.Empty;
            }
        }
        private void tClose_Click(object sender, EventArgs e)
        {
            try
            {
                this.Dispose();
            }
            catch(Exception ex)
            {

                throw ex;
            }
        }

        System.Threading.Timer _timeoutTimer;
        string _caption;
        FrmMessagebox f = new FrmMessagebox();

        private void btnSave_Click(object sender, EventArgs e)
        {
            #region Save Data
            try
            {
                if(Valid())
                {
                    btnSave.Enabled = false;
                    string _Message = string.Empty;

                    tblWarehouseManualReceipt objWH = new tblWarehouseManualReceipt();

                    objWH.CAFStatusID = Convert.ToInt32(lbl_CAFStatusId.Text);
                    objWH.WHCartonNo = Convert.ToInt64(cmbActiveCartons.Text);
                    objWH.WHFolderNo = Convert.ToInt64(lblWHFolderNo.Text);
                    objWH.WHFormNo = Convert.ToInt64(lblWHFormNo.Text);
                    objWH.MobileNo = Convert.ToInt64(txtMobileNoUser.Text);
                    objWH.CAFBarcode = Convert.ToString(txtCAFBarcodeUser.Text);
                    objWH.CustomerName = Convert.ToString(txtCustomerName.Text.Trim());
                    objWH.WHName = Convert.ToString(txtWHName.Text.Trim());
                    objWH.BoxCat = Convert.ToString(txtBoxCat.Text.Trim());
                    objWH.FolderNo = Convert.ToString(txtDumpFolderNo.Text.Trim());
                    objWH.CAFStatus = Convert.ToString(lblDisplayCAFStatus.Text.Trim());
                    objWH.CreatedBy = Convert.ToInt32(FormMDI.LoginId);

                    int? returnStatus = 0;
                    wsManualReceiptClient.InsertIntotblWarehouseReceipt(objWH, out _Message, out returnStatus);
                    if(returnStatus == 1)
                    {
                        timerUnlockConfirmation.Start();
                        swUnlock = new Stopwatch();
                        swUnlock.Reset();
                        swUnlock.Start();

                        _timeoutTimer = new System.Threading.Timer(OnTimerElapsed,
                        null, 30000, System.Threading.Timeout.Infinite);
                        f = new FrmMessagebox();
                        f.ControlBox = false;
                        f._MsgText = _Message;
                        if(_Message.Contains("is full."))
                        {
                            f.Width = 400;
                        }
                        else if(_Message.Contains("is complete."))
                        {
                            f.Width = 1200;
                        }

                        f.ShowDialog();
                    }

                    ResetData();
                    GetDailyUserwiseProductivityCount();
                    btnSave.Enabled = true;
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
            #endregion
        }

        private void timerUnlockConfirmation_Tick(object sender, EventArgs e)
        {
            if(swUnlock.Elapsed.Seconds >= 30)
            {
                //f.Dispose();
                f.ControlBox = true;

                if(swUnlock.IsRunning)
                {
                    swUnlock.Stop();
                }
                timerUnlockConfirmation.Stop();
            }
        }

        void OnTimerElapsed(object state)
        {
            IntPtr handle = FindWindow(null, _caption);

            SendMessage(handle, WM_NCDESTROY, 0, 0);
            _timeoutTimer.Dispose();
        }

        const int WM_NCDESTROY = 0x0082;

        [System.Runtime.InteropServices.DllImport("user32.dll", SetLastError = true)]
        static extern IntPtr FindWindow(string lpClassName, string lpWindowName);
        [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Auto)]
        private static extern int SendMessage(IntPtr hwnd, int wMsg, int wParam, int lParam);

        private bool Valid()
        {
            if(rbCAFBarcode.Checked && string.IsNullOrEmpty(txtCafBarcode.Text.Trim()))
            {
                MessageBox.Show("Please enter CAF Barcode.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCafBarcode.Focus();
                return false;
            }
            else if(rbMobileNo.Checked && string.IsNullOrEmpty(txtMobileNo.Text.Trim()))
            {
                MessageBox.Show("Please enter Mobile No.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMobileNo.Focus();
                return false;
            }
            return true;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
           
            ResetData();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            try
            {
                this.Dispose();
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        private void txtBarcode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(txtCafBarcode.Text != string.Empty && e.KeyChar == 13)
            {
                SetFormDataOnCAFBarcode();
            }
        }

        private void MyTimer_Tick(object sender, EventArgs e)
        {
            MyTimer.Stop();
            Msg.Dispose();
        }

        /// <summary>
        /// Get data from tblChurnDump againt CAFBarcode and set to form controls
        /// </summary>
        private void SetFormDataOnCAFBarcode()
        {
            if(txtCafBarcode.Text != string.Empty)
            {
                ResetData();
                lbl_DumpId.Text = string.Empty;
                lbl_CAFStatusId.Text = string.Empty;
                try
                {
                    //Get data from tblChurnDump againt CAFBarcode
                    lstDumpDetailsOnCAFBarcode = new List<STP_ManualReceipt_GetMultipleDumpDetailsOnCafBarcodeResult>();
                    lstDumpDetailsOnCAFBarcode = wsManualReceiptClient.GetMultipleDumpDetailsOnCafBarcode(txtCafBarcode.Text.Trim().Replace("_", "").TrimStart('0')).ToList();
                    if(lstDumpDetailsOnCAFBarcode.Count == 0)
                    {
                        #region Record not found
                        MessageBox.Show("Data not found.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        btnSave.Enabled = false;
                        txtCafBarcode.Text = string.Empty;
                        txtCafBarcode.Focus();
                        return;
                        #endregion
                    }
                    else if(lstDumpDetailsOnCAFBarcode.Count == 1)
                    {
                        #region Single record found againt CAFBarcode
                        objCartonDetails = wsManualReceiptClient.GetCarton(Convert.ToInt32(FormMDI.LoginId));

                        txtCartonNo.Text = Convert.ToString(objCartonDetails.CartonNo);
                        txtFolderNo.Text = Convert.ToString(objCartonDetails.FolderNo);
                        txtFormNo.Text = Convert.ToString(objCartonDetails.FormNo);
                        txtCustomerName.Text = Convert.ToString(lstDumpDetailsOnCAFBarcode[0].CustomerName);
                        txtCAFBarcodeUser.Text = Convert.ToString(lstDumpDetailsOnCAFBarcode[0].CAFBarcode);
                        txtMobileNoUser.Text = Convert.ToString(lstDumpDetailsOnCAFBarcode[0].MobileNo);
                        txtWHName.Text = Convert.ToString(lstDumpDetailsOnCAFBarcode[0].WHName);
                        txtBoxCat.Text = Convert.ToString(lstDumpDetailsOnCAFBarcode[0].BoxCat);
                        txtCAFStatus.Text = Convert.ToString(lstDumpDetailsOnCAFBarcode[0].CAFStatus);
                        txtDumpFolderNo.Text = Convert.ToString(lstDumpDetailsOnCAFBarcode[0].FolderNo);
                        lbl_DumpId.Text = Convert.ToString(lstDumpDetailsOnCAFBarcode[0].ChurnDumpID);
                        lbl_CAFStatusId.Text = Convert.ToString(lstDumpDetailsOnCAFBarcode[0].CAFStatusID);

                        lblDisplayCAFStatus.Font = new Font("Verdana", 72f);
                        lblDisplayCAFStatus.Text = Convert.ToString(lstDumpDetailsOnCAFBarcode[0].CAFStatus);

                        //set back color
                        Global.CAFStatusColor color = Global.GetEnumValue<Global.CAFStatusColor>(Convert.ToInt32(lstDumpDetailsOnCAFBarcode[0].CAFStatusID));
                        Global.SetBackColor(color, this);
                        if(lstDumpDetailsOnCAFBarcode[0].CAFStatusID != 3 && lstDumpDetailsOnCAFBarcode[0].CAFStatusID != 4)
                        {
                            Global.SetForeColor(color, lblDisplayCAFStatus);
                        }
                        else
                        {
                            lblDisplayCAFStatus.ForeColor = System.Drawing.Color.Black;
                        }
                        //Get Warehouse Carton Folder and Form No
                        BindActiveWarehouseCartonList(Convert.ToInt32(FormMDI.LoginId));

                        btnSave.Enabled = true;
                        btnSave.Focus();
                        #endregion
                    }
                    else
                    {
                        #region Multiple records found againt CAFBarcode
                        frmDumpRecordSelectionOnCAFBarcodeManualReceipt objfrm = new frmDumpRecordSelectionOnCAFBarcodeManualReceipt(lstDumpDetailsOnCAFBarcode);
                        objfrm.ShowDialog();
                        if(objfrm.DialogResult == DialogResult.OK)
                        {
                            if(objfrm.objSelectedChurnData != null)
                            {
                                objCartonDetails = wsManualReceiptClient.GetCarton(Convert.ToInt32(FormMDI.LoginId));

                                lbl_DumpId.Text = Convert.ToString(objfrm.objSelectedChurnData.ChurnDumpID);

                                txtCartonNo.Text = Convert.ToString(objCartonDetails.CartonNo);
                                txtFolderNo.Text = Convert.ToString(objCartonDetails.FolderNo);
                                txtFormNo.Text = Convert.ToString(objCartonDetails.FormNo);

                                txtCustomerName.Text = Convert.ToString(objfrm.objSelectedChurnData.CustomerName);
                                txtCAFBarcodeUser.Text = Convert.ToString(objfrm.objSelectedChurnData.CAFBarcode);
                                txtMobileNoUser.Text = Convert.ToString(objfrm.objSelectedChurnData.MobileNo);
                                txtWHName.Text = Convert.ToString(objfrm.objSelectedChurnData.WHName);
                                txtBoxCat.Text = Convert.ToString(objfrm.objSelectedChurnData.BoxCat);
                                txtCAFStatus.Text = Convert.ToString(objfrm.objSelectedChurnData.CAFStatus);
                                txtDumpFolderNo.Text = Convert.ToString(objfrm.objSelectedChurnData.FolderNo);
                                lbl_DumpId.Text = Convert.ToString(objfrm.objSelectedChurnData.ChurnDumpID);
                                lbl_CAFStatusId.Text = Convert.ToString(objfrm.objSelectedChurnData.CAFStatusID);

                                lblDisplayCAFStatus.Font = new Font("Verdana", 72f);
                                lblDisplayCAFStatus.Text = objfrm.objSelectedChurnData.CAFStatus;

                                //set back color
                                Global.CAFStatusColor color = Global.GetEnumValue<Global.CAFStatusColor>(Convert.ToInt32(lbl_CAFStatusId.Text));
                                Global.SetBackColor(color, this);
                                if(Convert.ToInt32(lbl_CAFStatusId.Text) != 3 && Convert.ToInt32(lbl_CAFStatusId.Text) != 4)
                                {
                                    Global.SetForeColor(color, lblDisplayCAFStatus);

                                }
                                else
                                {
                                    lblDisplayCAFStatus.ForeColor = System.Drawing.Color.Black;
                                }

                                //Get Warehouse Carton Folder and Form No
                                BindActiveWarehouseCartonList(Convert.ToInt32(FormMDI.LoginId));

                                btnSave.Enabled = true;
                                btnSave.Focus();
                            }
                        }
                        #endregion
                    }
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Get data from tblChurnDump againt MobileNo and set to form controls
        /// </summary>
        private void txtMobileNo_TextChanged(object sender, EventArgs e)
        {
            if(txtMobileNo.Text != string.Empty && txtMobileNo.Text.Length == 10)
            {
                string _Message = string.Empty;
                try
                {
                    lstDumpDetailOnMobile = wsManualReceiptClient.GetMultipleDumpDetailsOnMobileNo(Convert.ToInt64(txtMobileNo.Text.Trim())).ToList();
                    if(lstDumpDetailOnMobile.Count == 0)
                    {
                        #region Record not found
                        MessageBox.Show("Data not found.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        btnSave.Enabled = false;
                        txtMobileNo.Text = string.Empty;
                        txtMobileNo.Focus();
                        return;
                        #endregion
                    }
                    else if(lstDumpDetailOnMobile.Count == 1)
                    {
                        #region Single record found againt MobileNo
                        objCartonDetails = wsManualReceiptClient.GetCarton(Convert.ToInt32(FormMDI.LoginId));

                        txtCartonNo.Text = Convert.ToString(objCartonDetails.CartonNo);
                        txtFolderNo.Text = Convert.ToString(objCartonDetails.FolderNo);
                        txtFormNo.Text = Convert.ToString(objCartonDetails.FormNo);
                        txtCustomerName.Text = Convert.ToString(lstDumpDetailOnMobile[0].CustomerName);
                        txtCAFBarcodeUser.Text = Convert.ToString(lstDumpDetailOnMobile[0].CAFBarcode);
                        txtMobileNoUser.Text = Convert.ToString(lstDumpDetailOnMobile[0].MobileNo);
                        txtWHName.Text = Convert.ToString(lstDumpDetailOnMobile[0].WHName);
                        txtBoxCat.Text = Convert.ToString(lstDumpDetailOnMobile[0].BoxCat);
                        txtCAFStatus.Text = Convert.ToString(lstDumpDetailOnMobile[0].CAFStatus);
                        txtDumpFolderNo.Text = Convert.ToString(lstDumpDetailOnMobile[0].FolderNo);
                        lbl_DumpId.Text = Convert.ToString(lstDumpDetailOnMobile[0].ChurnDumpID);
                        lbl_CAFStatusId.Text = Convert.ToString(lstDumpDetailOnMobile[0].CAFStatusID);

                        lblDisplayCAFStatus.Font = new Font("Verdana", 72f);
                        lblDisplayCAFStatus.Text = Convert.ToString(lstDumpDetailOnMobile[0].CAFStatus);

                        //set back color
                        Global.CAFStatusColor color = Global.GetEnumValue<Global.CAFStatusColor>(Convert.ToInt32(lstDumpDetailOnMobile[0].CAFStatusID));
                        Global.SetBackColor(color, this);
                        if(lstDumpDetailOnMobile[0].CAFStatusID != 3 && lstDumpDetailOnMobile[0].CAFStatusID != 4)
                        {
                            Global.SetForeColor(color, lblDisplayCAFStatus);
                        }
                        else
                        {
                            lblDisplayCAFStatus.ForeColor = System.Drawing.Color.Black;
                        }
                        //Get Warehouse Carton Folder and Form No
                        BindActiveWarehouseCartonList(Convert.ToInt32(FormMDI.LoginId));

                        btnSave.Enabled = true;
                        btnSave.Focus();
                        #endregion
                    }
                    else
                    {
                        #region Multiple records found againt MobileNo
                        frmDumpRecordSelectionOnMobileManualReceipt objfrm = new frmDumpRecordSelectionOnMobileManualReceipt(lstDumpDetailOnMobile);
                        objfrm.ShowDialog();
                        if(objfrm.DialogResult == DialogResult.OK)
                        {
                            if(objfrm.objSelectedChurnData != null)
                            {
                                objCartonDetails = wsManualReceiptClient.GetCarton(Convert.ToInt32(FormMDI.LoginId));

                                lbl_DumpId.Text = Convert.ToString(objfrm.objSelectedChurnData.ChurnDumpID);

                                txtCartonNo.Text = Convert.ToString(objCartonDetails.CartonNo);
                                txtFolderNo.Text = Convert.ToString(objCartonDetails.FolderNo);
                                txtFormNo.Text = Convert.ToString(objCartonDetails.FormNo);

                                txtCustomerName.Text = Convert.ToString(objfrm.objSelectedChurnData.CustomerName);
                                txtCAFBarcodeUser.Text = Convert.ToString(objfrm.objSelectedChurnData.CAFBarcode);
                                txtMobileNoUser.Text = Convert.ToString(objfrm.objSelectedChurnData.MobileNo);
                                txtWHName.Text = Convert.ToString(objfrm.objSelectedChurnData.WHName);
                                txtBoxCat.Text = Convert.ToString(objfrm.objSelectedChurnData.BoxCat);
                                txtCAFStatus.Text = Convert.ToString(objfrm.objSelectedChurnData.CAFStatus);
                                txtDumpFolderNo.Text = Convert.ToString(objfrm.objSelectedChurnData.FolderNo);
                                lbl_DumpId.Text = Convert.ToString(objfrm.objSelectedChurnData.ChurnDumpID);
                                lbl_CAFStatusId.Text = Convert.ToString(objfrm.objSelectedChurnData.CAFStatusID);

                                lblDisplayCAFStatus.Font = new Font("Verdana", 72f);
                                lblDisplayCAFStatus.Text = objfrm.objSelectedChurnData.CAFStatus;

                                //set back color
                                Global.CAFStatusColor color = Global.GetEnumValue<Global.CAFStatusColor>(Convert.ToInt32(lbl_CAFStatusId.Text));
                                Global.SetBackColor(color, this);
                                if(Convert.ToInt32(lbl_CAFStatusId.Text) != 3 && Convert.ToInt32(lbl_CAFStatusId.Text) != 4)
                                {
                                    Global.SetForeColor(color, lblDisplayCAFStatus);

                                }
                                else
                                {
                                    lblDisplayCAFStatus.ForeColor = System.Drawing.Color.Black;
                                }

                                //Get Warehouse Carton Folder and Form No
                                BindActiveWarehouseCartonList(Convert.ToInt32(FormMDI.LoginId));

                                btnSave.Enabled = true;
                                btnSave.Focus();
                            }
                        }
                        #endregion
                    }
                }
                catch(Exception ex)
                {
                    throw;
                }
            }
        }

        /// <summary>
        /// Clear fields
        /// </summary>
        private void ResetData()
        {
            Painter.Paint(this);
            lblFolder.Font = new Font("Verdana", 20f, FontStyle.Bold);
            lblFrm.Font = new Font("Verdana", 20f, FontStyle.Bold);
            lblCarton.Font = new Font("Verdana", 20f, FontStyle.Bold);
            lblReceiptDone.Font = new Font("Verdana", 20f, FontStyle.Bold);
            lblReceiptDoneCount.Font = new Font("Verdana", 20f, FontStyle.Bold);
            lblWHFolderNo.Font = new Font("Verdana", 20f, FontStyle.Bold);
            lblWHFormNo.Font = new Font("Verdana", 20f, FontStyle.Bold);
            lblProductivityCount.Font = new Font("Verdana", 20f, FontStyle.Bold);
            lblProductivity.Font = new Font("Verdana", 20f, FontStyle.Bold);
            rbMobileNo.Checked = true;
            rbCAFBarcode.Checked = false;
            txtCafBarcode.Text = string.Empty;
            txtMobileNo.Text = string.Empty;
            txtCartonNo.Text = string.Empty;
            txtFolderNo.Text = string.Empty;
            txtFormNo.Text = string.Empty;
            txtCustomerName.Text = string.Empty;
            txtCAFBarcodeUser.Text = string.Empty;
            txtMobileNoUser.Text = string.Empty;
            txtWHName.Text = string.Empty;
            txtBoxCat.Text = string.Empty;
            txtCAFStatus.Text = string.Empty;
            txtDumpFolderNo.Text = string.Empty;
            lblDisplayCAFStatus.Text = "-";
            lbl_DumpId.Text = string.Empty;
            lbl_CAFStatusId.Text = string.Empty;
            lblDisplayCAFStatus.Text = "";
            txtMobileNo.Focus();
        }

        /// <summary>
        /// Get Active Carton List on UserID
        /// </summary>
        /// <param name="UserId"></param>
        public void BindActiveWarehouseCartonList(int? UserId)
        {
            #region Get Active Carton List on UserID
            try
            {
                objActiveCartons = wsManualReceiptClient.GetActiveCartonListOnUserID(UserId).ToList();

                if(objActiveCartons.Count > 0)
                {
                    cmbActiveCartons.DisplayMember = "CartonNo";
                    cmbActiveCartons.DataSource = objActiveCartons;

                    if(lblWHFormNo.Text.Trim() == "001")
                    {
                        timerUnlockConfirmation.Start();
                        swUnlock = new Stopwatch();
                        swUnlock.Reset();
                        swUnlock.Start();

                        _timeoutTimer = new System.Threading.Timer(OnTimerElapsed,
                        null, 30000, System.Threading.Timeout.Infinite);

                        f = new FrmMessagebox();
                        f.ControlBox = false;
                        f.Width = 850;
                        f._MsgText = "Carton No. =" + cmbActiveCartons.Text + ", Folder No. =" + lblWHFolderNo.Text + ", Form No. =" + lblWHFormNo.Text + "";
                        f.ShowDialog();
                        btnSave.Focus();
                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            #endregion
        }

        /// <summary>
        /// Get Max Active FolderNo and FormNo OnCartonNo
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmbActiveCartons_SelectedIndexChanged(object sender, EventArgs e)
        {
            #region Get Max Active FolderNo and FormNo OnCartonNo
            try
            {
                long CartonNo = string.IsNullOrEmpty(cmbActiveCartons.Text) ? 0 : Convert.ToInt64(cmbActiveCartons.Text);
                int? CafStatusId = string.IsNullOrEmpty(lbl_CAFStatusId.Text) ? 0 : Convert.ToInt32(lbl_CAFStatusId.Text);
                int UserId = Convert.ToInt32(FormMDI.LoginId);
                STP_ManualReceipt_GetMaxActiveFolderFormNoOnCartonNoResult objCartonDetails = wsManualReceiptClient.GetMaxActiveFolderFormNoOnCartonNo(CartonNo, UserId);
                if(objCartonDetails != null)
                {
                    lblWHFolderNo.Text = Convert.ToString(objCartonDetails.FolderNo).PadLeft(2, '0');
                    lblWHFormNo.Text = Convert.ToString(objCartonDetails.FormNo).PadLeft(3, '0');
                    lblReceiptDoneCount.Text = Convert.ToString(objCartonDetails.ReceiptDoneCount);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            #endregion
        }

        /// <summary>
        /// Get Daily Userwise Productivity Count
        /// </summary>
        private void GetDailyUserwiseProductivityCount()
        {
            lblProductivityCount.Text = wsManualReceiptClient.GetUserwiseDailyProductivityCount(Convert.ToInt32(FormMDI.LoginId)).ToString();
        }

        private void rbMobileNo_CheckedChanged(object sender, EventArgs e)
        {
            if(rbMobileNo.Checked)
            {
                lblCAFBarcode.Visible = false;
                txtCafBarcode.Visible = false;
                lblPressEnterKey.Visible = false;
                txtCafBarcode.Text = string.Empty;
                lblMobileNo.Visible = true;
                txtMobileNo.Visible = true;
                txtMobileNo.Text = string.Empty;
                txtMobileNo.Focus();
            }
        }

        private void rbCAFBarcode_CheckedChanged(object sender, EventArgs e)
        {
            if(rbCAFBarcode.Checked)
            {
                lblCAFBarcode.Visible = true;
                txtCafBarcode.Visible = true;
                lblPressEnterKey.Visible = true;
                txtCafBarcode.Text = string.Empty;
                lblMobileNo.Visible = false;
                txtMobileNo.Visible = false;
                txtMobileNo.Text = string.Empty;
                txtCafBarcode.Focus();
            }
        }
    }
}
