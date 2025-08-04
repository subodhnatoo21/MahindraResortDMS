using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MahindraResortDMS.UI.Style;
using MahindraResortDMS.UI.ServiceCartonConfiguration;


namespace MahindraResortDMS.UI.Controls
{
    public partial class ucCartonConfiguration : UserControl
    {
        public ucCartonConfiguration()
        {
            InitializeComponent();
            Painter.Paint(this);
        }

        wsCartonConfigurationSoapClient wsCartonConfiguration = new wsCartonConfigurationSoapClient();
        List<tblAgencyMaster> listAgency = new List<tblAgencyMaster>();
        List<tblAgencyMaster> objListtblAgencyMaster = new List<tblAgencyMaster>();
        List<V_CartonConfiguration> objListCartonConfiguration = new List<V_CartonConfiguration>();
        ArrayOfTblCartonConfiguration lstInsertCartonConfig = new ArrayOfTblCartonConfiguration();

        long configurationId = 0;
        string SelectedAgency = string.Empty;

        //Bind agency
        public void BindDDLAgency()
        {
            try
            {
                objListtblAgencyMaster = new List<tblAgencyMaster>();
                objListtblAgencyMaster = wsCartonConfiguration.GetAllAgencies();

                if (objListtblAgencyMaster != null)
                {
                    ServiceCartonConfiguration.tblAgencyMaster FirstElement = new ServiceCartonConfiguration.tblAgencyMaster();
                    FirstElement.AgencyID = 0;
                    FirstElement.AgencyName = "--Select--";
                    objListtblAgencyMaster.Insert(0, FirstElement);
                    cmbAgency.DisplayMember = "AgencyName";
                    cmbAgency.ValueMember = "AgencyID";
                    cmbAgency.DataSource = objListtblAgencyMaster;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        /// <summary>
        /// Validate Controls
        /// </summary>
        /// <returns></returns>
        private bool Valid()
        {
            if (cmbAgency.SelectedIndex == 0)
            {
                MessageBox.Show(this, "Please select Agency Name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbAgency.Focus();
                return false;
            }
            else if (string.IsNullOrEmpty(txtFolderSize.Text))
            {
                MessageBox.Show(this, "Please enter folder size", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtFolderSize.Focus();
                return false;
            }
            else if (Convert.ToInt32(txtFolderSize.Text) <= 0)
            {
                MessageBox.Show(this, "Please enter valid folder size", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtFolderSize.Focus();
                return false;
            }
            else if (string.IsNullOrEmpty(txtFormSize.Text))
            {
                MessageBox.Show(this, "Please enter form size", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtFormSize.Focus();
                return false;
            }
            else if (Convert.ToInt32(txtFormSize.Text) <= 0)
            {
                MessageBox.Show(this, "Please enter valid form size", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtFormSize.Focus();
                return false;
            }

            return true;
        }

        /// <summary>
        /// Get Configuration By AgencyID
        /// </summary>
        /// <param name="roleId"></param>
        private void GetConfigurationByAgencyID(long agencyId)
        {
            tblCartonConfiguration tblobj = new tblCartonConfiguration();
            tblobj = wsCartonConfiguration.GetCartonConfigurationByAgencyId(agencyId);
            if (tblobj != null)
            {

                txtFolderSize.Text = Convert.ToString(tblobj.FolderSize);
                txtFormSize.Text = Convert.ToString(tblobj.FormSize);

                configurationId = Convert.ToInt64(tblobj.ID);
                SelectedAgency = cmbAgency.Text;
                btnSave.Text = "&Update";
            }
            else
            {

                txtFolderSize.Text = string.Empty;
                configurationId = 0;
                SelectedAgency = string.Empty;
                btnSave.Text = "&Save";

            }
        }

        /// <summary>
        /// Handles Load event of user Control
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ucCartonConfiguration_Load(object sender, EventArgs e)
        {
            // BindDDLAgency();
            BindCartonConfiguration();
            if (dgvCartonConfiguration.Rows.Count > 0)
            {
                dgvCartonConfiguration.Focus();
                dgvCartonConfiguration.CurrentCell = dgvCartonConfiguration.Rows[0].Cells["FolderSize"];
                dgvCartonConfiguration.BeginEdit(true);
            }
            txtFormSize.Text = "100";
        }

        private void cmbAgency_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (cmbAgency.SelectedIndex > 0)
            //{
            long agencyId = Convert.ToInt64(cmbAgency.SelectedValue);
            GetConfigurationByAgencyID(agencyId);
            //}
            //else
            //{

            //}
        }

        /// <summary>
        /// Handles Click event of Save and Updates Records
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSave_Click(object sender, EventArgs e)
        {

            
            //Validation on folder size.
            foreach (DataGridViewRow row in dgvCartonConfiguration.Rows)
            {
                string str = Convert.ToString(row.Cells["FolderSize"].Value);
                if (str == string.Empty || Convert.ToInt32(str) <= 0)
                {
                    MessageBox.Show("Please enter valid folder", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dgvCartonConfiguration.CurrentCell = dgvCartonConfiguration.Rows[row.Index].Cells["FolderSize"];
                    dgvCartonConfiguration.BeginEdit(true);
                    return;
                }
            }
            //get all updated data from grid view.
            GetUpdatedDataOfConfiguration();

            if (lstInsertCartonConfig.Count > 0)
            {
                Cursor.Current = Cursors.WaitCursor;
                //Insert Or Update Carton Configuration.
                if (wsCartonConfiguration.InsertOrUpdatetblCartonConfiguration(lstInsertCartonConfig, Convert.ToInt32(FormMDI.LoginId), Convert.ToDateTime(wsCartonConfiguration.GetServerDate()), Convert.ToInt32(txtFormSize.Text)))
                {
                    MessageBox.Show("Record updated successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    //btnReset_Click(sender, e);
                }
                else
                {
                    MessageBox.Show("Unable to update record ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmbAgency.Focus();
                }
            }
            Cursor.Current = Cursors.Default;

            //if (Valid() == false)
            //{
            //    return;
            //}

            //tblCartonConfiguration tblobj = new tblCartonConfiguration();
            //tblobj.AgencyID = Convert.ToInt32(cmbAgency.SelectedValue);
            //tblobj.FolderSize = Convert.ToInt32(txtFolderSize.Text);
            //tblobj.FormSize = Convert.ToInt32(txtFormSize.Text);
            //tblobj.Active = true;
            //switch (btnSave.Text)
            //{
            //    case "&Save":
            //        tblobj.CreatedBy = Convert.ToInt32(FormMDI.LoginId);
            //        tblobj.CreatedOn = Convert.ToDateTime(wsCartonConfiguration.GetServerDate());

            //        if (wsCartonConfiguration.InsertIntotblCartonConfiguration(tblobj))
            //        {
            //            MessageBox.Show("Record saved successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //            btnReset_Click(sender, e);
            //        }
            //        else
            //        {

            //            MessageBox.Show("Unable to save record ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //            cmbAgency.Focus();
            //        }

            //        break;


            //    case "&Update":
            //        tblobj.ID = configurationId;
            //        tblobj.AgencyID = Convert.ToInt32(cmbAgency.SelectedValue);
            //        tblobj.FolderSize = Convert.ToInt32(txtFolderSize.Text);
            //        tblobj.FormSize = Convert.ToInt32(txtFormSize.Text);
            //        tblobj.ModifiedBy = Convert.ToInt32(FormMDI.LoginId);
            //        tblobj.ModifiedOn = Convert.ToDateTime(wsCartonConfiguration.GetServerDate());
            //        if (SelectedAgency.Trim().ToUpper() == cmbAgency.Text.Trim().ToUpper())
            //        {
            //            if (wsCartonConfiguration.UpdateIntotblCartonConfiguration(tblobj))
            //            {
            //                MessageBox.Show("Record updated successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //                btnReset_Click(sender, e);
            //            }
            //            else
            //            {
            //                MessageBox.Show("Unable to update record ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //                cmbAgency.Focus();
            //            }
            //        }

            //        break;

            //}
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        /// <summary>
        /// Resets all Controls
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnReset_Click(object sender, EventArgs e)
        {

            btnSave.Focus();
            btnSave.Text = "&Save";
            //cmbAgency.SelectedIndex = 0;
            txtFolderSize.Text = string.Empty;
            SelectedAgency = string.Empty;
            configurationId = 0;


        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        public void BindCartonConfiguration()
        {
            try
            {
                objListCartonConfiguration = new List<V_CartonConfiguration>();
                objListCartonConfiguration = wsCartonConfiguration.GetCartonConfiguration().ToList();

                if (objListCartonConfiguration.Count > 0)
                {
                    dgvCartonConfiguration.AutoGenerateColumns = false;
                    dgvCartonConfiguration.DataSource = objListCartonConfiguration;
                   // txtFormSize.Text = objListCartonConfiguration[0].FormSize.ToString();

                    dgvCartonConfiguration.CurrentCell = dgvCartonConfiguration.Rows[0].Cells["FolderSize"];
                    //  dgvCartonConfiguration.BeginEdit(true);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void GetUpdatedDataOfConfiguration()
        {

            lstInsertCartonConfig = new ArrayOfTblCartonConfiguration();
            foreach (DataGridViewRow row in dgvCartonConfiguration.Rows)
            {
                tblCartonConfiguration objAddConfiguration = new tblCartonConfiguration();
                //if (Convert.ToBoolean(row.Cells["Select"].Value) == true)
                //{
                objAddConfiguration.ID = string.IsNullOrEmpty(Convert.ToString(row.Cells["ID"].Value)) ? 0 : Convert.ToInt32(row.Cells["ID"].Value);
                objAddConfiguration.CAFStatusID = string.IsNullOrEmpty(Convert.ToString(row.Cells["CAFStatusID"].Value)) ? 0 : Convert.ToInt32(row.Cells["CAFStatusID"].Value);
                objAddConfiguration.FolderSize = string.IsNullOrEmpty(Convert.ToString(row.Cells["FolderSize"].Value)) ? 0 : Convert.ToInt32(row.Cells["FolderSize"].Value);
                lstInsertCartonConfig.Add(objAddConfiguration);

            }
            //objActivation.Add(objAct);
            //}
        }

        private void dgvCartonConfiguration_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            MessageBox.Show("Please Enter Valid Folder Size", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            e.Cancel = true;
        }


    }
}
