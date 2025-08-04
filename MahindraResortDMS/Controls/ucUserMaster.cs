using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization;
using System.Threading;
using MahindraResortDMS.UI.Style;
using MahindraResortDMS.UI.ServiceLoginWL;
using MahindraResortDMS.UI.Classes;


namespace MahindraResortDMS.UI.Controls
{
    public partial class ucUserMaster : UserControl
    {
        TextInfo textInfo = null;
        CultureInfo cultureInfo = null;

        public ucUserMaster()
        {
            InitializeComponent();
            Painter.Paint(this);
            try
            {
                cultureInfo = Thread.CurrentThread.CurrentCulture;
                textInfo = cultureInfo.TextInfo;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        wsLoginWLSoapClient objwsLogin = new wsLoginWLSoapClient();
        List<tblUser> objListtblUser = new List<tblUser>();
        List<tblRoleMaster> objListtblRoleMaster = new List<tblRoleMaster>();
        List<tblRegionMaster> objListtblRegionMaster = new List<tblRegionMaster>();

        long UserId = 0;
        string UserName = string.Empty;
        long _lMobileNumber;
        string employeeCode = string.Empty;


        /// <summary>
        /// Reset All 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnReset_Click(object sender, EventArgs e)
        {
            GetAllUser();
            txtFirstName.Focus();
            btnSave.Text = "&Save";
            lstUser.SelectedIndex = -1;
            UserId = 0;
            txtFirstName.Text = string.Empty;
            txtLastName.Text = string.Empty;
            textBoxLoginName.Text = string.Empty;
            textBoxPassword.Text = string.Empty;
            txtConfirmPassword.Text = string.Empty;
            cmbRole.SelectedIndex = 0;
            textBoxPassword.Visible = true;
            lblPassword.Visible = true;
            txtConfirmPassword.Visible = true;
            lblConfirmPassword.Visible = true;
            btnChangePassword.Enabled = false;
        }

        /// <summary>
        /// Gets all user.
        /// </summary>
        private void GetAllUser()
        {
            try
            {
                objListtblUser = objwsLogin.GetAllUser();

                //if (FormMDI.RoleID == 1)//Admin >> All Region Access
                //{
                // objListtblUser = (from a in objListtblUser select a).ToList();

                    /*distributor Roleid 4 & not visible in Usermaster Form, Access only in DistrtibutorMaster form*/
                //}
                //else// region wise Users Access
                //{
                //    objListtblUser = (from a in objListtblUser where a.RegionID == FormMDI.RegionID && a.RoleID != 4 select a).ToList();
                //    /*distributor Roleid 4 & not visible in Usermaster Form, Access only in DistrtibutorMaster form*/
                //}

                lstUser.DisplayMember = "UserName";
                lstUser.ValueMember = "UserID";
                lstUser.DataSource = objListtblUser;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /// <summary>
        /// Binds the DDL spoke.
        /// </summary>
        public void BindDDLSpoke()
        {
            try
            {
                List<tblSpokeMaster> objListMaster = new List<tblSpokeMaster>();
                objListMaster = objwsLogin.GetAllSpokes();
                if (objListMaster != null)
                {
                    if (FormMDI.RoleID == 1)
                    {

                    }
                    else
                    {

                        objListMaster = (from a in objListMaster where a.SpokeID == FormMDI.Spoke_ID select a).ToList();
                    }

                    tblSpokeMaster FirstElement = new tblSpokeMaster();
                    FirstElement.SpokeID = 0;
                    FirstElement.SpokeName = "--Select--";
                    objListMaster.Insert(0, FirstElement);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
     
      
        /// <summary>
        /// Enter Key Pressed on Login Name textbox then this function set focus on password textbox
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void textBoxLoginName_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !(char.IsLetter(e.KeyChar) || e.KeyChar == (char)Keys.Back || e.KeyChar == 13 || e.KeyChar == 95 || char.IsDigit(e.KeyChar));
            if (e.KeyChar == 13)
            {
                textBoxPassword.Focus();
            }            
        }

        /// <summary>
        /// Enter Key Pressed on Password Name textbox then this function set focus on First Name textbox
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void textBoxPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                txtFirstName.Focus();
            }
        }

        /// <summary>
        ///  Enter Key Pressed on First Name textbox then this function set focus on Last Name textbox
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void textBoxFirstName_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !(char.IsLetter(e.KeyChar) || e.KeyChar == (char)Keys.Back || e.KeyChar == 13);
            if (e.KeyChar == 13)
            {
                txtLastName.Focus();
            }
        }

        /// <summary>
        ///Enter Key Pressed on  Last Name textbox then this function set focus on next control
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void textBoxLastName_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !(char.IsLetter(e.KeyChar) || e.KeyChar == (char)Keys.Back || e.KeyChar == 13);
            if (e.KeyChar == 13)
            {
                // checkBoxIsAdmin.Focus();
            }
        }

        /// <summary>
        /// Enter Key Pressed on checkbox IsAdmin then this function set focus on Submit Buttons
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void checkBoxIsAdmin_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                // btnSubmit.Focus();
            }
        }

        private void btnSubmit_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                textBoxLoginName.Focus();
            }
        }

         /// <summary>
        /// Valids this instance.
        /// </summary>
        /// <returns></returns>
        public bool Valid()
        {

            string Message = string.Empty;

            if (string.IsNullOrEmpty(txtFirstName.Text))
            {
                MessageBox.Show("Please enter user first name.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtFirstName.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtLastName.Text))
            {
                MessageBox.Show("Please enter user Last name.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtLastName.Focus();
                return false;
            }
            if (cmbRole.SelectedIndex <= 0)
            {
                MessageBox.Show("Please select Role.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbRole.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(textBoxLoginName.Text))
            {
                MessageBox.Show("Please enter Login Name of user.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBoxLoginName.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(textBoxPassword.Text))
            {
                MessageBox.Show("Please enter user Password.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBoxPassword.Focus();
                return false;
            }
            if ((textBoxPassword.Text).Length < 5 || (textBoxPassword.Text).Length > 12)
            {
                MessageBox.Show("Password must be between 5 to 12 letters.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBoxPassword.Focus();
                return false;
            }
            if (txtConfirmPassword.Text.Trim() == "")
            {
                MessageBox.Show("Please enter the Confirm Password.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtConfirmPassword.Focus();
                return false;
            }
            if (!(textBoxPassword.Text).Equals(txtConfirmPassword.Text))
            {
                MessageBox.Show("Password and Confirm Password must be same.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtConfirmPassword.Focus();
                return false;
            }
           
          
            return true;
        }

        /// <summary>
        /// Handles the Load event of the ucUserMaster control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void ucUserMaster_Load(object sender, EventArgs e)
        {
            GetAllUser();
            txtFirstName.Focus();
            BindDDLRole();
            //BindDDLSpoke();
            btnChangePassword.Enabled = false;
        }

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
        /// Handles the 1 event of the tClose_Click control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void tClose_Click_1(object sender, EventArgs e)
        {
            this.Dispose();
        }

        /// <summary>
        /// Handles the Click event of the btnSave control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Valid())
                    return;

                tblUser tblobj = new tblUser();

                tblobj.UserName = textBoxLoginName.Text.Trim();
                tblobj.Password = textBoxPassword.Text.Trim();
                tblobj.FirstName = txtFirstName.Text.Trim();
                tblobj.LastName = txtLastName.Text.Trim();
                tblobj.RoleID = Convert.ToInt64(cmbRole.SelectedValue);
                tblobj.Active = true;
                switch (btnSave.Text)
                {
                    case "&Save":
                        tblobj.CreatedBy = FormMDI.LoginId;
                        tblobj.CreatedOn = Convert.ToDateTime(objwsLogin.GetServerDate());
                        if (objwsLogin.CheckUser(textBoxLoginName.Text.Trim()))
                        {
                            MessageBox.Show("user name already exists", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            textBoxLoginName.Focus();
                            return;
                        }

                        if (objwsLogin.InsertIntotblUser(tblobj))
                        {
                            MessageBox.Show("Record saved successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            btnReset_Click(sender, e);
                        }
                        else
                        {

                            MessageBox.Show("Unable to save record ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            textBoxLoginName.Focus();
                        }

                        break;
                    case "&Update":

                        tblobj.UserID = UserId;
                        tblobj.ModifiedBy = FormMDI.LoginId;
                        tblobj.ModifiedOn = Convert.ToDateTime(objwsLogin.GetServerDate());

                        if (UserName.Trim().ToUpper() == textBoxLoginName.Text.Trim().ToUpper())
                        {

                            if (objwsLogin.UpdateIntotblUser(tblobj))
                            {
                                MessageBox.Show("Record updated successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                btnReset_Click(sender, e);
                            }
                            else
                            {
                                MessageBox.Show("Unable to update record ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                textBoxLoginName.Focus();
                            }
                        }
                        else
                        {
                            if (objwsLogin.CheckUser(textBoxLoginName.Text.Trim()))
                            {
                                MessageBox.Show("User name already exists", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                textBoxLoginName.Focus();
                            }
                            else
                            {
                                if (objwsLogin.UpdateIntotblUser(tblobj))
                                {
                                    MessageBox.Show("Record updated successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    btnReset_Click(sender, e);
                                }
                                else
                                {

                                    MessageBox.Show("Unable to update record ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    textBoxLoginName.Focus();
                                }


                            }

                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }


        }

        /// <summary>
        /// Binds the DDL role.
        /// </summary>
        public void BindDDLRole()
        {
            try
            {
                objListtblRoleMaster = objwsLogin.GetAllRole(Global.globalRoleid);

                if (objListtblRoleMaster != null)
                {
                    ServiceLoginWL.tblRoleMaster FirstElement = new ServiceLoginWL.tblRoleMaster();
                    FirstElement.RoleID = 0;
                    FirstElement.RoleName = "--Select--";
                    objListtblRoleMaster.Insert(0, FirstElement);
                    cmbRole.DataSource = objListtblRoleMaster;
                    cmbRole.DisplayMember = "RoleName";
                    cmbRole.ValueMember = "RoleID";

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        /// <summary>
        /// Binds the DDL region.
        /// </summary>
        /// <param name="_spokeid">The _spokeid.</param>
        public void BindDDLRegion(long _spokeid)
        {
            try
            {
                objListtblRegionMaster = objwsLogin.GetAllRegionBySpokeID(_spokeid);
                if (objListtblRegionMaster != null)
                {
                    if (FormMDI.RoleID == 1)
                    {

                    }
                    else
                    {
                        objListtblRegionMaster = (from a in objListtblRegionMaster where a.RegionID == FormMDI.RegionID select a).ToList();
                    }


                    ServiceLoginWL.tblRegionMaster FirstElement = new ServiceLoginWL.tblRegionMaster();
                    FirstElement.RegionID = 0;
                    FirstElement.RegionName = "--Select--";
                    objListtblRegionMaster.Insert(0, FirstElement);

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstUser.SelectedIndex >= 0)
            {
                if (MessageBox.Show(this, "Do you want to delete?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    bool flag = objwsLogin.DeleteUser(Convert.ToInt64(lstUser.SelectedValue.ToString()),FormMDI.LoginId);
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

        private void lstUser_MouseClick(object sender, MouseEventArgs e)
        {
            UserId = 0;
            UserName = string.Empty;
            txtFirstName.Text = string.Empty;
            employeeCode = string.Empty;
            txtLastName.Text = string.Empty;
            textBoxLoginName.Text = string.Empty;
            textBoxPassword.Text = string.Empty;
            cmbRole.SelectedIndex = 0;
            btnChangePassword.Enabled = false;
            btnSave.Text = "&Save";
        }

        private void lstUser_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (Convert.ToInt64(lstUser.SelectedValue) > 0)
            {
                textBoxPassword.Visible = false;
                lblPassword.Visible = false;

                txtConfirmPassword.Visible = false;
                lblConfirmPassword.Visible = false;

                btnChangePassword.Enabled = true;
                BindData();
            }
        }
        private void BindData()
        {
            try
            {
                if (Convert.ToInt64(lstUser.SelectedValue) >= 0)
                {
                    UserId = Convert.ToInt32(lstUser.SelectedValue);
                    btnSave.Text = "&Update";
                    GetUserDataByID(UserId);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,"Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void GetUserDataByID(long UserId)
        {
            tblUser objtblUser = new tblUser();
            objtblUser = objwsLogin.GeUserByID(UserId);

            if (objtblUser != null)
            {
                if (Global.globalRoleid != 1)
                {
                    if (objtblUser.RoleID == 1)
                    {
                        MessageBox.Show("You can not edit record of HO Admin");
                        btnReset_Click(null, null);
                        return;
                    }
                }

                textBoxLoginName.Text = Convert.ToString(objtblUser.UserName);
                textBoxPassword.Text = Convert.ToString(objtblUser.Password);
                txtConfirmPassword.Text = Convert.ToString(objtblUser.Password);
                txtFirstName.Text = Convert.ToString(objtblUser.FirstName);
                txtLastName.Text = Convert.ToString(objtblUser.LastName);
                cmbRole.SelectedValue = Convert.ToInt64(objtblUser.RoleID);
                UserName = Convert.ToString(objtblUser.UserName);
                _lMobileNumber = Convert.ToInt64(objtblUser.MobileNo);
                employeeCode = Convert.ToString(objtblUser.EmployeeCode) ?? "";
            }
            else
            {
                UserId = 0;
                UserName = string.Empty;
                _lMobileNumber = 0;
                employeeCode = string.Empty;
                txtFirstName.Text = string.Empty;
                txtLastName.Text = string.Empty;
                textBoxLoginName.Text = string.Empty;
                textBoxPassword.Text = string.Empty;
                cmbRole.SelectedIndex = 0;
            }

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (txtSearch.Text.Trim() != "")
            {
                string searchString = txtSearch.Text.Trim();
                lstUser.DataSource = objListtblUser.Where(T => T.UserName.ToLower().Contains(searchString.ToLower())).ToList();
                lstUser.DisplayMember = "UserName";
                lstUser.ValueMember = "UserID";
            }
            else
            {
                btnReset_Click(sender, e);
                GetAllUser();
                txtSearch.Focus();
            }
        }


        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            tblUser user = objwsLogin.GeUserByID(UserId);
            frmChangePassword objPasswordChange = new frmChangePassword(user, true);
            objPasswordChange.ShowDialog();
        }

        private void textBoxLoginName_Leave(object sender, EventArgs e)
        {
            txtFirstName.Text = textInfo.ToTitleCase(txtFirstName.Text.Trim());
            txtLastName.Text = textInfo.ToTitleCase(txtLastName.Text.Trim());
        }
    }
}
