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
using MahindraResortDMS.UI.ServiceReports;
using System.IO;
using System.Reflection;

namespace MahindraResortDMS.UI.Controls
{
    public partial class ucWarehouseManualReceiptReport : UserControl
    {
        public ucWarehouseManualReceiptReport()
        {
            InitializeComponent();
            Painter.Paint(this);
        }

        wsReportsSoapClient wsobj = new wsReportsSoapClient();
        List<STP_Reports_WarehouseManualReportResult> rptobj = new List<STP_Reports_WarehouseManualReportResult>();
        List<long> selectedSpokeID = new List<long>();
        List<tblCAFStatus> lstCAFStatus = new List<tblCAFStatus>();

        private void btnsave_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            if (!ValidateControls())
            {
                return;
            }
         
            string _message = string.Empty;
            rptobj = wsobj.GetWarehouseManualReceiptReport(dtpFrom.Value.Date, dtpTo.Value.Date, Convert.ToInt32(cmbCAFStatus.SelectedValue), out _message).ToList();
            reportViewer1.RefreshReport();
            if (rptobj.Count > 0)
            {
                string dataEntryID = string.Empty;

                Microsoft.Reporting.WinForms.ReportDataSource rds0 = new Microsoft.Reporting.WinForms.ReportDataSource();
                string path = System.Windows.Forms.Application.StartupPath + "\\Reports\\rdWarehouseManualReceiptReport.rdlc";

                rds0.Name = "dsWarehouseManualReport";
                rds0.Value = rptobj;

                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(rds0);

                reportViewer1.LocalReport.ReportPath = path;
                reportViewer1.LocalReport.Refresh();
                reportViewer1.RefreshReport();
                reportViewer1.Visible = true;
                reportViewer1.LocalReport.DisplayName = "Warehouse Manual Receipt Report " + dtpFrom.Value.Date.ToString("dd-MMM-yyyy") + " To " + dtpTo.Value.Date.ToString("dd-MMM-yyyy");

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

        public void BindDDLCAFStatus()
        {
            try
            {
                lstCAFStatus = wsobj.GetAllCAFStatus();
                if (lstCAFStatus != null)
                {
                    tblCAFStatus FirstElement = new tblCAFStatus();
                    FirstElement.CAFStatusID = 0;
                    FirstElement.CAFStatus = "ALL";
                    lstCAFStatus.Insert(0, FirstElement);
                    cmbCAFStatus.DataSource = lstCAFStatus;
                    cmbCAFStatus.DisplayMember = "CAFStatus";
                    cmbCAFStatus.ValueMember = "CAFStatusID";
                    cmbCAFStatus.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private bool ValidateControls()
        {
            TimeSpan tsDateDiff = new TimeSpan();
            tsDateDiff = dtpTo.Value - dtpFrom.Value;

            if (dtpFrom.Text.Trim() == "")
            {
                MessageBox.Show("Please select the From Date ", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dtpFrom.Focus();
                return false;
            }
            else if (dtpTo.Text.Trim() == "")
            {
                MessageBox.Show("Please select the To Date ", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dtpTo.Focus();
                return false;
            }
            else if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {

                MessageBox.Show("From Date should be less than or equal to To Date", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dtpFrom.Focus();
                return false;
            }
            //else if (tsDateDiff.Days + 1 > 7)
            //{
            //    MessageBox.Show("Date difference should be less than or equal to 7 days", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    dtpFrom.Focus();
            //    return false;
            //}
            else
            {
                return true;
            }
        }

        private void ucCSAReceiptReport_Load(object sender, EventArgs e)
        {
            DateTime serverdate = wsobj.GetServerDate();
            dtpFrom.MaxDate = serverdate;
            dtpTo.MaxDate = serverdate;
            dtpFrom.Focus();
            BindDDLCAFStatus();
        }

        private void tClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                if (rptobj.Count <= 0)
                {
                    MessageBox.Show("Sorry Report is not generated....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                SaveFileDialog sd = new SaveFileDialog();
                sd.Filter = ".CSV|*.csv";

                if (sd.ShowDialog() == DialogResult.OK)
                {
                    string filePath = sd.FileName.ToString();

                    if (rptobj.Count > 0)
                    {
                        File.WriteAllText(filePath, CreateCSVFromGenericList(rptobj));
                        MessageBox.Show("File Exported Successfully");
                    }
                }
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
    }
}

