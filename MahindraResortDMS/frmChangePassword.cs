using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MahindraResortDMS.UI.ServiceLoginWL;
using MahindraResortDMS.UI.Style;

namespace MahindraResortDMS.UI
{
    public partial class frmChangePassword : Form
    {
        ServiceLoginWL.wsLoginWLSoapClient wsLogin = new ServiceLoginWL.wsLoginWLSoapClient();
        tblUser user;
        string _message = null;

        public frmChangePassword(tblUser user, bool isMDIMenu)
        {
            InitializeComponent();
            Painter.Paint(this);
            this.user = user;
            if (isMDIMenu == true)
            {
                btnExit.Visible = true;
            }
            else
            {
                btnExit.Visible = false;
            }
        }

        /// <summary>
        /// Validate the new and old password 
        /// </summary>
        /// <returns></returns>
        public bool isValid()
        {
            if (txtOldPassword.Text.Trim() == "")
            {
                MessageBox.Show("Please Enter the Old Password", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtOldPassword.Focus();
                return false;
            }
            if (txtNewPassword.Text.Trim() == "")
            {
                MessageBox.Show("Please Enter the New Password", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtNewPassword.Focus();
                return false;
            }
            if ((txtNewPassword.Text).Length < 5 || (txtNewPassword.Text).Length > 12)
            {
                MessageBox.Show("New Password must be between 5 to 12 letters", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtNewPassword.Focus();
                return false;
            }
            if (txtConfirmPassword.Text.Trim() == "")
            {
                MessageBox.Show("Please Enter the Confirm Password", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtConfirmPassword.Focus();
                return false;
            }
            if (txtOldPassword.Text.Equals(txtNewPassword.Text))
            {
                MessageBox.Show("Old and New Password must not be same", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtNewPassword.Focus();
                return false;
            }

            else if (!(txtNewPassword.Text).Equals(txtConfirmPassword.Text))
            {
                MessageBox.Show("New Password and Confirm Password must be same", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtConfirmPassword.Focus();
                return false;
            }
            else
            {
                user.Password = txtOldPassword.Text;
                tblUser temp = wsLogin.CheckLogin(user, out _message);
                if (temp == null)
                {
                    MessageBox.Show("Invalid Old Password,Please try again!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    clearControl();
                    txtOldPassword.Focus();
                    return false;
                }
            }
            return true;
        }

        private void clearControl()
        {
            txtNewPassword.Clear();
            txtOldPassword.Clear();
            txtConfirmPassword.Clear();
        }

        private void frmChangePassword_Load(object sender, EventArgs e)
        {
            txtUserName.Text = user.UserName;
            txtOldPassword.Focus();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            clearControl();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (isValid())
            {
                user.Password = txtNewPassword.Text;
                _message = wsLogin.updatePassword(user);
                //MessageBox.Show("Password Updated Successfully! \nPlease Login Again!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MessageBox.Show("Password Updated Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Dispose();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}
