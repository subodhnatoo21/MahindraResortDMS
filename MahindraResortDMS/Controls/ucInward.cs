using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MahindraResortDMS.UI.Style;
using MahindraResortDMS.UI.ServiceInward;
using MahindraResortDMS.UI.ServiceReceipt;


namespace MahindraResortDMS.UI.Controls
{
    public partial class ucInward : UserControl
    {
        public ucInward()
        {
            InitializeComponent();
            Painter.Paint(this);
        }
        wsInwardSoapClient wsClient = new wsInwardSoapClient();

        List<STP_Inward_GetDumpDetailsOnCartonNoResult> listChurnDump = new List<STP_Inward_GetDumpDetailsOnCartonNoResult>();
        List<tblAgencyMaster> objListtblAgencyMaster = new List<tblAgencyMaster>();
        List<tblWHType> objListWHType = new List<tblWHType>();
        List<tblBoxCategory> objListBoxCategory = new List<tblBoxCategory>();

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
        private void ucInward_Load(object sender, EventArgs e)
        {
            BindDDLAgency();
            cmbAgency.Focus();
            //txtCartonNo.Focus();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtCartonNo.Text = string.Empty;
            cmbAgency.SelectedIndex = 0;
            if (cmbWHName.SelectedIndex > 0)
                cmbWHName.SelectedIndex = 0;
            lblWHName.Visible = false;
            cmbWHName.Visible = false;
            //listChurnDump = new List<STP_Inward_GetDumpDetailsOnCartonNoResult>();
            //dgvChurnDumpDetails.DataSource = listChurnDump;
            //txtCartonNo.Focus();
            cmbAgency.Focus();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string _Message = string.Empty;
                if (txtCartonNo.Text == string.Empty)
                {
                    MessageBox.Show("Enter the Carton No.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtCartonNo.Focus();
                    return;
                }
                else if (cmbAgency.SelectedIndex == 0)
                {
                    MessageBox.Show("Select the Agency.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmbAgency.Focus();
                    return;
                }

                long mobileNo = string.IsNullOrEmpty(txtCartonNo.Text) ? 0 : Convert.ToInt64(txtCartonNo.Text);

                //listChurnDump = new List<STP_Inward_GetDumpDetailsOnCartonNoResult>();
                //listChurnDump = wsClient.GetChurnDumpDetails(txtCartonNo.Text.Trim(), Convert.ToInt32(cmbAgency.SelectedValue), out _Message).ToList();
                //dgvChurnDumpDetails.DataSource = listChurnDump;


                if (listChurnDump.Count == 0)
                {
                    MessageBox.Show(_Message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtCartonNo.Focus();
                    txtCartonNo.Text = string.Empty;
                    return;
                }

            }
            catch (Exception ex)
            {

                throw;
            }
        }

        //Bind agency
        public void BindDDLAgency()
        {
            try
            {
                wsReceiptSoapClient wsReceiptClient = new wsReceiptSoapClient();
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
                    cmbAgency.SelectedIndex = 1;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        //Inward
        private void btnInward_Click(object sender, EventArgs e)
        {

            if (!validate())
                return;

            int InwardRecordCount = 0;
            string _Message = string.Empty;
            int? returnStatus = 0;
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                //InwardRecordCount = wsClient.GetInwardRecordCountOnCartonNo(txtCartonNo.Text.Trim(), Convert.ToInt32(cmbAgency.SelectedValue), cmbWHName.Text, out _Message);
                //Cursor.Current = Cursors.Default;
                //if (InwardRecordCount > 0)
                //{
                //if (MessageBox.Show(this, InwardRecordCount.ToString() + " Records Found \nAre you sure you want to inward?", "Information", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                //{
                Cursor.Current = Cursors.WaitCursor;
                Convert.ToInt64(FormMDI.LoginId);
                string WHName = string.Empty;
                string BoxCategory = string.Empty;
                if (cmbAgency.Text.ToUpper() == "NSB")
                {
                    WHName = cmbWHName.Text;
                    BoxCategory = cmbBoxCategory.Text;
                }
                else
                {
                    WHName = string.Empty;
                    BoxCategory = string.Empty;
                }
                wsClient.UpdateInwardFlag(txtCartonNo.Text.Trim(), Convert.ToInt32(cmbAgency.SelectedValue), WHName, BoxCategory, Convert.ToInt64(FormMDI.LoginId), out _Message, out returnStatus);
                if (returnStatus == 0)//if not inward or already inwarded then display
                {
                    MessageBox.Show(_Message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                txtCartonNo.Text = "";
                txtCartonNo.Focus();
                //cmbAgency.SelectedIndex = 0;
                Cursor.Current = Cursors.Default;
                // }
                //}
                //else
                //{
                //    MessageBox.Show(_Message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //    txtCartonNo.Text = "";
                //    txtCartonNo.Focus();
                //    cmbAgency.SelectedIndex = 0;
                //    return;
                //}

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Information", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //throw;
            }

            //if (dgvChurnDumpDetails.Rows.Count > 0)
            //{
            //    Convert.ToInt64(FormMDI.LoginId);
            //    wsClient.UpdateInwardFlag(txtCartonNo.Text.Trim(), Convert.ToInt32(cmbAgency.SelectedValue), Convert.ToInt64(FormMDI.LoginId), out _Message);
            //    MessageBox.Show(_Message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    txtCartonNo.Text = "";
            //    txtCartonNo.Focus();
            //    cmbAgency.SelectedIndex = 0;
            //    listChurnDump = new List<STP_Inward_GetDumpDetailsOnCartonNoResult>();
            //    dgvChurnDumpDetails.DataSource = listChurnDump;
            //}
            //else
            //{
            //    MessageBox.Show("Record Not Found", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    txtCartonNo.Focus();
            //    return;
            //}
        }

        private void cmbAgency_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblWHName.Visible = false;
            cmbWHName.Visible = false;

            lblBoxCategory.Visible = false;
            cmbBoxCategory.Visible = false;

            if (cmbAgency.SelectedIndex > 0)
            {
                if (cmbAgency.Text.ToString().ToUpper() == "NSB")
                {
                    lblWHName.Visible = true;
                    cmbWHName.Visible = true;
                    BindDDLWHName(Convert.ToInt32(cmbAgency.SelectedValue));
                    if (cmbWHName.SelectedIndex > 0)
                        cmbWHName.SelectedIndex = 0;

                    lblBoxCategory.Visible = true;
                    cmbBoxCategory.Visible = true;
                    BindDDLBoxCategory();
                    if (cmbBoxCategory.SelectedIndex > 0)
                        cmbBoxCategory.SelectedIndex = 0;
                    cmbWHName.Focus();
                }
                else
                    txtCartonNo.Focus();

            }

        }

        //Bind Warehouse
        public void BindDDLWHName(int AgencyId)
        {
            try
            {
                objListWHType = wsClient.GetAllWHNames(AgencyId).ToList();
                if (objListWHType.Count > 0)
                {
                    tblWHType FirstElement = new tblWHType();
                    FirstElement.ID = 0;
                    FirstElement.WHName = "--Select--";
                    objListWHType.Insert(0, FirstElement);
                    cmbWHName.DisplayMember = "WHName";
                    cmbWHName.ValueMember = "ID";
                    cmbWHName.DataSource = objListWHType;
                  
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //Bind Box Category
        public void BindDDLBoxCategory()
        {
            try
            {
                objListBoxCategory = wsClient.GetAllBoxCategory(Convert.ToInt32(cmbWHName.SelectedValue)).ToList();
                //if (objListBoxCategory.Count > 0)
                //{
                tblBoxCategory FirstElement = new tblBoxCategory();
                FirstElement.BoxCategoryID = 0;
                FirstElement.BoxCategory = "--Select--";
                objListBoxCategory.Insert(0, FirstElement);
                cmbBoxCategory.DataSource = objListBoxCategory;
                cmbBoxCategory.DisplayMember = "BoxCategory";
                cmbBoxCategory.ValueMember = "BoxCategoryID";
                // }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtCartonNo_Leave(object sender, EventArgs e)
        {

            // if()
            // CheckIsInwardAlreadyDone();
            // btnInward.Focus();
            if (txtCartonNo.Text != string.Empty)
            {
                //if (!validate())
                //    return;
                CheckIsInwardAlreadyDone();
            }
            else
            {
                btnInward.Focus();
            }
        }

        private void CheckIsInwardAlreadyDone()
        {
            //if (!validate())
            //    return;


            if (cmbAgency.SelectedIndex == 0)
            {
                MessageBox.Show("Select the Agency.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbAgency.Focus();
                return;
            }
            else if (cmbAgency.Text.ToUpper() == "NSB" && cmbWHName.SelectedIndex <= 0)
            {
                MessageBox.Show("Select the WH-Name", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbWHName.Focus();
                return;
            }
            else if (cmbAgency.Text.ToUpper() == "NSB" && cmbBoxCategory.SelectedIndex <= 0)
            {
                MessageBox.Show("Select the Box Category", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbBoxCategory.Focus();
                return;
            }

            int InwardRecordCount = 0;
            string _Message = string.Empty;
            string WHName = string.Empty;
            string BoxCategory = string.Empty;
            if (cmbAgency.Text.ToUpper() == "NSB")
            {
                WHName = cmbWHName.Text;
                BoxCategory = cmbBoxCategory.Text;
            }
            else
            {
                WHName = string.Empty;
                BoxCategory = string.Empty;
            }

            InwardRecordCount = wsClient.GetInwardRecordCountOnCartonNo(txtCartonNo.Text.Trim(), Convert.ToInt32(cmbAgency.SelectedValue), WHName, BoxCategory, out _Message);

            Cursor.Current = Cursors.Default;
            if (InwardRecordCount == 0)
            {
                MessageBox.Show(_Message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCartonNo.Text = "";
                txtCartonNo.Focus();
                // cmbAgency.SelectedIndex = 0;
                return;
            }
        }

        private bool validate()
        {

            if (cmbAgency.SelectedIndex == 0)
            {
                MessageBox.Show("Select the Agency.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbAgency.Focus();
                return false;
            }
            else if (txtCartonNo.Text == string.Empty)
            {
                MessageBox.Show("Enter the Carton No.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCartonNo.Focus();
                return false;
            }
            else if (cmbAgency.Text.ToUpper() == "NSB" && cmbWHName.SelectedIndex <= 0)
            {
                MessageBox.Show("Select the WH-Name", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbWHName.Focus();
                return false;
            }
            else if (cmbAgency.Text.ToUpper() == "NSB" && cmbBoxCategory.SelectedIndex <= 0)
            {
                MessageBox.Show("Select the Box Category", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbBoxCategory.Focus();
                return false;
            }
            return true;
        }

        private void cmbWHName_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (cmbWHName.SelectedIndex > 0)
            //{
            BindDDLBoxCategory();
            cmbBoxCategory.Focus();
            //if (txtCartonNo.Text != string.Empty)
            //{
            //    CheckIsInwardAlreadyDone();
            //}
            //}
        }
    }
}
