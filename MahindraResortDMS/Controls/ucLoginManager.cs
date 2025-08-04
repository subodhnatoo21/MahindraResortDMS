using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Security.Cryptography;


using System.Threading;
using MahindraResortDMS.UI.Classes;
using MahindraResortDMS.UI.Style;


namespace MahindraResortDMS.UI.Controls
{
    /// <summary>
    /// </summary>
    public partial class ucLoginManager : UserControl
    {
        /// <summary>
        /// Constrcutor 
        /// </summary>
        public ucLoginManager()
        {
            InitializeComponent();
            Painter.Paint(this);
        }
        /// <summary>
        /// Event used to validate the user
        /// </summary>
        public event EventHandler OnLogIn;
        /// <summary>
        /// Perperty is used to get and set the Login Name
        /// </summary>
        public string LoginName
        {
            get;
            set;
        }

        /// <summary>
        /// Perperty is used to get and set the Error
        /// </summary>
        public string ErrorMessage
        {
            get;
            set;
        }

        /// <summary>
        /// Perperty is used to get and set the Password
        /// </summary>
        public string Password
        {
            get;
            set;
        }

        /// <summary>
        /// This event clear the Login Name and Password control
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtLoginName.Clear();
            txtPassword.Clear();
            txtLoginName.Focus();
            txtErrorMessage.Clear();
        }

        /// <summary>
        /// This event is used to validate the user from database
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {   
                
                if (txtLoginName.Text == "" || txtLoginName.Text == null)
                {
                    MessageBox.Show("Enter UserName","Message");
                    txtLoginName.Focus();
                    return;
                }

                if (txtPassword.Text == "" || txtPassword.Text == null)
                {
                    MessageBox.Show("Enter Password","Message");
                    txtPassword.Focus();
                    return;
                }                   
                
                //set the LoginName peroperty
                this.LoginName = txtLoginName.Text.Trim();
                
                //Set the Password
                this.Password = txtPassword.Text.Trim();
                
                //call LogOn evenet
                OnLogIn(sender, e);
                
                //Set Error Message
                txtErrorMessage.Text = this.ErrorMessage;
            }
            catch (Exception ex)
            {                
                MessageBox.Show(ex.Message);
            }
            
        }




        /// <summary>
        /// This event will populate the datepicker contol where as it will take 
        /// current year and add one year in it that will the Budget Year for application/// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ucLoginManager_Load(object sender, EventArgs e)
        {
            cmbIP.Enabled = false;

            ///<summary>
            ///Set IP1 or IP2 according to IP in app.config file
            ///<summary>
            //if (Global.getIP.ToUpper() == Global.IP1.ToUpper())
            //{
            //    cmbIP.Text = "IP1";

            //}
            //else if (Global.getIP == Global.IP2)
            //{
            //    cmbIP.Text = "IP2";
            //}
            txtLoginName.Focus();
        }

        /// <summary>
        /// Event occures on every Key press 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txtLoginName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                txtPassword.Focus();
            }
        }

        /// <summary>
        /// Event will occure on Password Key Press
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                btnLogin_Click(sender, e);
            }
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void pnlMiddle_Paint(object sender, PaintEventArgs e)
        {

        }

        /// <summary>
        /// Handles the CheckedChanged event of the chkIP control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void chkIP_CheckedChanged(object sender, EventArgs e)
        {
            if (chkIP.Checked == true)
            {
                cmbIP.Enabled = true;
            }
            else
            {
                cmbIP.Enabled = false;
            }
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the cmbIP control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void cmbIP_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((cmbIP.Text == "IP1") && chkIP.Checked == true)
            {
                Global.UpdateAppConfig(Global.IP1);
                Application.Restart();
            }
            else if ((cmbIP.Text == "IP2") && chkIP.Checked == true)
            {
                Global.UpdateAppConfig(Global.IP2);
                Application.Restart();
            }
        }

       
        
    }
}
