using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MahindraResortDMS.UI.Style;
using MahindraResortDMS.UI.ServiceCartonReassignment;


namespace MahindraResortDMS.UI.Controls
{
    public partial class ucCartonReassignment : UserControl
    {
        public ucCartonReassignment()
        {
            InitializeComponent();
            Painter.Paint(this);
        }
        wsCartonReassignmentSoapClient wsClient = new wsCartonReassignmentSoapClient();
        List<tblUser> objListUsers = new List<tblUser>();
        List<tblUser> objListAssignedUser = new List<tblUser>();
        List<STP_CartonReassignment_GetAllActiveCartonsResult> objActiveCartons = new List<STP_CartonReassignment_GetAllActiveCartonsResult>();
        ArrayOfLong SelectedCartonList = new ArrayOfLong();

        /// <summary>
        /// Handles Load event of user Control
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ucSegregation_Load(object sender, EventArgs e)
        {
            BindDDLUser();
            cmbUser.Focus();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            cmbUser.SelectedIndex = 0;
            chkAll.Checked = false;
            btnReassign.Enabled = false;
            SelectedCartonList.Clear();
        }

        //Bind agency
        public void BindDDLUser()
        {
            try
            {
                objListUsers = wsClient.GetAllUser().ToList();

                if (objListUsers.Count > 0)
                {
                    tblUser FirstElement = new tblUser();
                    FirstElement.UserID = 0;
                    FirstElement.UserName = "--Select--";
                    objListUsers.Insert(0, FirstElement);
                    cmbUser.DataSource = objListUsers;
                    cmbUser.DisplayMember = "UserName";
                    cmbUser.ValueMember = "UserID";


                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        public void BindDDLAssignedUser(int UserId)
        {
            cmbAssignedToUser.Enabled = true;
            try
            {
                objListAssignedUser = wsClient.GetAllUserForReassignment(UserId);

                if (objListAssignedUser.Count > 0)
                {
                    tblUser FirstElement = new tblUser();
                    FirstElement.UserID = 0;
                    FirstElement.UserName = "--Select--";
                    objListAssignedUser.Insert(0, FirstElement);
                    cmbAssignedToUser.DisplayMember = "UserName";
                    cmbAssignedToUser.ValueMember = "UserID";
                    cmbAssignedToUser.DataSource = objListAssignedUser;

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        public void BindAllActiveCartons(int UserId)
        {
            try
            {
                objActiveCartons = wsClient.GetAllActiveCartonsForReassignment(UserId).ToList();

                if (objActiveCartons.Count > 0)
                {
                    dgvActiveCartons.DataSource = objActiveCartons;
                    BindDDLAssignedUser(UserId);
                    btnReassign.Enabled = true;
                }
                else
                {
                    MessageBox.Show("No Active Cartons Found", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmbUser.SelectedIndex = 0;
                    btnReassign.Enabled = false;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }


        //reassign cartons
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!checkSelectionOfGrid())
                return;

            if (cmbAssignedToUser.SelectedIndex == 0)
            {
                MessageBox.Show("Please select user to reassign.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbAssignedToUser.Focus();
                return;
            }

            try
            {
                Cursor.Current = Cursors.WaitCursor;
                GetAllSelectedCartons();
                if (SelectedCartonList.Count > 0)
                {
                    Cursor.Current = Cursors.WaitCursor;
                    if (wsClient.ReassignCartonToUser(SelectedCartonList, Convert.ToInt32(cmbAssignedToUser.SelectedValue), Convert.ToInt32(FormMDI.LoginId)))
                    {
                        MessageBox.Show("Selected cartons reassigned successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Unable to reassign", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    cmbUser.SelectedIndex = 0;
                    Cursor.Current = Cursors.Default;
                }
                else
                {
                    MessageBox.Show("Select atleast one carton", "Information", MessageBoxButtons.OK);
                    dgvActiveCartons.Focus();
                    return;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //throw;
            }


        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void cmbUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            chkAll.Checked = false;
            SelectedCartonList.Clear();
            if (cmbUser.SelectedIndex > 0)
            {
                int UserId = Convert.ToInt32(cmbUser.SelectedValue);
                BindAllActiveCartons(UserId);
            }
            else
            {
                objActiveCartons = new List<STP_CartonReassignment_GetAllActiveCartonsResult>();
                dgvActiveCartons.DataSource = objActiveCartons;
                if (cmbAssignedToUser.SelectedIndex > 0)
                    cmbAssignedToUser.SelectedIndex = 0;
                cmbAssignedToUser.Enabled = false;
            }
        }

        //select atleast on carton validation
        private bool checkSelectionOfGrid()
        {
            if (dgvActiveCartons.RowCount >= 1)
            {
                int i = 0;
                List<int> ChkedRow = new List<int>();

                for (i = 0; i <= dgvActiveCartons.RowCount - 1; i++)
                {
                    if (Convert.ToBoolean(dgvActiveCartons.Rows[i].Cells["Select"].Value) == true)
                    {
                        ChkedRow.Add(i);
                    }
                }

                if (ChkedRow.Count == 0)
                {
                    MessageBox.Show("Select atleast one carton", "Information", MessageBoxButtons.OK);
                    dgvActiveCartons.Focus();
                    return false;
                }

            }

            return true;
        }

        private void GetAllSelectedCartons()
        {

            foreach (DataGridViewRow row in dgvActiveCartons.Rows)
            {
                if (Convert.ToBoolean(row.Cells["Select"].Value) == true)
                {
                    long CartonNo = string.IsNullOrEmpty(Convert.ToString(row.Cells["CartonNo"].Value)) ? 0 : Convert.ToInt64(row.Cells["CartonNo"].Value);
                    SelectedCartonList.Add(CartonNo);
                }
            }
        }


        //select all checkboxes
        private void chkAll_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAll.Checked)
            {
                for (int i = 0; i <= dgvActiveCartons.Rows.Count - 1; i++)
                {
                    dgvActiveCartons.Rows[i].Cells["Select"].Value = true;
                }
            }
            else
            {
                for (int i = 0; i <= dgvActiveCartons.Rows.Count - 1; i++)
                {
                    dgvActiveCartons.Rows[i].Cells["Select"].Value = false;
                }
            }

        }


    }
}
