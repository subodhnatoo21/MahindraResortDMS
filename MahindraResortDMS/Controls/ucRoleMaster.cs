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
    public partial class ucRoleMaster : UserControl
    {
        public ucRoleMaster()
        {
            InitializeComponent();
            Painter.Paint(this);
        }
        ServiceRole.wsRoleMasterSoapClient wsRole = new ServiceRole.wsRoleMasterSoapClient();
        List<ServiceRole.tblRoleMaster> listRole = new List<ServiceRole.tblRoleMaster>();

        long roleId = 0;
        string SelectedRoleName = string.Empty;

        private void tClose_Click(object sender, EventArgs e)
        {
            // this.Dispose();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
        /// <summary>
        /// Validate Controls
        /// </summary>
        /// <returns></returns>
        private bool Valid()
        {

            if (txtRoleName.Text.Trim() == "")
            {
                MessageBox.Show(this, "Please enter Role Name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtRoleName.Focus();
                return false;
            }


            return true;
        }
        /// <summary>
        /// Handles Click event of Save and Updates Records
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (Valid() == false)
            {
                return;
            }


            ServiceRole.tblRoleMaster tblobj = new ServiceRole.tblRoleMaster();

            tblobj.RoleName = txtRoleName.Text.Trim();


            tblobj.Active = true;
            switch (btnSave.Text)
            {
                case "&Save":
                    tblobj.CreatedBy = FormMDI.LoginId;
                    tblobj.CreatedOn = Convert.ToDateTime(wsRole.GetServerDate());
                    if (wsRole.CheckRole(txtRoleName.Text.Trim()))
                    {
                        MessageBox.Show("Role name already exists", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtRoleName.Focus();
                        return;
                    }

                    if (wsRole.InsertIntoTblRole(tblobj))
                    {
                        MessageBox.Show("Record saved successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        btnReset_Click(sender, e);
                    }
                    else
                    {

                        MessageBox.Show("Unable to save record ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtRoleName.Focus();
                    }

                    break;


                case "&Update":
                    tblobj.RoleID = roleId;
                    tblobj.ModifiedBy = FormMDI.LoginId;
                    tblobj.ModifiedOn = Convert.ToDateTime(wsRole.GetServerDate());
                    if (SelectedRoleName.Trim().ToUpper() == txtRoleName.Text.Trim().ToUpper())
                    {


                        if (wsRole.UpdateIntoTblRole(tblobj))
                        {
                            MessageBox.Show("Record updated successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            btnReset_Click(sender, e);
                        }
                        else
                        {

                            MessageBox.Show("Unable to update record ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txtRoleName.Focus();
                        }
                    }
                    else
                    {
                        if (wsRole.CheckRole(txtRoleName.Text.Trim()))
                        {
                            MessageBox.Show("Role name already exists", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txtRoleName.Focus();
                        }
                        else
                        {

                            if (wsRole.UpdateIntoTblRole(tblobj))
                            {
                                MessageBox.Show("Record updated successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                btnReset_Click(sender, e);
                            }
                            else
                            {

                                MessageBox.Show("Unable to update record ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                txtRoleName.Focus();
                            }
                        }


                    }

                    break;

            }
        }
        /// <summary>
        /// Resets all Controls
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnReset_Click(object sender, EventArgs e)
        {
            BindAllRoles();
            btnSave.Focus();
            btnSave.Text = "&Save";
            lstRole.SelectedIndex = -1;
            txtRoleName.Text = "";
            roleId = 0;
            txtSearch.Text = "";

        }
        /// <summary>
        /// Bind All Roles in listBox
        /// </summary>
        private void BindAllRoles()
        {
            listRole = wsRole.GetAllRole(FormMDI.RoleID).Where(a => a.RoleName.ToUpper() != "Warehouse Receipt Operator".ToUpper()).ToList();
            lstRole.DisplayMember = "RoleName";
            lstRole.ValueMember = "RoleID";
            lstRole.DataSource = listRole;
        }
        /// <summary>
        /// Handles Load event of user Control
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ucRoleMaster_Load(object sender, EventArgs e)
        {
            BindAllRoles();
            txtRoleName.Focus();
        }
        /// <summary>
        /// Handles text changed event of Search Text box
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (txtSearch.Text.Trim() != "")
            {
                string search = txtSearch.Text.Trim();
                lstRole.DataSource = listRole.Where(T => T.RoleName.ToLower().Contains(search.ToLower())).ToList();
                lstRole.DisplayMember = "RoleName";
                lstRole.ValueMember = "RoleID";
            }
            else
            {
                btnReset_Click(sender, e);
                BindAllRoles();
                txtSearch.Focus();
            }

        }
        /// <summary>
        /// Get RoleName by Role Id
        /// </summary>
        /// <param name="roleId"></param>
        private void GetRoleByID(long roleId)
        {
            ServiceRole.tblRoleMaster tblobj = new ServiceRole.tblRoleMaster();
            tblobj = wsRole.GetRoleByID(roleId);
            if (listRole != null)
            {
                txtRoleName.Text = Convert.ToString(tblobj.RoleName);

                roleId = Convert.ToInt64(tblobj.RoleID);
                SelectedRoleName = txtRoleName.Text;
            }
            else
            {
                txtRoleName.Text = string.Empty;

                roleId = 0;
                SelectedRoleName = string.Empty;

            }

        }
        /// <summary>
        /// Binds the data When double clicked on Role name
        /// </summary>
        private void BindData()
        {
            try
            {
                if (lstRole.SelectedIndex >= 0)
                {
                    roleId = Convert.ToInt32(lstRole.SelectedValue);
                    btnSave.Text = "&Update";
                    GetRoleByID(roleId);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        /// <summary>
        /// Handles Mouse Double Click event of listBox
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void lstRole_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            BindData();
        }
        /// <summary>
        /// Handles Mouse Click event of Listbox
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void lstRole_MouseClick(object sender, MouseEventArgs e)
        {
            txtRoleName.Text = string.Empty;

            roleId = 0;
            btnSave.Text = "&Save";
            SelectedRoleName = string.Empty;
        }
        /// <summary>
        /// Handles Click event of Delete Button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstRole.SelectedIndex >= 0)
            {
                if (MessageBox.Show(this, "Do you want to delete?", "Information", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    bool flag = wsRole.DeleteRole(Convert.ToInt64(lstRole.SelectedValue.ToString()), FormMDI.LoginId);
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

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void txtRoleName_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !(char.IsLetter(e.KeyChar) || e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Space);
            //e.KeyChar = Convert.ToChar(Convert.ToString(e.KeyChar).ToUpper());
        }


    }
}
