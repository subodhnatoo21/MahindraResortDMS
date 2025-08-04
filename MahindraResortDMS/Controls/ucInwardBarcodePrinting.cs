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
using MahindraResortDMS.UI.ServiceBarcodePrint;
using System.IO;
using System.Reflection;
using BarcodePRINTER;
using Microsoft.Reporting.WinForms;
using System.Text.RegularExpressions;

namespace MahindraResortDMS.UI.Controls
{
    public partial class ucInwardBarcodePrinting : UserControl
    {
        public ucInwardBarcodePrinting()
        {
            InitializeComponent();
            Painter.Paint(this);
        }

        wsBarcodePrintingSoapClient wsobj = new wsBarcodePrintingSoapClient();
        List<STP_BarcodePrinting_GetPrintOutDetailsOnCartonAgencyResult> rptobj = new List<STP_BarcodePrinting_GetPrintOutDetailsOnCartonAgencyResult>();
        List<tblAgencyMaster> objListtblAgencyMaster = new List<tblAgencyMaster>();
        List<tblWHType> objListWHType = new List<tblWHType>();
        List<tblBoxCategory> objListBoxCategory = new List<tblBoxCategory>();

        public int? printFlag = 0;

        private void ucInwardBarcodePrinting_Load(object sender, EventArgs e)
        {
            BindDDLAgency();
            cmbAgency.Focus();
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            if (!ValidateControls())
            {
                return;
            }

            string _message = string.Empty;
            string _printCartons = string.Empty;
            string WHName = string.Empty;
            string BoxCategory = string.Empty;

           if (cmbAgency.Text.ToUpper() == "NSB")
           {
               WHName = cmbWHName.Text;
               BoxCategory = cmbBoxCategory.Text;
           }
           else
           {
               WHName = string.Empty;
               BoxCategory = string.Empty;
           }
           rptobj = wsobj.GetRecordsforPrinting(txtCartonNo.Text.Trim(), Convert.ToInt32(cmbAgency.SelectedValue), WHName, BoxCategory, Convert.ToInt64(FormMDI.LoginId), Convert.ToInt32(FormMDI.RoleID), out _printCartons, out _message).ToList();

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

                if (!string.IsNullOrEmpty(_printCartons))
                {
                    MessageBox.Show("List of Cartons already Printed : " + _printCartons, "Information", MessageBoxButtons.OK);
                }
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
                MessageBox.Show("Please enter Carton No.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCartonNo.Focus();
                return false;
            }
            else if (cmbAgency.SelectedIndex == 0)
            {
                MessageBox.Show("Please select agency ", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbAgency.Focus();
                return false;
            }
            else if (cmbAgency.Text.ToUpper() == "NSB" && cmbWHName.SelectedIndex <= 0)
            {
                MessageBox.Show("Select the WH-Name", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbWHName.Focus();
                return false;
            }
            else if (cmbAgency.Text.ToUpper() == "NSB" && cmbBoxCategory.SelectedIndex <= 0)
            {
                MessageBox.Show("Select the Box Category", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbBoxCategory.Focus();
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

        //Bind agency
        public void BindDDLAgency()
        {
            try
            {
                objListtblAgencyMaster = wsobj.GetAllAgencies();

                if (objListtblAgencyMaster != null)
                {
                    tblAgencyMaster FirstElement = new tblAgencyMaster();
                    FirstElement.AgencyID = 0;
                    FirstElement.AgencyName = "--Select--";
                    objListtblAgencyMaster.Insert(0, FirstElement);
                    cmbAgency.DataSource = objListtblAgencyMaster;
                    cmbAgency.DisplayMember = "AgencyName";
                    cmbAgency.ValueMember = "AgencyID";
                    cmbAgency.SelectedIndex = 1;

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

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
                string WHName = string.Empty;
                string BoxCategory = string.Empty;

                if (cmbAgency.Text.ToUpper() == "NSB")
                {
                    WHName = cmbWHName.Text;
                    BoxCategory = cmbBoxCategory.Text;
                }
                else
                {
                    WHName = string.Empty;
                    BoxCategory = string.Empty;
                }

                wsobj.UpdatePrintingFlag(txtCartonNo.Text.Trim(), Convert.ToInt32(cmbAgency.SelectedValue), WHName, BoxCategory, Convert.ToInt32(FormMDI.LoginId), out _message);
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

            lblWHName.Visible = false;
            cmbWHName.Visible = false;

            lblBoxCategory.Visible = false;
            cmbBoxCategory.Visible = false;
            cmbWHName.Text = "";
            cmbAgency.Text = "";

            if (cmbAgency.SelectedIndex > 0)
            {
                if (cmbAgency.Text.ToString().ToUpper() == "NSB")
                {
                    lblWHName.Visible = true;
                    cmbWHName.Visible = true;
                    BindDDLWHName(Convert.ToInt32(cmbAgency.SelectedValue));
                    if (cmbWHName.SelectedIndex > 0)
                        cmbWHName.SelectedIndex = 0;

                    lblBoxCategory.Visible = true;
                    cmbBoxCategory.Visible = true;
                    BindDDLBoxCategory();
                    if (cmbBoxCategory.SelectedIndex > 0)
                        cmbBoxCategory.SelectedIndex = 0;
                    cmbWHName.Focus();

                }
                else
                    txtCartonNo.Focus();

            }
            reportViewer1.Visible = false;
        }


        //Bind agency
        public void BindDDLWHName(int AgencyId)
        {
            try
            {
                objListWHType = wsobj.GetAllWHNames(AgencyId).ToList();
                if (objListWHType.Count > 0)
                {
                    tblWHType FirstElement = new tblWHType();
                    FirstElement.ID = 0;
                    FirstElement.WHName = "--Select--";
                    objListWHType.Insert(0, FirstElement);
                    cmbWHName.DisplayMember = "WHName";
                    cmbWHName.ValueMember = "ID";
                    cmbWHName.DataSource = objListWHType;

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void txtCartonNoFrom_KeyPress(object sender, KeyPressEventArgs e)
        {
            var regex = new Regex(@"[^a-zA-Z0-9,]");
            if (regex.IsMatch(e.KeyChar.ToString()))
            {
                e.Handled = true;
            }
        }

        //Bind Box Category
        public void BindDDLBoxCategory()
        {
            try
            {
                objListBoxCategory = wsobj.GetAllBoxCategory(Convert.ToInt32(cmbWHName.SelectedValue)).ToList();
                //if (objListBoxCategory.Count > 0)
                //{
                tblBoxCategory FirstElement = new tblBoxCategory();
                FirstElement.BoxCategoryID = 0;
                FirstElement.BoxCategory = "--Select--";
                objListBoxCategory.Insert(0, FirstElement);
                cmbBoxCategory.DataSource = objListBoxCategory;
                cmbBoxCategory.DisplayMember = "BoxCategory";
                cmbBoxCategory.ValueMember = "BoxCategoryID";
                // }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cmbWHName_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindDDLBoxCategory();
            cmbBoxCategory.Focus();
        }
    }
}

