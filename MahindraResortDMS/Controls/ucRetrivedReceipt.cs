using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MahindraResortDMS.UI.ServiceRetrivedReceipt;
using MahindraResortDMS.UI.Classes;
using MahindraResortDMS.UI.Style;

namespace MahindraResortDMS.UI.Controls
{
    public partial class ucRetrivedReceipt : UserControl
    {
        wsRetrivedReceiptSoapClient wsClient = new wsRetrivedReceiptSoapClient();
        STP_Get_RetrivedMobileCAF_DetailsResult STPObj = new STP_Get_RetrivedMobileCAF_DetailsResult();
        string Message = string.Empty;
        long RetrivedID = 0;
        long WarehouseID = 0;
        string _CartonNo = string.Empty;
        byte? _SearchByMobileCAF;


        public ucRetrivedReceipt()
        {
            InitializeComponent();
            if (Convert.ToString(Global.R_FolderNo) != "0")
            {
                tblRetrivedBox objtbl = new tblRetrivedBox();
                objtbl.Active = 0;
                objtbl.FolderNo = Convert.ToInt64(Global.R_FolderNo);
                objtbl.CartonNo = Convert.ToInt64(Global.R_CatronNo);
                objtbl.Status = "Retrived";

                if (wsClient.UpdateFolderNORecord(objtbl))
                {
                    txtCartonNo.Text = Convert.ToString(Global.R_CatronNo);
                    txtFolderNo.Text = Convert.ToString(Global.R_FolderNo);
                    txtFormNo.Text = Convert.ToString(wsClient.GetMaxFormNoAgainstFolderNo(Global.R_FolderNo, Convert.ToInt64(Global.R_CatronNo)) + 1);
                }
            }
            Painter.Paint(this);
        }

        private void tClose_Click(object sender, EventArgs e)
        {
            this.Dispose();

            if (Global.R_FolderNo != 0)
            {
                tblRetrivedBox objtbl = new tblRetrivedBox();
                objtbl.Active = 1;
                objtbl.CartonNo = Global.R_CatronNo;
                objtbl.FolderNo = Global.R_FolderNo;
                objtbl.Status = "Retrived";
                if (wsClient.UpdateFolderNORecord(objtbl))
                { }
                Global.R_FolderNo = 0;
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();

            if (Global.R_FolderNo != 0)
            {
                tblRetrivedBox objtbl = new tblRetrivedBox();
                objtbl.Active = 1;
                objtbl.FolderNo = Global.R_FolderNo;
                objtbl.CartonNo = Global.R_CatronNo;
                objtbl.Status = "Retrived";
                if (wsClient.UpdateFolderNORecord(objtbl))
                { }
                Global.R_FolderNo = 0;
            }
        }

        private void ucRetrivedReceipt_Load(object sender, EventArgs e)
        {
            RetrivedID = 0;
            WarehouseID = 0;
            pnlDetials.Enabled = true;
            txtCAFBarcode.Focus();
        }

        private void ClearAll()
        {
            txtMobileNo.Text = string.Empty;
            txtCustomerName.Text = string.Empty;
            txtGivenTo.Text = string.Empty;
            txtGivenDate.Text = string.Empty;
            txtResonForRetrival.Text = string.Empty;
            txtCAFBarcode.Text = string.Empty;
            txtWHCartonNo.Text = string.Empty;
            txtWHFolderNo.Text = string.Empty;
            txtWHFormNo.Text = string.Empty;

            RetrivedID = 0;
            WarehouseID = 0;
            txtCAFBarcode.Focus();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ClearAll();
            txtMobileNo.Visible = true;
            btnSave.Enabled = true;
        }

        private void txtMobileNo_TextChanged(object sender, EventArgs e)
        {
            if (_SearchByMobileCAF != 0)
            {
                if (txtMobileNo.Text.Length == 10)
                {
                    _SearchByMobileCAF = 1;
                    Fill_Details(e);
                }
            }
        }

        private void Fill_Details(EventArgs e)
        {
            try
            {
                STPObj = new STP_Get_RetrivedMobileCAF_DetailsResult();
                STPObj = wsClient.Get_RetrivedMobileCAF_Details(string.IsNullOrEmpty(txtMobileNo.Text.Trim()) ? 0 : Convert.ToInt64(txtMobileNo.Text.Trim()), Convert.ToString(txtCAFBarcode.Text).Trim(), _SearchByMobileCAF, out Message);

                if (STPObj != null)
                {
                    txtMobileNo.Text = Convert.ToString(STPObj.MobileNo);
                    txtCAFBarcode.Text = Convert.ToString(STPObj.CAFBarcode);
                    txtWHCartonNo.Text = Convert.ToString(STPObj.CartonNo);
                    txtWHFolderNo.Text = Convert.ToString(STPObj.FolderNo);
                    txtWHFormNo.Text = Convert.ToString(STPObj.FormNo);
                    txtCustomerName.Text = Convert.ToString(STPObj.CustomerName);
                    txtGivenTo.Text = Convert.ToString(STPObj.GivenTo);
                    txtGivenDate.Text = Convert.ToDateTime(STPObj.GivenDate).ToString("dd-MMM-yyyy");
                    txtResonForRetrival.Text = Convert.ToString(STPObj.ReasonForRetrival);
                    RetrivedID = Convert.ToInt64(STPObj.RetrivedID);
                    WarehouseID = Convert.ToInt64(STPObj.WarehouseID);
                    btnSave.Focus();
                }
                else
                {
                    txtCustomerName.Text = string.Empty;
                    txtGivenTo.Text = string.Empty;
                    txtGivenDate.Text = string.Empty;
                    txtResonForRetrival.Text = string.Empty;
                    txtWHCartonNo.Text = string.Empty;
                    txtWHFolderNo.Text = string.Empty;
                    txtWHFormNo.Text = string.Empty;
                    RetrivedID = 0;
                    WarehouseID = 0;
                    MessageBox.Show(Message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtMobileNo.Text = string.Empty;
                    txtCAFBarcode.Text = string.Empty;
                    txtCAFBarcode.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally
            {
                _SearchByMobileCAF = null;
            }
        }

        private bool Valid()
        {
            if (Convert.ToInt32(txtFormNo.Text.Trim()) > 100)
            {
                tblRetrivedBox obj = new tblRetrivedBox();
                MessageBox.Show("This folder is full,please select the another folder", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                obj.FolderNo = Convert.ToInt64(txtFolderNo.Text.Trim());
                obj.CartonNo = Convert.ToInt64(txtCartonNo.Text.Trim());
                obj.FormNo = 100;
                obj.Active = 2;
                obj.Status = "Retrived";
                if (wsClient.UpdateFolderNORecord(obj))
                { }
                this.Dispose();
                return false;
            }

            if (txtCAFBarcode.Text == string.Empty && txtMobileNo.Text == string.Empty)
            {
                MessageBox.Show("Enter the CAF Barcode OR Mobile no.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCAFBarcode.Focus();
                return false;
            }
            if (!(String.IsNullOrEmpty(txtMobileNo.Text)))
            {
                if (txtMobileNo.Text.Length < 10)
                {
                    MessageBox.Show("Enter 10 digit mobile no.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtMobileNo.Focus();
                    return false;
                }
            }
            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (Valid())
            {
                btnSave.Enabled = false;
                STPObj = new STP_Get_RetrivedMobileCAF_DetailsResult();
                STPObj.WarehouseID = WarehouseID;
                STPObj.RetrivedID = RetrivedID;
                STPObj.ReceivedCartonNo = Convert.ToInt64(txtCartonNo.Text.Trim());
                STPObj.ReceivedFolderNo = Convert.ToInt64(txtFolderNo.Text.Trim());
                STPObj.ReceivedFormNo = Convert.ToInt64(txtFormNo.Text.Trim());
                STPObj.ReceivedBy = FormMDI.LoginId;
                string _Message = string.Empty;

                if (wsClient.UpdateReceodsInRetrivedAndReceipt(STPObj, out _Message))
                {
                    MessageBox.Show(_Message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    long _FormNo = Convert.ToInt64(txtFormNo.Text.Trim()) + 1;

                    tblRetrivedBox obj = new tblRetrivedBox();

                    if (Convert.ToInt64(_FormNo) > 100)
                    {
                        if (MessageBox.Show("This folder Is Completed.Do you want to select new folder?", "Folder Finished", MessageBoxButtons.YesNo) == DialogResult.Yes)
                        {
                            FormMDI f = (FormMDI)this.ParentForm;
                            obj.FolderNo = Convert.ToInt64(txtFolderNo.Text.Trim());
                            obj.CartonNo = Convert.ToInt64(txtCartonNo.Text.Trim());
                            obj.FormNo = 100;
                            obj.Active = 2;
                            obj.Status = "Retrived";
                            if (wsClient.UpdateFolderNORecord(obj))
                            { }
                            ClearAll();
                            this.Dispose();
                            Global.R_FolderNo = 0;
                            f.retrievalReceiptToolStripMenuItem_Click(sender, e);

                        }
                        else
                        {

                            obj.FolderNo = Convert.ToInt64(txtFolderNo.Text.Trim());
                            obj.CartonNo = Convert.ToInt64(txtCartonNo.Text.Trim());
                            obj.FormNo = 100;
                            obj.Active = 2;
                            obj.Status = "Retrived";
                            if (wsClient.UpdateFolderNORecord(obj))
                            { }
                            this.Dispose();
                            Global.R_FolderNo = 0;

                        }
                    }
                    else
                    {
                        obj.FolderNo = Convert.ToInt64(txtFolderNo.Text.Trim());
                        obj.CartonNo = Convert.ToInt64(txtCartonNo.Text.Trim());
                        obj.FormNo = Convert.ToInt64(txtFormNo.Text.Trim());
                        obj.Active = 0;
                        obj.Status = "Retrived";
                        txtFormNo.Text = Convert.ToString(Convert.ToInt32(txtFormNo.Text.Trim()) + 1);
                        if (wsClient.UpdateFolderNORecord(obj))
                        { }
                    }
                    ClearAll();
                    btnSave.Enabled = true;
                    txtMobileNo.Visible = true;
                }
                else
                {
                    MessageBox.Show(_Message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtMobileNo.Visible = true;
                    txtMobileNo.Text = string.Empty;
                    txtMobileNo.Focus();
                    btnSave.Enabled = true;
                }
            }
        }

        private void txtCAFBarcode_TextChanged(object sender, EventArgs e)
        {
            if (txtCAFBarcode.Text.Trim().Length == 8 || txtCAFBarcode.Text.Trim().Length == 9 || txtCAFBarcode.Text.Trim().Length == 10)
            {
                if (_SearchByMobileCAF != 0)
                {
                    _SearchByMobileCAF = 0;
                    Fill_Details(e);
                }
            }
        }
    }
}
