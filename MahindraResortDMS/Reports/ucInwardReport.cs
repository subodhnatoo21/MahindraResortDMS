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
using System.Data.SqlClient;
using System.Configuration;

namespace MahindraResortDMS.UI.Controls
{
    public partial class ucInwardReport : UserControl
    {
        public ucInwardReport()
        {
            InitializeComponent();
            Painter.Paint(this);
        }

        wsReportsSoapClient wsobj = new wsReportsSoapClient();
        List<STP_Reports_InwardReportResult> rptobj = new List<STP_Reports_InwardReportResult>();
        DataTable dt = new DataTable();

        private void btnsave_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            if (!ValidateControls())
            {
                return;
            }

            SqlConnection objConn = null;
            var con = ConfigurationManager.ConnectionStrings["IdeaMHChurnDemoConnectionString"].ToString();
            objConn = new SqlConnection(con);
            using (objConn)
            {
                DataSet ds = new DataSet();
                SqlCommand sqlComm = new SqlCommand();
                sqlComm.Connection = objConn;
                sqlComm.CommandText = "STP_Reports_InwardReport";

                sqlComm.Parameters.AddWithValue("@FromDate", dtpFrom.Value.Date);
                sqlComm.Parameters.AddWithValue("@ToDate", dtpTo.Value.Date);
                sqlComm.CommandTimeout = 180;
                sqlComm.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = sqlComm;
                da.Fill(ds);

                dt = ds.Tables[0];
                //if (dt.Rows.Count == 0)
                //{
                //    var dr = dt.NewRow();
                //    dt.Rows.Add(dr);
                //}


                string _message = string.Empty;
                // rptobj = wsobj.GetInwardReport(dtpFrom.Value.Date, dtpTo.Value.Date, out _message).ToList();
                reportViewer1.RefreshReport();
                if (dt.Rows.Count > 0)
                {
                    string dataEntryID = string.Empty;

                    Microsoft.Reporting.WinForms.ReportDataSource rds0 = new Microsoft.Reporting.WinForms.ReportDataSource();
                    string path = System.Windows.Forms.Application.StartupPath + "\\Reports\\rdInwardReport.rdlc";

                    rds0.Name = "dsInwardReport";
                    rds0.Value = dt;

                    reportViewer1.LocalReport.DataSources.Clear();
                    reportViewer1.LocalReport.DataSources.Add(rds0);

                    reportViewer1.LocalReport.ReportPath = path;
                    reportViewer1.LocalReport.Refresh();
                    reportViewer1.RefreshReport();
                    reportViewer1.Visible = true;
                    reportViewer1.LocalReport.DisplayName = "Inward Report " + dtpFrom.Value.Date.ToString("dd-MMM-yyyy") + " To " + dtpTo.Value.Date.ToString("dd-MMM-yyyy");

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
            else if (tsDateDiff.Days + 1 > 7)
            {
                MessageBox.Show("Date difference should be less than or equal to 7 days", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dtpFrom.Focus();
                return false;
            }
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

        }

        private void tClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                rptobj = ConvertDataTableToList<STP_Reports_InwardReportResult>(dt);
                //List<DataRow> list = dt.AsEnumerable().ToList();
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
                Cursor.Current = Cursors.Default;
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

        private List<T> ConvertDataTableToList<T>(DataTable dt)
        {
            List<T> data = new List<T>();
            foreach (DataRow row in dt.Rows)
            {
                T item = GetItem<T>(row);
                data.Add(item);
            }
            return data;
        }

        private T GetItem<T>(DataRow dr)
        {
            Type temp = typeof(T);
            T obj = Activator.CreateInstance<T>();

            foreach (DataColumn column in dr.Table.Columns)
            {
                PropertyInfo[] properties = temp.GetProperties();
                var prop = properties.FirstOrDefault(x => x.Name == column.ColumnName);
                foreach (PropertyInfo pro in temp.GetProperties())
                {
                    if (pro.Name == column.ColumnName)
                    {
                        if (!Convert.IsDBNull(dr[column.ColumnName]))
                        {
                            pro.SetValue(obj, dr[column.ColumnName], null);
                        }
                    }
                    else
                        continue;
                }
            }
            return obj;
        }
    }
}

