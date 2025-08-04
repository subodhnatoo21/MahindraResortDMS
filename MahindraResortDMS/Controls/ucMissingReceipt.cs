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
using MahindraResortDMS.UI.ServiceMissingReceipt;


namespace MahindraResortDMS.UI.Controls
{
    public partial class ucMissingReceipt : UserControl
    {

        /// <summary>
        /// Code Created By: Ganesh Gurav
        /// Code Created On: 03-Jul-2016
        /// Desc:This form used for doing receipt of Active form.
        /// </summary>
        FrmMessagebox Msg;
        System.Windows.Forms.Timer MyTimer = new System.Windows.Forms.Timer();

        wsMissingReceiptSoapClient wsClient = new wsMissingReceiptSoapClient();
        List<tblAgencyMaster> objListtblAgencyMaster = new List<tblAgencyMaster>();
        STP_MissingReceipt_GetCAFDetailsCafBarcodeResult objCAFDetails = new STP_MissingReceipt_GetCAFDetailsCafBarcodeResult();
        List<STP_MissingReceipt_GetCAFDetailsOnMobileNoResult> lstDumpDetailOnMobile = new List<STP_MissingReceipt_GetCAFDetailsOnMobileNoResult>();
      //  STP_Receipt_GetWarehouseCartonResult objCartonDetails = new STP_Receipt_GetWarehouseCartonResult();

        public ucMissingReceipt()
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

        private void ucMissingReceipt_Load(object sender, EventArgs e)
        {
            btnSave.Enabled = false;
            lbl_InwardId.Text = string.Empty;
            lbl_CAFStatusId.Text = string.Empty;
            BindDDLAgency();
            txtCafBarcode.Focus();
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (Valid())
            {

                btnSave.Enabled = false;
                DateTime _serverDate = wsClient.GetServerDate();
                string _Message = string.Empty;
               
                long? InwardId = Convert.ToInt64(lbl_InwardId.Text);

                int userId = Convert.ToInt32(FormMDI.LoginId);
                string cafBarcode = Convert.ToString(txtCafBarcode.Text);

                //insert data
                if (!wsClient.UpdateMissingFlag(Convert.ToInt64(InwardId), userId, out _Message))
                {
                    MessageBox.Show(_Message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                txtCafBarcode.Text = "";
                txtCafBarcode.Focus();
                txtMobileNo.Enabled = false;
                btnSave.Enabled = false;
                chkMobileEditable.Checked = false;

            }
        }

        private bool Valid()
        {
            if (txtCafBarcode.Text == string.Empty)
            {
                MessageBox.Show("Enter the CAF Barcode.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCafBarcode.Focus();
                return false;
            }

            return true;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            Painter.Paint(this);
            lbl_InwardId.Text = string.Empty;
            lbl_CAFStatusId.Text = string.Empty;
            ResetData();
            txtCafBarcode.Text = string.Empty;
            txtMobileNo.Text = string.Empty;
            txtMobileNo.Enabled = false;
            txtCafBarcode.Focus();
            chkMobileEditable.Checked = false;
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
                lbl_InwardId.Text = string.Empty;
                lbl_CAFStatusId.Text = string.Empty;

                try
                {
                    objCAFDetails = new STP_MissingReceipt_GetCAFDetailsCafBarcodeResult();
                    objCAFDetails = wsClient.GetCAFDetailsOnCafBarcode(txtCafBarcode.Text.Trim(), out returnStatus, out _Message);
                    if (objCAFDetails != null)
                    {

                        lbl_InwardId.Text = Convert.ToString(objCAFDetails.InwardID);
                        lbl_CAFStatusId.Text = Convert.ToString(objCAFDetails.CAFStatusID);
                        txtMobileNo.Text = Convert.ToString(objCAFDetails.MobileNo);

                        cmbAgency.SelectedValue = objCAFDetails.AgencyID;
                        txtCartonNo.Text = Convert.ToString(objCAFDetails.CartonNo);
                        txtFolderNo.Text = Convert.ToString(objCAFDetails.FolderNo);
                        txtFormNo.Text = Convert.ToString(objCAFDetails.FormNo);
                        txtCustomerName.Text = Convert.ToString(objCAFDetails.CustomerName);

                        //set back color
                        //Global.CAFStatusColor color = Global.GetEnumValue<Global.CAFStatusColor>(Convert.ToInt32(objCAFDetails.CAFStatusID));
                        //Global.SetBackColor(color, this);
                        btnSave.Enabled = true;
                        btnSave.Focus();
                    }
                    else
                    {
                        //record not found
                        if (returnStatus == 2)
                        {
                            txtMobileNo.Text = string.Empty;
                            txtMobileNo.Enabled = true;
                            txtMobileNo.Focus();
                        }
                        else
                            txtMobileNo.Enabled = false;
                        MessageBox.Show(_Message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtCafBarcode.Text = string.Empty;
                        return;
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
                objListtblAgencyMaster = wsClient.GetAllAgencies();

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
            ResetData();
            if (txtMobileNo.Text != string.Empty && txtMobileNo.Text.Length == 10 && txtMobileNo.Enabled)
            {
                string _Message = string.Empty;
                int? returnStatus = 0;
                try
                {
                    lstDumpDetailOnMobile = wsClient.GetCAFDetailsOnMobileNo(Convert.ToInt64(txtMobileNo.Text.Trim()),out returnStatus, out _Message).ToList();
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
                       // objCartonDetails = wsClient.GetWarehouseCartonDetails(Convert.ToString(lstDumpDetailOnMobile[0].CAFBarcode), Convert.ToInt32(FormMDI.LoginId));

                        lbl_InwardId.Text = Convert.ToString(lstDumpDetailOnMobile[0].InwardID);
                        lbl_CAFStatusId.Text = Convert.ToString(lstDumpDetailOnMobile[0].CAFStatusID);
                        txtCafBarcode.Text = Convert.ToString(lstDumpDetailOnMobile[0].CAFBarcode);
                        txtMobileNo.Text = Convert.ToString(lstDumpDetailOnMobile[0].MobileNo);


                        cmbAgency.SelectedValue = lstDumpDetailOnMobile[0].AgencyID;
                        txtCartonNo.Text = Convert.ToString(lstDumpDetailOnMobile[0].CartonNo);
                        txtFolderNo.Text = Convert.ToString(lstDumpDetailOnMobile[0].FolderNo);
                        txtFormNo.Text = Convert.ToString(lstDumpDetailOnMobile[0].FormNo);
                        txtCustomerName.Text = Convert.ToString(lstDumpDetailOnMobile[0].CustomerName);

                        //set back color
                       // Global.CAFStatusColor color = Global.GetEnumValue<Global.CAFStatusColor>(Convert.ToInt32(lbl_CAFStatusId.Text));
                       // Global.SetBackColor(color, this);

                        btnSave.Enabled = true;
                        btnSave.Focus();
                    }
                    else
                    {
                        //Multiple records found against mobile number then user will select single record
                        frmMissingReceiptRecordSelectionOnMobile objfrm = new frmMissingReceiptRecordSelectionOnMobile(lstDumpDetailOnMobile);
                        objfrm.ShowDialog();
                        if (objfrm.DialogResult == DialogResult.OK)
                        {
                            if (objfrm.objSelectedCAF != null)
                            {

                                lbl_InwardId.Text = Convert.ToString(objfrm.objSelectedCAF.InwardID);
                                lbl_CAFStatusId.Text = Convert.ToString(objfrm.objSelectedCAF.CAFStatusID);
                                txtCafBarcode.Text = Convert.ToString(objfrm.objSelectedCAF.CAFBarcode);

                                cmbAgency.SelectedValue = objfrm.objSelectedCAF.AgencyID;
                                txtCartonNo.Text = Convert.ToString(objfrm.objSelectedCAF.CartonNo);
                                txtFolderNo.Text = Convert.ToString(objfrm.objSelectedCAF.FolderNo);
                                txtFormNo.Text = Convert.ToString(objfrm.objSelectedCAF.FormNo);
                                txtCustomerName.Text = Convert.ToString(objfrm.objSelectedCAF.CustomerName);

                                //set back color
                                //Global.CAFStatusColor color = Global.GetEnumValue<Global.CAFStatusColor>(Convert.ToInt32(lbl_CAFStatusId.Text));
                                //Global.SetBackColor(color, this);

                                btnSave.Enabled = true;
                                btnSave.Focus();
                            }
                        }
                    }
                }
                catch (Exception)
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
            btnSave.Enabled = false;
            Painter.Paint(this);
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


    }
}
