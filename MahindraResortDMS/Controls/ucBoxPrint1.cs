using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MPWarehouseChurn.UI.Style;
using MPWarehouseChurn.UI.Classes;
using MPWarehouseChurn.UI.ServiceBarcodePrint;
using System.IO;
using System.Reflection;
using BarcodePRINTER;
using Microsoft.Reporting.WinForms;

namespace MPWarehouseChurn.UI.Controls
{
    public partial class ucBoxPrint1 : UserControl
    {
        public ucBoxPrint1()
        {
            InitializeComponent();
            Painter.Paint(this);
        }

        wsBarcodePrintingSoapClient wsobj = new wsBarcodePrintingSoapClient();
        List<STP_BarcodePrinting_GetPrintOutDetailsOnCartonAgencyResult> rptobj = new List<STP_BarcodePrinting_GetPrintOutDetailsOnCartonAgencyResult>();
        List<tblAgencyMaster> objListtblAgencyMaster = new List<tblAgencyMaster>();
        public int? printFlag = 0;

        private void ucBoxPrint_Load(object sender, EventArgs e)
        {
           // BindDDLAgency();
            txtCartonNo.Focus();
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            if (!ValidateControls())
            {
                return;
            }

            string _message = string.Empty;
          //  rptobj = wsobj.GetRecordsforPrinting(txtCartonNo.Text.Trim(), Convert.ToInt32(cmbAgency.SelectedValue), Convert.ToInt64(FormMDI.LoginId), out _message).ToList();

            foreach (var lst in rptobj)
            {
                _2of5 obj = new _2of5();
                lst.MobileNoBarcode = Convert.ToString(obj.PrecisionID_ITF(Convert.ToString(lst.MobileNo)));
            }


            reportViewer1.RefreshReport();
            if (rptobj.Count > 0)
            {
                string dataEntryID = string.Empty;

                printFlag = Convert.ToInt32(rptobj[0].PrintFlag);

                Microsoft.Reporting.WinForms.ReportDataSource rds0 = new Microsoft.Reporting.WinForms.ReportDataSource();
                string path = System.Windows.Forms.Application.StartupPath + "\\Controls\\rdInwardBarcodePrinting.rdlc";

                rds0.Name = "dsInwardBarcodePrint";
                rds0.Value = rptobj;

                _2of5 obj = null;
                obj = new _2of5();
               // string BarCode = obj.PrecisionID_ITF(Convert.ToString(rptobj[0].PrintedBarcode));
                ReportParameter rp = new ReportParameter("PrintedBarcode", rptobj[0].PrintedBarcode);

              
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(rds0);

                reportViewer1.LocalReport.ReportPath = path;
                reportViewer1.LocalReport.Refresh();
                reportViewer1.LocalReport.SetParameters(rp);
                reportViewer1.RefreshReport();
                reportViewer1.Visible = true;
                //    reportViewer1.LocalReport.DisplayName = "Inward Report " + dtpFrom.Value.Date.ToString("dd-MMM-yyyy") + " To " + dtpTo.Value.Date.ToString("dd-MMM-yyyy");

                Cursor.Current = Cursors.Default;
            }
            else
            {
                reportViewer1.Visible = false;
                MessageBox.Show("Carton number is not found", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCartonNo.Text = string.Empty;
                txtCartonNo.Focus();
                Cursor.Current = Cursors.Default;
                return;
            }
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

        private void reportViewer1_Print(object sender, ReportPrintEventArgs e)
        {
            //if admin
            if (FormMDI.RoleID == 1)
            {
                if (printFlag == 1)
                {
                    if (MessageBox.Show(this, "Do you want to regenerate print?", "Information", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {

                    }
                    else
                    {
                        e.Cancel = true;
                        return;
                    }
                }

            }
            else
            {
                if (printFlag == 1)
                {
                    MessageBox.Show("Printout is already given", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    e.Cancel = true;
                    return;
                }
            }
        }

        private void reportViewer1_PrintingBegin(object sender, ReportPrintEventArgs e)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;

                string _message = string.Empty;
               // wsobj.UpdatePrintingFlag(txtCartonNo.Text.Trim(), Convert.ToInt32(cmbAgency.SelectedValue), Convert.ToInt32(FormMDI.LoginId), out _message);
              //  MessageBox.Show(_message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCartonNo.Focus();

                Cursor.Current = Cursors.Default;
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        private void txtCartonNo_TextChanged(object sender, EventArgs e)
        {
            reportViewer1.Visible = false;

        }

        private void cmbAgency_SelectedIndexChanged(object sender, EventArgs e)
        {
            reportViewer1.Visible = false;
        }
    }
}

