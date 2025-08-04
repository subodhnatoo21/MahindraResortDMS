using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Web.UI.WebControls;
using System.Collections;
using MahindraResortDMS.UI;
using MahindraResortDMS.UI.Style;
using MahindraResortDMS.UI.Classes;

namespace MahindraResortDMS.UI.Controls
{
    public partial class ucRoleManagement : UserControl
    {
        long RoleId;

        ServiceRoleManag.wsRoleManagementSoapClient wsAccessRights = new ServiceRoleManag.wsRoleManagementSoapClient();
        List<ServiceRoleManag.STP_MenuRoleRelationResult> menuList = new List<ServiceRoleManag.STP_MenuRoleRelationResult>();
        List<ServiceRoleManag.tblRoleMaster> roleList = new List<ServiceRoleManag.tblRoleMaster>();

       


        public ucRoleManagement()
        {
            InitializeComponent();
            Painter.Paint(this);
        }
            

        private void ucRoleManag_Load(object sender, EventArgs e)
        {
            BindRoles();
            BindGrid(RoleId);
            cmbRoleName.Focus();
        }


        public void BindRoles()
        {
            roleList = wsAccessRights.GetAllRoles();
            roleList = (from a in roleList where a.RoleID != 8 && a.RoleName.ToUpper() != "Dashboard Admin".ToUpper() && a.RoleName.ToUpper() != "DE Training".ToUpper() select a).ToList();
            cmbRoleName.DisplayMember = "RoleName";
            cmbRoleName.ValueMember = "RoleId";
            cmbRoleName.DataSource = roleList;
        }


        public void BindGrid(long RoleId)
        {
            menuList = wsAccessRights.GetAllMenu(RoleId).ToList();
            grdMenu.DataSource = menuList;

            grdMenu.Columns["MenuID"].Visible = false;
            grdMenu.Columns["RoleId"].Visible = false;
            grdMenu.Columns["SerialID"].DisplayIndex = 1;
            grdMenu.Columns["SerialID"].HeaderText = "Serial ID";
            grdMenu.Columns["SerialID"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grdMenu.Columns["SerialID"].Width = 100;
            grdMenu.Columns["MenuName"].DisplayIndex = 2;
            grdMenu.Columns["MenuName"].HeaderText = "Menu Name";
            grdMenu.Columns["MenuName"].Width = 250;
            grdMenu.Columns["Active"].DisplayIndex = 3;

        }


        private void cmbUserName_SelectedIndexChanged(object sender, EventArgs e)
        {
            RoleId = Convert.ToInt64(cmbRoleName.SelectedValue);
            BindGrid(RoleId);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            Cursor.Current = Cursors.WaitCursor;
            foreach (DataGridViewRow item in grdMenu.Rows)
            {
                ServiceRoleManag.STP_MenuRoleRelationResult roleAssign = new ServiceRoleManag.STP_MenuRoleRelationResult();
                roleAssign.RoleId = Convert.ToInt64(item.Cells["RoleID"].Value);
                roleAssign.MenuID = Convert.ToInt64(item.Cells["MenuId"].Value);
                roleAssign.Active = (bool)item.Cells["Active"].Value;
                long ModifiedBy = FormMDI.RoleID;
                wsAccessRights.AssignControlToRole(Convert.ToInt64(cmbRoleName.SelectedValue), roleAssign.MenuID, roleAssign.Active, ModifiedBy, Convert.ToInt64(roleAssign.RoleId));
            }
            Cursor.Current = Cursors.Default;
            MessageBox.Show("Record saved successfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void chkSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSelectAll.Checked == true)
            {
                for (int i = 0; i <= grdMenu.Rows.Count - 1; i++)
                {
                    grdMenu.Rows[i].Cells["Active"].Value = true;
                }
            }
            else if (chkSelectAll.Checked == false)
            {
                for (int i = 0; i <= grdMenu.Rows.Count - 1; i++)
                {
                    grdMenu.Rows[i].Cells["Active"].Value = false;
                }
            }
        }

        private void tClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}
