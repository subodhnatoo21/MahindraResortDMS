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
    public partial class frmDumpRecordSelectionOnMobile : Form
    {

        public ServiceReceipt.STP_Receipt_GetDumpDetailsOnCafBarcodeResult objSelectedChurnData = new ServiceReceipt.STP_Receipt_GetDumpDetailsOnCafBarcodeResult();
        public frmDumpRecordSelectionOnMobile(List<ServiceReceipt.STP_Receipt_GetDumpDetailsOnMobileNoResult> objDumpRecordList)
        {
            InitializeComponent();
            Painter.Paint(this);
            if (objDumpRecordList !=null)
            {
                dgvChurnDumpDetails.AutoGenerateColumns = false;
                dgvChurnDumpDetails.DataSource = objDumpRecordList;
            }
           
          //  this.DialogResult = DialogResult.OK;
        }

        private void dgvActDumpDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                if (Convert.ToBoolean(dgvChurnDumpDetails.Rows[e.RowIndex].Cells["Select"].Selected) == true)
                {
                    this.dgvChurnDumpDetails.CommitEdit(DataGridViewDataErrorContexts.Commit);
                    //for (int i = 0; i <= dgvChurnDumpDetails.Rows.Count - 1; i++)
                    //{
                    //    dgvChurnDumpDetails.Rows[i].Cells["Select"].Value = false;
                    //}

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
                    objSelectedChurnData.InwardID = string.IsNullOrEmpty(Convert.ToString(row.Cells["InwardID"].Value)) ? 0 : Convert.ToInt32(row.Cells["InwardID"].Value);
                    objSelectedChurnData.CAFStatusID = string.IsNullOrEmpty(Convert.ToString(row.Cells["CAFStatusID"].Value)) ? 0 : Convert.ToInt32(row.Cells["CAFStatusID"].Value);
                    objSelectedChurnData.AgencyID = string.IsNullOrEmpty(Convert.ToString(row.Cells["AgencyID"].Value)) ? 0 : Convert.ToInt32(row.Cells["AgencyID"].Value);
                    objSelectedChurnData.MobileNo = string.IsNullOrEmpty(Convert.ToString(row.Cells["MobileNo"].Value)) ? 0 : Convert.ToInt64(row.Cells["MobileNo"].Value);
                    //objSelectedChurnData.AgencyName = string.IsNullOrEmpty(Convert.ToString(row.Cells["AgencyName"].Value)) ? null : Convert.ToString(row.Cells["AgencyName"].Value);
                    objSelectedChurnData.CartonNo = string.IsNullOrEmpty(Convert.ToString(row.Cells["CartonNo"].Value)) ? null : Convert.ToString(row.Cells["CartonNo"].Value);
                    objSelectedChurnData.FolderNo = string.IsNullOrEmpty(Convert.ToString(row.Cells["FolderNo"].Value)) ? 0 : Convert.ToInt64(row.Cells["FolderNo"].Value);
                    objSelectedChurnData.FormNo = string.IsNullOrEmpty(Convert.ToString(row.Cells["FormNo"].Value)) ? 0 : Convert.ToInt64(row.Cells["FormNo"].Value);
                    objSelectedChurnData.CAFBarcode = string.IsNullOrEmpty(Convert.ToString(row.Cells["CAFBarcode"].Value)) ? null : Convert.ToString(row.Cells["CAFBarcode"].Value);
                   // objSelectedChurnData.CAFStatus = string.IsNullOrEmpty(Convert.ToString(row.Cells["CAFStatus"].Value)) ? null : Convert.ToString(row.Cells["CAFStatus"].Value);
                    objSelectedChurnData.CustomerName = string.IsNullOrEmpty(Convert.ToString(row.Cells["CustomerName"].Value)) ? null : Convert.ToString(row.Cells["CustomerName"].Value);
                    objSelectedChurnData.DisplayLabel = string.IsNullOrEmpty(Convert.ToString(row.Cells["CAFStatus"].Value)) ? null : Convert.ToString(row.Cells["CAFStatus"].Value);
                    

                }
                //objActivation.Add(objAct);
            }
        }

       
    }
}
