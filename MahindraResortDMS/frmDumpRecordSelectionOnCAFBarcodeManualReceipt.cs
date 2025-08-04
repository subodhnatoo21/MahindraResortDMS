using MahindraResortDMS.UI.Style;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace MahindraResortDMS.UI
{
    public partial class frmDumpRecordSelectionOnCAFBarcodeManualReceipt : Form
    {

        public ServiceManualReceipt.STP_ManualReceipt_GetMultipleDumpDetailsOnCafBarcodeResult objSelectedChurnData = new ServiceManualReceipt.STP_ManualReceipt_GetMultipleDumpDetailsOnCafBarcodeResult();
        public frmDumpRecordSelectionOnCAFBarcodeManualReceipt(List<ServiceManualReceipt.STP_ManualReceipt_GetMultipleDumpDetailsOnCafBarcodeResult> objDumpRecordList)
        {
            InitializeComponent();
            Painter.Paint(this);
            if (objDumpRecordList !=null)
            {
                dgvChurnDumpDetails.AutoGenerateColumns = false;
                dgvChurnDumpDetails.DataSource = objDumpRecordList;
            }
        }

        private void dgvActDumpDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                if (Convert.ToBoolean(dgvChurnDumpDetails.Rows[e.RowIndex].Cells["Select"].Selected) == true)
                {
                    this.dgvChurnDumpDetails.CommitEdit(DataGridViewDataErrorContexts.Commit);
                    if (checkSelectionOfGrid())
                    {
                        bindActivationGrid();
                        this.DialogResult = DialogResult.OK;
                        this.Dispose();
                    }
                }
            }
        }

        private void btnSubmitNew_Click(object sender, EventArgs e)
        {
            if (checkSelectionOfGrid())
            {
                bindActivationGrid();
                this.DialogResult = DialogResult.OK;
                this.Dispose();
            }
        }

        private bool checkSelectionOfGrid()
        {
            if (dgvChurnDumpDetails.RowCount > 1)
            {
                int i = 0;
                List<int> ChkedRow = new List<int>();

                for (i = 0; i <= dgvChurnDumpDetails.RowCount - 1; i++)
                {
                    if (Convert.ToBoolean(dgvChurnDumpDetails.Rows[i].Cells["Select"].Value) == true)
                    {
                        ChkedRow.Add(i);
                    }
                }

                if (ChkedRow.Count == 0)
                {
                    MessageBox.Show("Select atleast one Record", "Information", MessageBoxButtons.OK);
                    dgvChurnDumpDetails.Focus();
                    return false;
                }
                
            }

            return true;
        }

        private void bindActivationGrid()
        {
            foreach (DataGridViewRow row in dgvChurnDumpDetails.Rows)
            {
                if (Convert.ToBoolean(row.Cells["Select"].Value) == true)
                {
                    objSelectedChurnData.CustomerName = string.IsNullOrEmpty(Convert.ToString(row.Cells["CustomerName"].Value)) ? null : Convert.ToString(row.Cells["CustomerName"].Value);
                    objSelectedChurnData.CAFBarcode = string.IsNullOrEmpty(Convert.ToString(row.Cells["CAFBarcode"].Value)) ? null : Convert.ToString(row.Cells["CAFBarcode"].Value);
                    objSelectedChurnData.MobileNo = string.IsNullOrEmpty(Convert.ToString(row.Cells["MobileNo"].Value)) ? 0 : Convert.ToInt64(row.Cells["MobileNo"].Value);
                    objSelectedChurnData.WHName = string.IsNullOrEmpty(Convert.ToString(row.Cells["WHName"].Value)) ? null : Convert.ToString(row.Cells["WHName"].Value);
                    objSelectedChurnData.BoxCat = string.IsNullOrEmpty(Convert.ToString(row.Cells["BoxCat"].Value)) ? null : Convert.ToString(row.Cells["BoxCat"].Value);
                    objSelectedChurnData.CAFStatus = string.IsNullOrEmpty(Convert.ToString(row.Cells["CAFStatus"].Value)) ? null : Convert.ToString(row.Cells["CAFStatus"].Value);
                    objSelectedChurnData.FolderNo = string.IsNullOrEmpty(Convert.ToString(row.Cells["FolderNo"].Value)) ? null : Convert.ToString(row.Cells["FolderNo"].Value);
                    objSelectedChurnData.ChurnDumpID= string.IsNullOrEmpty(Convert.ToString(row.Cells["ChurnDumpID"].Value)) ? 0 : Convert.ToInt32(row.Cells["ChurnDumpID"].Value);
                    objSelectedChurnData.CAFStatusID = string.IsNullOrEmpty(Convert.ToString(row.Cells["CAFStatusID"].Value)) ? 0 : Convert.ToInt32(row.Cells["CAFStatusID"].Value);
                }
            }
        }
    }
}
