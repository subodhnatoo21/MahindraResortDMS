using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MahindraResortDMS.UI.Style;

namespace MahindraResortDMS.UI.Controls
{
    public partial class ucAgencyMaster : UserControl
    {

        public ucAgencyMaster()
        {
            InitializeComponent();
            Painter.Paint(this);
          
        }
        ServiceAgencyMaster.wsAgencyMasterSoapClient wsAgency = new ServiceAgencyMaster.wsAgencyMasterSoapClient();
        List<ServiceAgencyMaster.tblAgencyMaster> listagency = new List<ServiceAgencyMaster.tblAgencyMaster>();
        long _AgencyID = 0;
        string SelectedAgencyName = string.Empty;

        /// <summary>
        /// Handles the Click event of the tClose control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void tClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }



        /// <summary>
        /// Handles the Click event of the btnExit control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        /// <summary>
        /// Gets all region.
        /// </summary>
        public void GetAllRegion()
        {
         
           listagency = wsAgency.GetAllAgencies().ToList();
           lstAgency.DisplayMember = "AgencyName";
           lstAgency.ValueMember = "ID";
           lstAgency.DataSource = listagency;
          

        }

        /// <summary>
        /// Handles the Load event of the ucRegionMaster control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void ucRegionMaster_Load(object sender, EventArgs e)
        {
            GetAllRegion();
        }

        /// <summary>
        /// Handles the Click event of the btnReset control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void btnReset_Click(object sender, EventArgs e)
        {
            GetAllRegion();
            btnSave.Focus();
            btnSave.Text = "&Save";
            lstAgency.SelectedIndex = -1;
            txtAgencyName.Text = "";
             
            _AgencyID = 0;
            txtSearch.Text = "";
            
        }

        /// <summary>
        /// Handles the TextChanged event of the txtSearch control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (txtSearch.Text.Trim() != "")
            {
                string searchString = txtSearch.Text.Trim();
                lstAgency.DataSource = listagency.Where(T => T.AgencyName.ToLower().Contains(searchString.ToLower())).ToList();
                lstAgency.DisplayMember = "AgencyName";
                lstAgency.ValueMember = "ID";
            }
            else
            {
                btnReset_Click(sender, e);
                GetAllRegion();
                txtSearch.Focus();
            }
        }
        /// <summary>
        /// Binds the data.
        /// </summary>
        private void BindData()
        {
            try
            {
                if (lstAgency.SelectedIndex >= 0)
                {
                    long SpokeID = Convert.ToInt32(lstAgency.SelectedValue);
                    btnSave.Text = "&Update";
                    GetRegionDataByID(SpokeID);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Information");
            }
        }



        /// <summary>
        /// Gets the region data by ID.
        /// </summary>
        /// <param name="Agency_ID">The agency_ ID.</param>
        private void GetRegionDataByID(long Agency_ID)
        {
            ServiceAgencyMaster.tblAgencyMaster tblobj = new ServiceAgencyMaster.tblAgencyMaster();
            tblobj = wsAgency.GetAgencyByID(Agency_ID);
            if (tblobj != null)
            {
                txtAgencyName.Text = Convert.ToString(tblobj.AgencyName);
                
                _AgencyID = Convert.ToInt64(tblobj.ID);
                SelectedAgencyName = txtAgencyName.Text;
            }
            else
            {
                txtAgencyName.Text = string.Empty;

                _AgencyID = 0;
                SelectedAgencyName = string.Empty;
            
            }

        }

        /// <summary>
        /// Handles the MouseDoubleClick event of the lstRegion control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.Forms.MouseEventArgs"/> instance containing the event data.</param>
        private void lstRegion_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            BindData();
        }

        /// <summary>
        /// Handles the MouseClick event of the lstRegion control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.Forms.MouseEventArgs"/> instance containing the event data.</param>
        private void lstRegion_MouseClick(object sender, MouseEventArgs e)
        {
            txtAgencyName.Text = string.Empty;
             
            _AgencyID = 0;
            btnSave.Text = "&Save";
            SelectedAgencyName = string.Empty;
        }

        /// <summary>
        /// Handles the Click event of the btnSave control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (Valid() == false)
            {
                return;
            }



            ServiceAgencyMaster.tblAgencyMaster tblobj = new ServiceAgencyMaster.tblAgencyMaster();
            tblobj.AgencyName = txtAgencyName.Text.Trim();
            
           
            tblobj.Active = true;
            switch (btnSave.Text)
            {
                case "&Save":
                    tblobj.CreatedBy = FormMDI.LoginId;
                    tblobj.CreatedOn = Convert.ToDateTime(wsAgency.GetServerDate());
                    if (wsAgency.CheckAgency(txtAgencyName.Text.Trim()))
                    {
                        MessageBox.Show("Agency name already exists", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtAgencyName.Focus();
                        return;
                    }
                    
                    if (wsAgency.InsertIntoTblAgencyMaster(tblobj))
                    {
                        MessageBox.Show("Record saved successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        btnReset_Click(sender, e);
                    }
                    else
                    {

                        MessageBox.Show("Unable to save record ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtAgencyName.Focus();
                    }

                    break;


                case "&Update":
                    tblobj.ID = _AgencyID;
                    tblobj.ModifiedBy = FormMDI.LoginId;
                    tblobj.ModifiedOn = Convert.ToDateTime(wsAgency.GetServerDate());
                    if (SelectedAgencyName.Trim().ToUpper() == txtAgencyName.Text.Trim().ToUpper())
                    {


                        if (wsAgency.UpdateIntoTblAgencyMaster(tblobj))
                        {
                            MessageBox.Show("Record updated successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            btnReset_Click(sender, e);
                        }
                        else
                        {

                            MessageBox.Show("Unable to update record ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txtAgencyName.Focus();
                        }
                    }
                    else
                    {
                        if (wsAgency.CheckAgency(txtAgencyName.Text.Trim()))
                        {
                            MessageBox.Show("Agency name already exists", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txtAgencyName.Focus();
                        }
                        else
                        {

                            if (wsAgency.UpdateIntoTblAgencyMaster(tblobj))
                            {
                                MessageBox.Show("Record updated successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                btnReset_Click(sender, e);
                            }
                            else
                            {

                                MessageBox.Show("Unable to update record ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                txtAgencyName.Focus();
                            }
                        }
                     
                    
                    }

                    break;
            
            }
        }

        /// <summary>
        /// Valids this instance.
        /// </summary>
        /// <returns></returns>
        private bool Valid()
        {
            //bool flag = true;
            if (txtAgencyName.Text.Trim() == "" )
            {
                MessageBox.Show(this, "Please enter the region name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtAgencyName.Focus();
                return false;
            }

            
            return true;
        }

        /// <summary>
        /// Handles the Click event of the btnDelete control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstAgency.SelectedIndex >= 0)
            {
                if (MessageBox.Show(this, "Do you want to delete?", "Information", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    bool flag = wsAgency.DeleteAgency(Convert.ToInt64(lstAgency.SelectedValue.ToString()),FormMDI.LoginId);
                    if (flag == true)
                    {
                        MessageBox.Show(this, "Record deleted successfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    btnReset_Click(sender, e);
                }
            }
            else
            {
                MessageBox.Show(this, "Please select record to delete", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
