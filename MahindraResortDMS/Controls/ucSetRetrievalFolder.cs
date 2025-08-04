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
    public partial class ucSetRetrievalFolder : UserControl
    {

        ServiceRetrivedReceipt.wsRetrivedReceiptSoapClient wsSetFolder = new ServiceRetrivedReceipt.wsRetrivedReceiptSoapClient();

        public ucSetRetrievalFolder()
        {
            InitializeComponent();
            Painter.Paint(this);
        }
        /// <summary>
        /// Bind the grid with boxno's where active flag is 0
        /// </summary>

        public void BindDataGrid()
        {
            var query = wsSetFolder.GetAllLockFolder().ToList();
            if (query.Count > 0)
            {
                dataGridViewOfDs.AutoGenerateColumns = false;
                dataGridViewOfDs.DataSource = query;
            }
            else
            {
                dataGridViewOfDs.DataSource = null;
            }
        }

        private void btnCancle_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void tClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }


        /// <summary>
        ///to Set the box 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSetBox_Click(object sender, EventArgs e)
        {
            long Id = 0;
            int FormNo = 0;

            foreach (DataGridViewRow gvrow in dataGridViewOfDs.SelectedRows)
            {
                Id = Convert.ToInt64(gvrow.Cells["RetriviedBoxID"].Value);
                FormNo = Convert.ToInt32(gvrow.Cells["FormNo"].Value);
            }
            if (FormNo >= 100)
            {
                MessageBox.Show("Please Check DataBase,Folder No. not be greater than 100");
            }

            else
            {
                if (Id != 0)
                {
                    if (wsSetFolder.UpdateLockFolder(Id))
                    {
                        MessageBox.Show("Folder set successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        BindDataGrid();

                    }
                }
            }

        }

        /// <summary>
        /// Handles the Load event of the ucSetBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>

        private void ucSetReceiptFolder_Load(object sender, EventArgs e)
        {
            BindDataGrid();
        }
    }
}
