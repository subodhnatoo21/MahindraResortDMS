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
using MahindraResortDMS.UI.ServiceReceipt;
using System.Diagnostics;
using MHImageAudit;

namespace MahindraResortDMS.UI.Controls
{
    public partial class ucReceipt : UserControl
    {

        /// <summary>
        /// Code Created By: Ganesh Gurav
        /// Code Created On: 03-Jul-2016
        /// Desc:This form used for doing receipt of Active form.
        /// </summary>
        FrmMessagebox Msg;
        System.Windows.Forms.Timer MyTimer = new System.Windows.Forms.Timer();

        ServiceReceipt.wsReceiptSoapClient wsReceiptClient = new ServiceReceipt.wsReceiptSoapClient();
        List<tblAgencyMaster> objListtblAgencyMaster = new List<tblAgencyMaster>();
        List<STP_Receipt_GetMultipleDumpDetailsOnCafBarcodeResult> lstDumpDetailsOnCAFBarcode = new List<STP_Receipt_GetMultipleDumpDetailsOnCafBarcodeResult>();
        List<STP_Receipt_GetDumpDetailsOnMobileNoResult> lstDumpDetailOnMobile = new List<STP_Receipt_GetDumpDetailsOnMobileNoResult>();
        STP_Receipt_GetWarehouseCartonResult objCartonDetails = new STP_Receipt_GetWarehouseCartonResult();
        List<STP_Receipt_GetActiveCartonLisTOnUserIdResult> objActiveCartons = new List<STP_Receipt_GetActiveCartonLisTOnUserIdResult>();
        List<tblRejectReason> objListtblRejectReasons = new List<tblRejectReason>();
        Stopwatch swUnlock = new Stopwatch();
        STP_Receipt_GetWarehouseCarton_ActiveResult objCartonDetails_Active = new STP_Receipt_GetWarehouseCarton_ActiveResult();
        

        public ucReceipt()
        {
            InitializeComponent();
            Painter.Paint(this);
            //if (Convert.ToString(Global.FolderNo) != "0")
            //{
            //    ServiceReceipt.tblReceiptBox objtbl = new ServiceReceipt.tblReceiptBox();
            //    objtbl.Active = 0;
            //    objtbl.FolderNo = Convert.ToInt64(Global.FolderNo);
            //    objtbl.CartonNo = Convert.ToString(Global.CatronNo);
            //    //objtbl.Status = "Receipt";
            //    // objtbl.FormNo = Global.FormNo;
            //    if (wsReceiptClient.UpdateFolderNORecordInReceiptBox(objtbl))
            //    {
            //        txtCartonNo.Text = Convert.ToString(Global.CatronNo);
            //        txtFolderNo.Text = Convert.ToString(Global.FolderNo);
            //        txtFormNo.Text = Convert.ToString(wsReceiptClient.GetMaxFormNoAgainstFolderNoFromtblActiveReceipt(Global.FolderNo, Global.CatronNo) + 1);
            //    }
            //}
        }

        private void ucReceipt_Load(object sender, EventArgs e)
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
            gbAudit.Visible = false;
            rbtnAccept.Checked = false;
            rbtnReject.Checked = false;

            GetDailyUserwiseProductivityCount();

            BindDDLAgency();
            lblDisplayCAFStatus.Text = string.Empty;
            txtCafBarcode.Focus();
            BindRejectReasons();
        }

        private void tClose_Click(object sender, EventArgs e)
        {
            try
            {
                this.Dispose();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        System.Threading.Timer _timeoutTimer;
        string _caption;
        FrmMessagebox f = new FrmMessagebox();

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (Valid())
            {
                btnSave.Enabled = false;
                DateTime _serverDate = wsReceiptClient.GetServerDate();
                string _Message = string.Empty;

                int agencyId = Convert.ToInt32(cmbAgency.SelectedValue);
                int cafStatusId = Convert.ToInt32(lbl_CAFStatusId.Text);    
                long? churnDumpId = Convert.ToInt64(lbl_DumpId.Text);
                long mobileNo = Convert.ToInt64(txtMobileNo.Text);
                string customerName = Convert.ToString(txtCustomerName.Text).Trim();
                int userId = Convert.ToInt32(FormMDI.LoginId);
                string cafBarcode = Convert.ToString(txtCAFBarcodeUser.Text).Trim();
                int? returnStatus = 0;
                string CAFBarcdeEntryStatus = string.Empty;
                int Status;
                string RejectReasons = "";
                long WHCartonNo = 0;
                if (!String.IsNullOrEmpty(cmbActiveCartons.Text))
                {
                    WHCartonNo = Convert.ToInt64(cmbActiveCartons.Text);
                }
                if (rbtnAccept.Checked==true)
                {
                    Status = 1;
                    cafStatusId = 7;
                    foreach (int i in clbRejectReasons.CheckedIndices)
                    {
                        clbRejectReasons.SetItemCheckState(i, CheckState.Unchecked);
                    }
                }
                else if (rbtnReject.Checked == true)
                {
                    Status = 2;
                    cafStatusId = 8;
                    foreach (object itemChecked in clbRejectReasons.CheckedItems)
                    {
                        if (clbRejectReasons.GetItemCheckState(clbRejectReasons.Items.IndexOf(itemChecked)) == CheckState.Checked)
                            RejectReasons = RejectReasons + clbRejectReasons.GetItemText(itemChecked) + ", ";
                        if (clbRejectReasons.CheckedItems.Count == 1)
                        {
                            RejectReasons = RejectReasons.Split(',')[0];
                        }
                    }
                }
                else
                {
                    Status = 0;
                    foreach (int i in clbRejectReasons.CheckedIndices)
                    {
                        clbRejectReasons.SetItemCheckState(i, CheckState.Unchecked);
                    }
                }


                //Code change by Subodh on 15-Nov-2018 to get CAFBarcode Entry Status
                if (txtCAFBarcodeUser.Enabled == false)
                {
                    CAFBarcdeEntryStatus = "Database";
                }
                else if (txtCAFBarcodeUser.Enabled == true && txtCAFBarcodeUser.Text.Trim().Length == 0)
                {
                    CAFBarcdeEntryStatus = "Auto";
                }
                else if (txtCAFBarcodeUser.Enabled == true && txtCAFBarcodeUser.Text.Trim().Length > 0)
                {
                    CAFBarcdeEntryStatus = "Manual";
                }


                if (Convert.ToInt32(lbl_CAFStatusId.Text) == 1)
                {
                    objCartonDetails_Active = wsReceiptClient.GetWarehouseCartonDetails_Active(cafBarcode, mobileNo, Convert.ToInt32(FormMDI.LoginId), cafStatusId);
                    WHCartonNo = Convert.ToInt64(objCartonDetails_Active.CartonNo);
                }
                

                //insert data
                wsReceiptClient.InsertIntotblWarehouseReceipt(agencyId, Convert.ToInt32(cafStatusId), mobileNo, cafBarcode, customerName, userId, Convert.ToInt64(churnDumpId), Convert.ToInt64(WHCartonNo), CAFBarcdeEntryStatus, Status, RejectReasons, out _Message, out returnStatus);
                if (returnStatus == 1)
                {
                    if (Convert.ToInt32(lbl_CAFStatusId.Text) == 1)
                    {
                        MsgBox.Show("Carton No. : " + objCartonDetails_Active.CartonNo + "\nFolder No. : " + objCartonDetails_Active.FolderNo + "\nForm No. : " + objCartonDetails_Active.FormNo + "", "Information", MsgBox.Buttons.OK, MsgBox.Icon.Info);
                    }
                    timerUnlockConfirmation.Start();
                    swUnlock = new Stopwatch();
                    swUnlock.Reset();
                    swUnlock.Start();

                    _timeoutTimer = new System.Threading.Timer(OnTimerElapsed,
                    null, 30000, System.Threading.Timeout.Infinite);
                    f = new FrmMessagebox();
                    f.ControlBox = false;
                    f._MsgText = _Message;
                    if (_Message.Contains("is full."))
                    {
                        f.Width = 400;
                    }
                    else if (_Message.Contains("is complete."))
                    {
                        f.Width = 1200;
                    }

                    f.ShowDialog();
                    //f.Dispose();
                    //MessageBox.Show("Hello", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                if (Convert.ToInt32(lbl_CAFStatusId.Text) == 1)
                {
                    MsgBox.Show("Carton No. : " + objCartonDetails_Active.CartonNo + "\nFolder No. : " + objCartonDetails_Active.FolderNo + "\nForm No. : " + objCartonDetails_Active.FormNo + "", "Information", MsgBox.Buttons.OK, MsgBox.Icon.Info);
                }
                txtCafBarcode.Text = "";

                ResetData();
                if (!txtMobileNo.Enabled || txtCafBarcode.Text == string.Empty)
                {
                    txtMobileNo.Text = string.Empty;
                }

                if (chkMobileEditable.Checked)
                {
                    txtMobileNo.Focus();
                }
                else
                {
                    txtCafBarcode.Focus();
                }

                //txtMobileNo.Enabled = false;
                btnSave.Enabled = false;
                //chkMobileEditable.Checked = false;
                cmbActiveCartons.SelectedText = "";
                cmbActiveCartons.DataSource = null;
                cmbActiveCartons.Items.Clear();
                lblDisplayCAFStatus.Text = "-";
                GetDailyUserwiseProductivityCount();
            }
        }


        private void EnableDisablePanelContents(Panel panel, bool enabled)
        {
            foreach (Control ctrl in panel.Controls)
            {
                ctrl.Enabled = enabled;
            }
        }

        private void timerUnlockConfirmation_Tick(object sender, EventArgs e)
        {
            if (swUnlock.Elapsed.Seconds >= 30)
            {
                //f.Dispose();
                f.ControlBox = true;

                if (swUnlock.IsRunning)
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
            //Code change by Subodh on 15-Nov-20118 to do not validate CAFBarcode
            //if (txtCafBarcode.Text == string.Empty)
            //{
            //    MessageBox.Show("Enter the CAF Barcode.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    txtCafBarcode.Focus();
            //    return false;
            //}

            //if (txtCAFBarcodeUser.Text.Trim().Length > 0 && txtCAFBarcodeUser.Text.Trim().Length != 9)
            //{
            //    MessageBox.Show("Please Enter valid CAF Barcode.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    txtCAFBarcodeUser.Focus();
            //    return false;
            //}

            if (rbtnReject.Checked==true && clbRejectReasons.CheckedItems.Count==0)
            {
                MessageBox.Show("Please Select Atleast One Reject Reason", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //clbRejectReasons.Focus();
                return false;
            }
            return true;
        }

        private void btnReset_Click(object sender, EventArgs e)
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

            lbl_DumpId.Text = string.Empty;
            lbl_CAFStatusId.Text = string.Empty;
            ResetData();
            txtCafBarcode.Text = string.Empty;
            txtMobileNo.Text = string.Empty;
            txtMobileNo.Enabled = false;
            txtCafBarcode.Focus();
            chkMobileEditable.Checked = false;

            cmbActiveCartons.SelectedText = "";
            cmbActiveCartons.DataSource = null;
            cmbActiveCartons.Items.Clear();
            lblDisplayCAFStatus.Text = "-";

            gbAudit.Visible = false;
            rbtnAccept.Checked = false;
            rbtnReject.Checked = false;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            try
            {
                this.Dispose();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void txtOldBarcode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtCafBarcode.Text != string.Empty && e.KeyChar == 13)
            {
                SetFormDataOnCAFBarcode();
            }
        }

        private void txtOldBarcode_TextChanged(object sender, EventArgs e)
        {
            ResetData();
            if (!txtMobileNo.Enabled || txtCafBarcode.Text == string.Empty)
            {
                txtMobileNo.Text = string.Empty;
            }
        }

        private void MyTimer_Tick(object sender, EventArgs e)
        {
            MyTimer.Stop();
            Msg.Dispose();

        }

        private void txtCafBarcode_Leave(object sender, EventArgs e)
        {
            //  SetFormDataOnCAFBarcode();
        }

        //Get Data on Caf barcode and set to form controls
        private void SetFormDataOnCAFBarcode()
        {
            if (txtCafBarcode.Text != string.Empty)
            {
                string _Message = string.Empty;
                int? returnStatus = 0;
                lbl_DumpId.Text = string.Empty;
                lbl_CAFStatusId.Text = string.Empty;
                long? CartonNo = 0;
                long? FolderNo = 0;
                long? FormNo = 0;
                try
                {
                    lstDumpDetailsOnCAFBarcode = new List<STP_Receipt_GetMultipleDumpDetailsOnCafBarcodeResult>();
                    lstDumpDetailsOnCAFBarcode = wsReceiptClient.GetMultipleDumpDetailsOnCafBarcode(txtCafBarcode.Text.Trim().Replace("_", "").TrimStart('0'), Convert.ToInt32(FormMDI.LoginId), out CartonNo, out FolderNo, out FormNo, out returnStatus, out _Message).ToList();
                    if (lstDumpDetailsOnCAFBarcode.Count == 0)
                    {
                        //record not found
                        if (returnStatus == 2)
                        {
                            txtMobileNo.Text = string.Empty;
                            chkMobileEditable.Checked = true;
                            //txtMobileNo.Enabled = true;
                            //txtMobileNo.Focus();
                        }
                        else
                            txtMobileNo.Enabled = false;
                        MessageBox.Show(_Message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtCafBarcode.Text = string.Empty;
                        return;
                    }
                    else if (lstDumpDetailsOnCAFBarcode.Count == 1)
                    {
                        objCartonDetails = wsReceiptClient.GetWarehouseCartonDetails(Convert.ToString(lstDumpDetailsOnCAFBarcode[0].CAFBarcode), Convert.ToInt64(lstDumpDetailsOnCAFBarcode[0].MobileNo), Convert.ToInt32(FormMDI.LoginId));

                        lbl_DumpId.Text = Convert.ToString(lstDumpDetailsOnCAFBarcode[0].InwardID);
                        lbl_CAFStatusId.Text = Convert.ToString(lstDumpDetailsOnCAFBarcode[0].CAFStatusID);
                        txtMobileNo.Text = Convert.ToString(lstDumpDetailsOnCAFBarcode[0].MobileNo);
                        cmbAgency.SelectedValue = lstDumpDetailsOnCAFBarcode[0].AgencyID;
                        txtCartonNo.Text = Convert.ToString(lstDumpDetailsOnCAFBarcode[0].CartonNo);
                        txtFolderNo.Text = Convert.ToString(lstDumpDetailsOnCAFBarcode[0].FolderNo);
                        txtFormNo.Text = Convert.ToString(lstDumpDetailsOnCAFBarcode[0].FormNo);
                        txtCustomerName.Text = Convert.ToString(lstDumpDetailsOnCAFBarcode[0].CustomerName);
                        lblDisplayCAFStatus.Font = new Font("Verdana", 72f);
                        lblDisplayCAFStatus.Text = lstDumpDetailsOnCAFBarcode[0].DisplayLabel;

                        //Code change by Subodh on 15-Nov-2018 to display CAFBarcode for user.
                        txtCAFBarcodeUser.Enabled = false;
                        txtCAFBarcodeUser.Text = Convert.ToString(lstDumpDetailsOnCAFBarcode[0].CAFBarcode);

                        //set back color
                        Global.CAFStatusColor color = Global.GetEnumValue<Global.CAFStatusColor>(Convert.ToInt32(lstDumpDetailsOnCAFBarcode[0].CAFStatusID));
                        Global.SetBackColor(color, this);
                        if (lstDumpDetailsOnCAFBarcode[0].CAFStatusID != 3 && lstDumpDetailsOnCAFBarcode[0].CAFStatusID != 4)
                        {
                            Global.SetForeColor(color, lblDisplayCAFStatus);
                        }
                        else
                        {
                            lblDisplayCAFStatus.ForeColor = System.Drawing.Color.Black;
                        }

                        //if active then audit
                        if (Convert.ToInt32(lbl_CAFStatusId.Text) == 1)
                        {
                            gbAudit.Visible = true;
                            rbtnAccept.Checked = true;
                        }
                        else
                        {
                            gbAudit.Visible = false;
                            rbtnAccept.Checked = false;
                        }

                        //Get Warehouse Carton Folder and Form No
                        if (Convert.ToInt32(lbl_CAFStatusId.Text) != 1)
                        {
                            BindActiveWarehouseCartonList(txtCafBarcode.Text.Trim().Replace("_", ""), Convert.ToInt32(FormMDI.LoginId), Convert.ToInt32(lstDumpDetailsOnCAFBarcode[0].CAFStatusID));
                        }
                        

                        btnSave.Enabled = true;
                        btnSave.Focus();
                    }
                    else
                    {
                        //Multiple records found against mobile number then user will select single record
                        frmDumpRecordSelectionOnCAFBarcode objfrm = new frmDumpRecordSelectionOnCAFBarcode(lstDumpDetailsOnCAFBarcode);
                        objfrm.ShowDialog();
                        if (objfrm.DialogResult == DialogResult.OK)
                        {
                            if (objfrm.objSelectedChurnData != null)
                            {
                                objCartonDetails = wsReceiptClient.GetWarehouseCartonDetails(Convert.ToString(objfrm.objSelectedChurnData.CAFBarcode), Convert.ToInt64(objfrm.objSelectedChurnData.MobileNo), Convert.ToInt32(FormMDI.LoginId));

                                lbl_DumpId.Text = Convert.ToString(objfrm.objSelectedChurnData.InwardID);
                                lbl_CAFStatusId.Text = Convert.ToString(objfrm.objSelectedChurnData.CAFStatusID);
                                txtMobileNo.Text = Convert.ToString(objfrm.objSelectedChurnData.MobileNo);
                                cmbAgency.SelectedValue = objfrm.objSelectedChurnData.AgencyID;
                                txtCartonNo.Text = Convert.ToString(objfrm.objSelectedChurnData.CartonNo);
                                txtFolderNo.Text = Convert.ToString(objfrm.objSelectedChurnData.FolderNo);
                                txtFormNo.Text = Convert.ToString(objfrm.objSelectedChurnData.FormNo);
                                txtCustomerName.Text = Convert.ToString(objfrm.objSelectedChurnData.CustomerName);
                                lblDisplayCAFStatus.Font = new Font("Verdana", 72f);
                                lblDisplayCAFStatus.Text = objfrm.objSelectedChurnData.DisplayLabel;

                                //Code change by Subodh on 15-Nov-2018 to display CAFBarcode for user.
                                txtCAFBarcodeUser.Enabled = false;
                                txtCAFBarcodeUser.Text = Convert.ToString(objfrm.objSelectedChurnData.CAFBarcode);

                                //set back color
                                Global.CAFStatusColor color = Global.GetEnumValue<Global.CAFStatusColor>(Convert.ToInt32(lbl_CAFStatusId.Text));
                                Global.SetBackColor(color, this);
                                if (Convert.ToInt32(lbl_CAFStatusId.Text) != 3 && Convert.ToInt32(lbl_CAFStatusId.Text) != 4)
                                {
                                    Global.SetForeColor(color, lblDisplayCAFStatus);
                                }
                                else
                                {
                                    lblDisplayCAFStatus.ForeColor = System.Drawing.Color.Black;
                                }

                                //if active then audit
                                if (Convert.ToInt32(lbl_CAFStatusId.Text) == 1)
                                {
                                    gbAudit.Visible = true;
                                }

                                //Get Warehouse Carton Folder and Form No
                                if (Convert.ToInt32(lbl_CAFStatusId.Text) != 1)
                                {
                                    BindActiveWarehouseCartonList(txtCafBarcode.Text.Trim(), Convert.ToInt32(FormMDI.LoginId), Convert.ToInt32(objfrm.objSelectedChurnData.CAFStatusID));
                                }
                                

                                btnSave.Enabled = true;
                                btnSave.Focus();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        //Bind agency
        public void BindDDLAgency()
        {
            try
            {
                objListtblAgencyMaster = wsReceiptClient.GetAllAgencies();

                if (objListtblAgencyMaster != null)
                {
                    tblAgencyMaster FirstElement = new tblAgencyMaster();
                    FirstElement.AgencyID = 0;
                    FirstElement.AgencyName = "--Select--";
                    objListtblAgencyMaster.Insert(0, FirstElement);
                    cmbAgency.DataSource = objListtblAgencyMaster;
                    cmbAgency.DisplayMember = "AgencyName";
                    cmbAgency.ValueMember = "AgencyID";

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void txtMobileNo_TextChanged(object sender, EventArgs e)
        {

            if (txtMobileNo.Text != string.Empty && txtMobileNo.Text.Length == 10 && txtMobileNo.Enabled)
            {
                ResetData();
                string _Message = string.Empty;
                try
                {
                    lstDumpDetailOnMobile = wsReceiptClient.GetDumpDetailsOnMobileNo(Convert.ToInt64(txtMobileNo.Text.Trim()), out _Message).ToList();
                    if (lstDumpDetailOnMobile.Count == 0)
                    {
                        //no record found
                        MessageBox.Show(_Message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        ResetData();
                        txtMobileNo.Text = string.Empty;
                        txtMobileNo.Focus();
                        return;
                    }
                    else if (lstDumpDetailOnMobile.Count == 1)
                    {
                        objCartonDetails = wsReceiptClient.GetWarehouseCartonDetails(Convert.ToString(lstDumpDetailOnMobile[0].CAFBarcode), Convert.ToInt64(lstDumpDetailOnMobile[0].MobileNo), Convert.ToInt32(FormMDI.LoginId));

                        lbl_DumpId.Text = Convert.ToString(lstDumpDetailOnMobile[0].InwardID);
                        lbl_CAFStatusId.Text = Convert.ToString(lstDumpDetailOnMobile[0].CAFStatusID);
                        txtCafBarcode.Text = Convert.ToString(lstDumpDetailOnMobile[0].CAFBarcode);
                        txtMobileNo.Text = Convert.ToString(lstDumpDetailOnMobile[0].MobileNo);
                        //txtWHCartonNo.Text = Convert.ToString(objCartonDetails.CartonNo);
                        //txtWHFolderNo.Text = Convert.ToString(objCartonDetails.FolderNo);
                        //txtWHFormNo.Text = Convert.ToString(objCartonDetails.FormNo);

                        cmbAgency.SelectedValue = lstDumpDetailOnMobile[0].AgencyID;
                        txtCartonNo.Text = Convert.ToString(lstDumpDetailOnMobile[0].CartonNo);
                        txtFolderNo.Text = Convert.ToString(lstDumpDetailOnMobile[0].FolderNo);
                        txtFormNo.Text = Convert.ToString(lstDumpDetailOnMobile[0].FormNo);
                        txtCustomerName.Text = Convert.ToString(lstDumpDetailOnMobile[0].CustomerName);
                        lblDisplayCAFStatus.Font = new Font("Verdana", 72f);
                        lblDisplayCAFStatus.Text = lstDumpDetailOnMobile[0].DisplayLabel;



                        //set back color
                        Global.CAFStatusColor color = Global.GetEnumValue<Global.CAFStatusColor>(Convert.ToInt32(lbl_CAFStatusId.Text));
                        Global.SetBackColor(color, this);
                        if (Convert.ToInt32(lbl_CAFStatusId.Text) != 3 && Convert.ToInt32(lbl_CAFStatusId.Text) != 4)
                        {
                            Global.SetForeColor(color, lblDisplayCAFStatus);

                        }
                        else
                        {
                            lblDisplayCAFStatus.ForeColor = System.Drawing.Color.Black;
                        }

                        //if active then audit
                        if (Convert.ToInt32(lbl_CAFStatusId.Text) == 1)
                        {
                            gbAudit.Visible = true;
                            rbtnAccept.Checked = true;
                        }

                        //Get Warehouse Carton Folder and Form No
                        if (Convert.ToInt32(lbl_CAFStatusId.Text) != 1)
                        {
                            BindActiveWarehouseCartonList(txtCafBarcode.Text.Trim(), Convert.ToInt32(FormMDI.LoginId), Convert.ToInt32(lstDumpDetailOnMobile[0].CAFStatusID));
                        }
                        

                        //Code change by Subodh on 15-Nov-2018 to display CAFBarcode for user.
                        if (!string.IsNullOrEmpty(Convert.ToString(lstDumpDetailOnMobile[0].CAFBarcode)))//CAFBarcode is not null
                        {
                            txtCAFBarcodeUser.Enabled = false;
                            txtCAFBarcodeUser.Text = Convert.ToString(lstDumpDetailOnMobile[0].CAFBarcode);
                            btnSave.Focus();
                        }
                        else //CAFBarcode is null
                        {
                            txtCAFBarcodeUser.Enabled = true;
                            txtCAFBarcodeUser.Text = string.Empty;
                            txtCAFBarcodeUser.Focus();
                        }
                        btnSave.Enabled = true;
                    }
                    else
                    {
                        //Multiple records found against mobile number then user will select single record
                        frmDumpRecordSelectionOnMobile objfrm = new frmDumpRecordSelectionOnMobile(lstDumpDetailOnMobile);
                        objfrm.ShowDialog();
                        if (objfrm.DialogResult == DialogResult.OK)
                        {
                            if (objfrm.objSelectedChurnData != null)
                            {
                                objCartonDetails = wsReceiptClient.GetWarehouseCartonDetails(Convert.ToString(objfrm.objSelectedChurnData.CAFBarcode), Convert.ToInt64(objfrm.objSelectedChurnData.MobileNo), Convert.ToInt32(FormMDI.LoginId));

                                lbl_DumpId.Text = Convert.ToString(objfrm.objSelectedChurnData.InwardID);
                                lbl_CAFStatusId.Text = Convert.ToString(objfrm.objSelectedChurnData.CAFStatusID);
                                txtCafBarcode.Text = Convert.ToString(objfrm.objSelectedChurnData.CAFBarcode);
                                //txtWHCartonNo.Text = Convert.ToString(objCartonDetails.CartonNo);
                                //txtWHFolderNo.Text = Convert.ToString(objCartonDetails.FolderNo);
                                //txtWHFormNo.Text = Convert.ToString(objCartonDetails.FormNo);
                                cmbAgency.SelectedValue = objfrm.objSelectedChurnData.AgencyID;
                                txtCartonNo.Text = Convert.ToString(objfrm.objSelectedChurnData.CartonNo);
                                txtFolderNo.Text = Convert.ToString(objfrm.objSelectedChurnData.FolderNo);
                                txtFormNo.Text = Convert.ToString(objfrm.objSelectedChurnData.FormNo);
                                txtCustomerName.Text = Convert.ToString(objfrm.objSelectedChurnData.CustomerName);
                                lblDisplayCAFStatus.Font = new Font("Verdana", 72f);
                                lblDisplayCAFStatus.Text = objfrm.objSelectedChurnData.DisplayLabel;



                                //set back color
                                Global.CAFStatusColor color = Global.GetEnumValue<Global.CAFStatusColor>(Convert.ToInt32(lbl_CAFStatusId.Text));
                                Global.SetBackColor(color, this);
                                if (Convert.ToInt32(lbl_CAFStatusId.Text) != 3 && Convert.ToInt32(lbl_CAFStatusId.Text) != 4)
                                {
                                    Global.SetForeColor(color, lblDisplayCAFStatus);

                                }
                                else
                                {
                                    lblDisplayCAFStatus.ForeColor = System.Drawing.Color.Black;
                                }

                                //if active then audit
                                if (Convert.ToInt32(lbl_CAFStatusId.Text) == 1)
                                {
                                    gbAudit.Visible = true;
                                    rbtnAccept.Checked = true;
                                }

                                //Get Warehouse Carton Folder and Form No
                                if (Convert.ToInt32(lbl_CAFStatusId.Text) != 1)
                                {
                                    BindActiveWarehouseCartonList(txtCafBarcode.Text.Trim(), Convert.ToInt32(FormMDI.LoginId), Convert.ToInt32(objfrm.objSelectedChurnData.CAFStatusID));
                                }
                                

                                //Code change by Subodh on 15-Nov-2018 to display CAFBarcode for user.
                                if (!string.IsNullOrEmpty(Convert.ToString(objfrm.objSelectedChurnData.CAFBarcode)))//CAFBarcode is not null
                                {
                                    txtCAFBarcodeUser.Enabled = false;
                                    txtCAFBarcodeUser.Text = Convert.ToString(objfrm.objSelectedChurnData.CAFBarcode);
                                    btnSave.Focus();
                                }
                                else //CAFBarcode is null
                                {
                                    txtCAFBarcodeUser.Enabled = true;
                                    txtCAFBarcodeUser.Text = string.Empty;
                                    txtCAFBarcodeUser.Focus();
                                }
                                btnSave.Enabled = true;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw;
                }

            }
            //else
            //{
            //    ResetData();
            //}
        }

        private void ResetData()
        {
            cmbAgency.SelectedIndex = 0;
            txtCartonNo.Text = string.Empty;
            txtFolderNo.Text = string.Empty;
            txtFormNo.Text = string.Empty;
            txtCustomerName.Text = string.Empty;
            txtCAFBarcodeUser.Text = string.Empty;
            //List<STP_Receipt_GetMaxActiveFolderFormNoOnCartonNoResult> objnull = new List<STP_Receipt_GetMaxActiveFolderFormNoOnCartonNoResult>();
            //cmbActiveCartons.DataSource = objnull;
            //cmbActiveCartons.Text = "";
            txtWHCartonNo.Text = string.Empty;
            lblWHFolderNo.Text = "0";
            lblWHFormNo.Text = "0";
            lblReceiptDoneCount.Text = "0";
            btnSave.Enabled = false;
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
            lblDisplayCAFStatus.Text = "";

            foreach (int i in clbRejectReasons.CheckedIndices)
            {
                clbRejectReasons.SetItemCheckState(i, CheckState.Unchecked);
            }
            gbAudit.Visible = false;
            rbtnAccept.Checked = false;
            rbtnReject.Checked = false;
        }

        private void chkMobileEditable_CheckedChanged(object sender, EventArgs e)
        {
            if (chkMobileEditable.Checked)
            {
                txtMobileNo.Enabled = true;
                txtMobileNo.Focus();
            }
            else
            {
                txtMobileNo.Enabled = false;
            }
        }

        //get all active cartons of user
        public void BindActiveWarehouseCartonList(string CafBarcode, int? UserId, int? CafStatusId)
        {
            try
            {
                objActiveCartons = wsReceiptClient.GetActiveWarehouseCartonListOnUserID(CafBarcode, UserId, CafStatusId).ToList();

                if (objActiveCartons.Count > 0)
                {
                    cmbActiveCartons.DisplayMember = "CartonNo";
                    cmbActiveCartons.DataSource = objActiveCartons;

                    //if (lblWHFolderNo.Text.Trim() == "01" && lblWHFormNo.Text.Trim() == "001")
                    if (lblWHFormNo.Text.Trim() == "001")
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
                    // cmbActiveCartons.ValueMember = "CartonNo";
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cmbActiveCartons_SelectedIndexChanged(object sender, EventArgs e)
        {
            long CartonNo = string.IsNullOrEmpty(cmbActiveCartons.Text) ? 0 : Convert.ToInt64(cmbActiveCartons.Text);
            int? CafStatusId = string.IsNullOrEmpty(lbl_CAFStatusId.Text) ? 0 : Convert.ToInt32(lbl_CAFStatusId.Text);
            int UserId = Convert.ToInt32(FormMDI.LoginId);
            STP_Receipt_GetMaxActiveFolderFormNoOnCartonNoResult objCartonDetails = wsReceiptClient.GetMaxActiveFolderFormNoOnCartonNo(CartonNo, UserId, CafStatusId);
            if (objCartonDetails != null)
            {
                txtWHCartonNo.Text = Convert.ToString(objCartonDetails.CartonNo);
                lblWHFolderNo.Text = Convert.ToString(objCartonDetails.FolderNo).PadLeft(2, '0');
                lblWHFormNo.Text = Convert.ToString(objCartonDetails.FormNo).PadLeft(3, '0');
                lblReceiptDoneCount.Text = Convert.ToString(objCartonDetails.ReceiptDoneCount);
                //btnSave.Focus();
            }
        }

        private void txtWHFormNo_TextChanged(object sender, EventArgs e)
        {
        }

        private void GetDailyUserwiseProductivityCount()
        {
            lblProductivityCount.Text = wsReceiptClient.GetUserwiseDailyProductivityCount(Convert.ToInt32(FormMDI.LoginId)).ToString();
        }

        private void rbtnAccept_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbtnAccept.Checked == true)
                {
                    clbRejectReasons.Visible = false;
                    rbtnReject.Checked = false;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        //
        public void BindRejectReasons()
        {
            try
            {
                objListtblRejectReasons = wsReceiptClient.GetRejectReasons();

                if (objListtblAgencyMaster != null)
                {
                    tblRejectReason FirstElement = new tblRejectReason();
                    clbRejectReasons.DataSource = objListtblRejectReasons;
                    clbRejectReasons.DisplayMember = "RejectReasons";
                    clbRejectReasons.ValueMember = "RejectReasonID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void rbtnReject_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbtnReject.Checked == true)
                {
                    clbRejectReasons.Visible = true;
                    rbtnReject.Checked = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
