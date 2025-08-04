using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MahindraResortDMS.UI.Style;
using MahindraResortDMS.UI.Classes;
using MahindraResortDMS.UI.ServiceBoxPrint;
using System.IO;
using System.Reflection;
using BarcodePRINTER;
using Microsoft.Reporting.WinForms;

namespace MahindraResortDMS.UI.Controls
{
    public partial class ucBoxPrint : UserControl
    {
        public ucBoxPrint()
        {
            InitializeComponent();
            Painter.Paint(this);
        }

        wsBoxPrintSoapClient wsobj = new wsBoxPrintSoapClient();
        List<STP_BoxPrint_GetAllFoldersOfCartonResult> SelectedFolderList = new List<STP_BoxPrint_GetAllFoldersOfCartonResult>();
        List<STP_BoxPrint_GetAllFoldersOfCartonResult> FolderList = new List<STP_BoxPrint_GetAllFoldersOfCartonResult>();
        List<STP_BoxPrint_GetWarehouseDetailsOnCartonNoFolderNosResult> BoxPrintList = new List<STP_BoxPrint_GetWarehouseDetailsOnCartonNoFolderNosResult>();

        private void ucBoxPrint_Load(object sender, EventArgs e)
        {
            txtCartonNo.Focus();
        }

        private void btnsave_Click(object sender, EventArgs e)
        {

        }

        private bool ValidateControls()
        {
            if (txtCartonNo.Text.Trim() == "")
            {
                MessageBox.Show("Please enter carton number.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCartonNo.Focus();
                return false;
            }

            return true;
        }

        private void tClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                //if (rptobj.Count <= 0)
                //{
                //    MessageBox.Show("Sorry Report is not generated....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //    return;
                //}
                //SaveFileDialog sd = new SaveFileDialog();
                //sd.Filter = ".CSV|*.csv";

                //if (sd.ShowDialog() == DialogResult.OK)
                //{
                //    string filePath = sd.FileName.ToString();

                //    if (rptobj.Count > 0)
                //    {
                //        File.WriteAllText(filePath, CreateCSVFromGenericList(rptobj));
                //        MessageBox.Show("File Exported Successfully");
                //    }
                //}
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string CreateCSVFromGenericList<T>(List<T> list) where T : class
        {
            if (list == null || list.Count == 0)
                return string.Empty;
            Type t = list[0].GetType();
            string newLine = Environment.NewLine;
            StringBuilder sw = new StringBuilder();
            //make a new instance of the class name we figured out to get its props
            object o = Activator.CreateInstance(t);
            //gets all properties
            PropertyInfo[] props = o.GetType().GetProperties();
            //foreach of the properties in class above, write out properties
            //this is the header row
            foreach (PropertyInfo pi in props)
            {
                if (pi.Name == "ExtensionData" || pi.Name == "CreatedOn" || pi.Name == "Active" || pi.Name == "SpokeId")
                {

                }
                else
                {

                    //if (pi.Name == "DisplayReceiptDate")
                    //{
                    //    sw.Append(pi.Name.Replace("DisplayReceiptDate","Receipt Date") + ",");
                    //}
                    //else
                    //{
                    sw.Append(pi.Name.ToUpper() + ",");
                    //  }


                }
            }
            sw.Append("\r\n");
            //this acts as datarow
            int i = 0;
            foreach (T item in list)
            {
                //this acts as datacolumn
                i++;
                foreach (PropertyInfo pi in props)
                {
                    if (pi.Name == "ExtensionData" || pi.Name == "CreatedOn" || pi.Name == "Active" || pi.Name == "SpokeId")
                    { }

                    else
                    {
                        //this is the row+col intersection (the value)
                        string whatToWrite = string.Empty;
                        whatToWrite =
                               Convert.ToString(item.GetType()
                                 .GetProperty(pi.Name)
                                 .GetValue(item, null))
                                 .Replace(',', ' ') + ',';

                        if (whatToWrite == "N,")
                            whatToWrite = ",";
                        sw.Append(whatToWrite);
                    }
                }
                sw.Append("\r\n");
            }
            return sw.ToString();
        }

        private void txtCartonNo_TextChanged(object sender, EventArgs e)
        {
            chkAll.Checked = false;
            reportViewer1.Visible = false;
            FolderList = new List<STP_BoxPrint_GetAllFoldersOfCartonResult>();
            dgvFolderDetails.DataSource = FolderList;
        }

        private void cmbAgency_SelectedIndexChanged(object sender, EventArgs e)
        {
            reportViewer1.Visible = false;
        }

        private void btnGenerateBoxPrint_Click(object sender, EventArgs e)
        {
            GetSelectedFolders();
            if (SelectedFolderList.Count > 0)
            {
                string _message = string.Empty;
                string strFolderNoList = string.Empty;
                List<long> folderNoList = new List<long>();
                folderNoList = SelectedFolderList.Select(x => x.FolderNo).ToList();
                if (folderNoList.Count > 0)
                {

                    var stringsArray = folderNoList.Select(i => i.ToString()).ToArray();
                    strFolderNoList = string.Join(",", stringsArray);
                  
                    BoxPrintList = new List<STP_BoxPrint_GetWarehouseDetailsOnCartonNoFolderNosResult>();
                    BoxPrintList = wsobj.GenerateBoxPrint(Convert.ToInt64(txtCartonNo.Text.Trim()), strFolderNoList).ToList();

                    Cursor.Current = Cursors.WaitCursor;
                    if (!ValidateControls())
                    {
                        return;
                    }

                    reportViewer1.RefreshReport();
                    if (BoxPrintList.Count > 0)
                    {
                        string dataEntryID = string.Empty;

                        Microsoft.Reporting.WinForms.ReportDataSource rds0 = new Microsoft.Reporting.WinForms.ReportDataSource();
                        string path = System.Windows.Forms.Application.StartupPath + "\\Controls\\rdBoxPrint.rdlc";

                        rds0.Name = "dsBoxPrint";
                        rds0.Value = BoxPrintList;

                        reportViewer1.LocalReport.DataSources.Clear();
                        reportViewer1.LocalReport.DataSources.Add(rds0);

                        reportViewer1.LocalReport.ReportPath = path;
                        reportViewer1.LocalReport.Refresh();
                        reportViewer1.RefreshReport();
                        reportViewer1.Visible = true;
                        reportViewer1.LocalReport.DisplayName = "Box Print_CartonNo " + txtCartonNo.Text.Trim();

                        Cursor.Current = Cursors.Default;
                    }
                    else
                    {
                        reportViewer1.Visible = false;
                        MessageBox.Show("Records not found", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Cursor.Current = Cursors.Default;
                        return;
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select atleast one folder", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                reportViewer1.Visible = false;
                return;
            }
        }

        private void GetSelectedFolders()
        {
            SelectedFolderList.Clear();
            foreach (DataGridViewRow row in dgvFolderDetails.Rows)
            {
                if (Convert.ToBoolean(row.Cells["Select"].Value) == true)
                {
                    STP_BoxPrint_GetAllFoldersOfCartonResult objSelected = new STP_BoxPrint_GetAllFoldersOfCartonResult();
                    objSelected.ReceiptBoxID = string.IsNullOrEmpty(Convert.ToString(row.Cells["ReceiptBoxID"].Value)) ? 0 : Convert.ToInt32(row.Cells["ReceiptBoxID"].Value);
                    objSelected.CartonNo = string.IsNullOrEmpty(Convert.ToString(row.Cells["CartonNo"].Value)) ? 0 : Convert.ToInt64(row.Cells["CartonNo"].Value);
                    objSelected.FolderNo = string.IsNullOrEmpty(Convert.ToString(row.Cells["FolderNo"].Value)) ? 0 : Convert.ToInt64(row.Cells["FolderNo"].Value);
                    objSelected.NoOfForms = string.IsNullOrEmpty(Convert.ToString(row.Cells["NoOfForms"].Value)) ? 0 : Convert.ToInt64(row.Cells["NoOfForms"].Value);
                    objSelected.CAFStatusID = string.IsNullOrEmpty(Convert.ToString(row.Cells["CAFStatusID"].Value)) ? 0 : Convert.ToInt32(row.Cells["CAFStatusID"].Value);
                    SelectedFolderList.Add(objSelected);
                }

            }
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            chkAll.Checked = false;
            try
            {
                if (txtCartonNo.Text != string.Empty)
                {
                    string _message = string.Empty;
                    FolderList = new List<STP_BoxPrint_GetAllFoldersOfCartonResult>();
                    FolderList = wsobj.GetAllFoldersOfCarton(Convert.ToInt64(txtCartonNo.Text.Trim()), out _message).ToList();
                    if (FolderList.Count <= 0)
                    {

                        dgvFolderDetails.DataSource = FolderList;
                        MessageBox.Show(_message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtCartonNo.Text = string.Empty;
                        txtCartonNo.Focus();

                    }
                    else
                    {
                        dgvFolderDetails.AutoGenerateColumns = false;
                        dgvFolderDetails.DataSource = FolderList;
                        DisableCheckBoxes();
                        chkAll.Focus();
                    }
                }
                else
                {
                    MessageBox.Show("Please enter carton no.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtCartonNo.Focus();
                    return;
                }
            }
            catch (Exception)
            {

                throw;
            }
            Cursor.Current = Cursors.Default;
        }

        private void chkAll_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAll.Checked)
            {
                for (int i = 0; i <= dgvFolderDetails.Rows.Count - 1; i++)
                {
                    if (dgvFolderDetails.Rows[i].Cells["Select"].ReadOnly == false)
                        dgvFolderDetails.Rows[i].Cells["Select"].Value = true;
                }
            }
            else
            {
                for (int i = 0; i <= dgvFolderDetails.Rows.Count - 1; i++)
                {
                    if (dgvFolderDetails.Rows[i].Cells["Select"].ReadOnly == false)
                        dgvFolderDetails.Rows[i].Cells["Select"].Value = false;
                }
            }
        }

        private void DisableCheckBoxes()
        {

            foreach (DataGridViewRow row in dgvFolderDetails.Rows)
            {

                if (Convert.ToInt64(row.Cells["NoOfForms"].Value) < 100)
                {
                    row.Cells["Select"].ReadOnly = true;
                }
                else
                {
                    row.Cells["Select"].ReadOnly = false;
                }

            }
        }

    }
}

