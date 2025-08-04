using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace MahindraResortDMS.UI.Controls
{
    public partial class FrmMessagebox : Form
    {
        public string _MsgText = string.Empty;
        public FrmMessagebox()
        {
            InitializeComponent();
          //  _MsgText = _Message;
        }

        private void FrmMessagebox_Load(object sender, EventArgs e)
        {
            lblMessage.Font = new Font("Verdana", 20f, FontStyle.Bold);
            ShowMsgBox();
        }
        public void ShowMsgBox()
        {
            lblMessage.Text = _MsgText;
        }
        public void CloseMsgBox()
        {
            this.Close();
        }

        private void FrmMessagebox_FormClosing(object sender, FormClosingEventArgs e)
        {
          //  e.Cancel = true;
            if (this.ControlBox == true)
            {
                e.Cancel = false;
            }
            else
            {
                e.Cancel = true;
            }
        }
    }
}
