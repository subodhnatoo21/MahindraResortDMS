using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MahindraResortDMS.UI.Style;
using MahindraResortDMS.UI.ServiceSegregation;
using MahindraResortDMS.UI.ServiceReceipt;


namespace MahindraResortDMS.UI.Controls
{
    public partial class ucSegregation : UserControl
    {
        public ucSegregation()
        {
            InitializeComponent();
            Painter.Paint(this);
        }
        wsSegregationSoapClient wsClient = new wsSegregationSoapClient();
        List<tblAgencyMaster> objListtblAgencyMaster = new List<tblAgencyMaster>();
        List<tblWHType> objListWHType = new List<tblWHType>();
        List<tblBoxCategory> objListBoxCategory = new List<tblBoxCategory>();

        /// <summary>
        /// Handles Load event of user Control
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ucSegregation_Load(object sender, EventArgs e)
        {
            BindDDLAgency();
            cmbAgency.Focus();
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
            txtBarcode.Text = string.Empty;
            cmbAgency.Focus();
        }

        //Inward
        private void btnSave_Click(object sender, EventArgs e)
        {

            if (!validate())
                return;

            // int SegregationRecordCount = 0;
            string _Message = string.Empty;
            // int? returnStatus = 0;
            try
            {
                //Cursor.Current = Cursors.WaitCursor;
                //SegregationRecordCount = wsClient.GetSegregationRecordCountOnCartonNo(txtCartonNo.Text.Trim(), txtBarcode.Text.Trim(), out _Message, out returnStatus);
                //Cursor.Current = Cursors.Default;
                //if (SegregationRecordCount > 0)
                //{
                //if (MessageBox.Show(this, SegregationRecordCount.ToString() + " Records Found \nAre you sure you want to segregation?", "Dialog", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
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
                wsClient.UpdateSegregationFlag(txtCartonNo.Text.Trim(), Convert.ToInt32(cmbAgency.SelectedValue), WHName, BoxCategory, txtBarcode.Text.Trim(), Convert.ToInt64(FormMDI.LoginId), out _Message);
                //  MessageBox.Show(_Message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCartonNo.Text = string.Empty;
                txtBarcode.Text = string.Empty;
                txtCartonNo.Focus();

                Cursor.Current = Cursors.Default;
                //}
                //}
                //else
                //{

                //    MessageBox.Show(_Message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //    txtCartonNo.Text = string.Empty;
                //    txtBarcode.Text = string.Empty;
                //    txtCartonNo.Focus();

                //    return;
                //}

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Information", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //throw;
            }


        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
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

        //Bind agency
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

        private void CheckIsSegregationAlreadyDone()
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



            int SegregationRecordCount = 0;
            string _Message = string.Empty;
            int? returnStatus = 0;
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
            //wsClient.GetSegregationRecordCountOnCartonNo(txtCartonNo.Text.Trim(), txtBarcode.Text.Trim(), out _Message, out returnStatus);
            SegregationRecordCount = wsClient.GetSegregationRecordCountOnCartonNo(txtCartonNo.Text.Trim(), Convert.ToInt32(cmbAgency.SelectedValue), WHName, BoxCategory, txtBarcode.Text.Trim(), out _Message, out returnStatus);
            Cursor.Current = Cursors.Default;
            if (SegregationRecordCount == 0)
            {
                MessageBox.Show(_Message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCartonNo.Text = "";
                txtCartonNo.Focus();
                // cmbAgency.SelectedIndex = 0;
                return;
            }
        }

        private void txtCartonNo_Leave(object sender, EventArgs e)
        {
            //if (txtCartonNo.Text != string.Empty)
            //{
            //    CheckIsSegregationAlreadyDone();
            //    btnSave.Focus();
            //}

            if (txtCartonNo.Text != string.Empty)
            {
                //if (!validate())
                //    return;
                CheckIsSegregationAlreadyDone();
            }
            else
            {
                btnSave.Focus();
            }
        }

        private void cmbWHName_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (cmbWHName.SelectedIndex > 0)
            //{
            //    if (txtCartonNo.Text != string.Empty)
            //    {
            //        CheckIsSegregationAlreadyDone();
            //    }
            //}

            BindDDLBoxCategory();
            cmbBoxCategory.Focus();
        }

        private void txtBarcode_Leave(object sender, EventArgs e)
        {
            if (txtBarcode.Text != string.Empty)
            {
                CheckIsSegregationAlreadyDoneOnPrintedBarcode();
            }
        }

        private void CheckIsSegregationAlreadyDoneOnPrintedBarcode()
        {
            //if (!validate())
            //    return;


            //if (cmbAgency.SelectedIndex == 0)
            //{
            //    MessageBox.Show("Select the Agency.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    cmbAgency.Focus();
            //    return;
            //}
            //else if (cmbAgency.Text.ToUpper() == "NSB" && cmbWHName.SelectedIndex <= 0)
            //{
            //    MessageBox.Show("Select the WH-Name", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    cmbWHName.Focus();
            //    return;
            //}


            int SegregationRecordCount = 0;
            string _Message = string.Empty;
            int? returnStatus = 0;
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
            //wsClient.GetSegregationRecordCountOnCartonNo(txtCartonNo.Text.Trim(), txtBarcode.Text.Trim(), out _Message, out returnStatus);
            SegregationRecordCount = wsClient.GetSegregationRecordCountOnCartonNo(txtCartonNo.Text.Trim(), Convert.ToInt32(cmbAgency.SelectedValue), WHName, BoxCategory, txtBarcode.Text.Trim(), out _Message, out returnStatus);
            Cursor.Current = Cursors.Default;
            if (SegregationRecordCount == 0)
            {
                MessageBox.Show(_Message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtBarcode.Text = "";
                txtBarcode.Focus();
                // cmbAgency.SelectedIndex = 0;
                return;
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

        private bool validate()
        {

            if (txtBarcode.Text == string.Empty)
            {
                if (cmbAgency.SelectedIndex == 0)
                {
                    MessageBox.Show("Select the Agency.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmbAgency.Focus();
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
                else if (txtCartonNo.Text == string.Empty)
                {
                    MessageBox.Show("Enter the Carton No or barcode.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtCartonNo.Focus();
                    return false;
                }
            }
            else if (txtCartonNo.Text == string.Empty && txtBarcode.Text == string.Empty)
            {
                MessageBox.Show("Enter the Carton No or barcode.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCartonNo.Focus();
                return false;
            }
            return true;
        }
    }
}
