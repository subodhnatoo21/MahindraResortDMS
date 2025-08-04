using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Data.OleDb;
using System.Globalization;
using System.Reflection;
using MahindraResortDMS.UI.Style;
using MahindraResortDMS.UI.ServiceRetrivedReceipt;

namespace MahindraResortDMS.UI.Controls
{
    public partial class ucRetrivalUpload : UserControl
    {


        wsRetrivedReceiptSoapClient wsretrival = new wsRetrivedReceiptSoapClient(); 

        List<tblRetrived> listtoRetrivedData = new List<tblRetrived>();
        DateTime serverDate,  UploadDateTime;
        string _Message = String.Empty;

        public ucRetrivalUpload()
        {
            InitializeComponent();
            Painter.Paint(this);
        }

        private void btnBrowes_Click(object sender, EventArgs e)
        {
            
            openExcelFile.Filter = "Excel files (*.xls)|*.xls";
            openExcelFile.Title = "Upload File";
            openExcelFile.RestoreDirectory=true;
            if (openExcelFile.ShowDialog() == DialogResult.OK)
            {
                txtUploadFileName.Text = openExcelFile.FileName;                
            }
        }
        long _RegionID = 0;
        /// <summary>
        /// Handles the Click event of the btnUpload control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void btnUpload_Click(object sender, EventArgs e)
        {
            if (txtUploadFileName.Text == string.Empty)
            {
                MessageBox.Show("Please select the file to upload", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnBrowes.Focus();
                return;   
            }
            if (txtGivenTo.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Please enter Given to", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtGivenTo.Focus();
                return  ;
            }
            if (txtResonForRetrival.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Please enter the reason for Retrival", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtResonForRetrival.Focus();
                return  ;
            }
    
            btnUpload.Text = "Uploading...";
            btnUpload.Enabled = false;
            progressBar1.Visible = true;
            btnBrowes.Enabled = false;
            CurrentTime = DateTime.Now;
            backgroundWorker1.RunWorkerAsync();
            timer1.Start();
        }

     

        private void tClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

      

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            UploadXLSFile();
        }

        /// <summary>
        /// Handles the RunWorkerCompleted event of the backgroundWorker1 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.ComponentModel.RunWorkerCompletedEventArgs"/> instance containing the event data.</param>
        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
           
            progressBar1.Value = progressBar1.Maximum;

            //progressBar1.Visible = false;
         
            timer1.Stop();

            if (!String.IsNullOrEmpty(_Message))
                MessageBox.Show(_Message,"Upload result",MessageBoxButtons.OK,MessageBoxIcon.Information);
            _Message = string.Empty;
            tsTimeElapsed.Text = string.Empty;
            btnUpload.Enabled = true;
            btnUpload.Text = "Upload";
            txtUploadFileName.Text = string.Empty;
            btnBrowes.Enabled = true;
            progressBar1.Visible = false;
            //cmbRegion.Enabled = true;
            lblTotalRecords.Text = string.Empty ;
            txtResonForRetrival.Text = string.Empty;
            txtGivenTo.Text = string.Empty;
        }
        DateTime CurrentTime = DateTime.Now;
        /// <summary>
        /// Handles the Tick event of the timer1 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void timer1_Tick(object sender, EventArgs e)
        {

            TimeSpan ts = DateTime.Now.Subtract(CurrentTime);
            string sTime = " ..." + ts.Minutes.ToString("00") + ":" + ts.Seconds.ToString("00") + ":" + ts.Milliseconds.ToString("000");
            tsTimeElapsed.Text = "Time Elapsed : " + sTime;
            if (progressBar1.Value == progressBar1.Maximum)
            {
                progressBar1.Value = 0;
            }
            progressBar1.PerformStep();
        }


        #region uninorDumpUpload


        public String FinalWorkSheetName = "";
        DateTime date = DateTime.Now;
        string _FileName = string.Empty;
        string _folderName = string.Empty;


        /// <summary>
        /// Upload the XLS file 
        /// </summary>
        public void UploadXLSFile()
        {

            //AIBCDataContext _AIBCDataContext = new AIBCDataContext();

            wsretrival = new wsRetrivedReceiptSoapClient(); 

             //used to get work sheet names from uploaed file
            System.Data.DataTable dtWorksheetName = null;
             //if 1=means excel file has given worksheet 0=not found worksheet
             int WorkSheetFound = 0;
             UploadDateTime=Convert.ToDateTime(dtpRetrivalDate.Value);
            if (txtUploadFileName.Text != "")
            {

                //Make Oledb Connection with Uploaded File
                String sConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;" + "Data Source=" + txtUploadFileName.Text + ";" + "Extended Properties=ImportMixedTypes=Text;Excel 8.0;TypeGuessRows=0;HDR=Yes;IMEX=1;";
                OleDbConnection objConn = new OleDbConnection(sConnectionString);
                 _FileName = txtUploadFileName.Text.Substring(txtUploadFileName.Text.LastIndexOf("\\") + 1, (txtUploadFileName.Text.Length - 1) - txtUploadFileName.Text.LastIndexOf("\\"));
                 _folderName = txtUploadFileName.Text.Substring(0, txtUploadFileName.Text.LastIndexOf("\\") + 1);
                 try
                 {
                     objConn.Open();
                     dtWorksheetName = new System.Data.DataTable();

                     //Get Worksheet Names 
                     dtWorksheetName = objConn.GetSchema("Tables");

                     //Check whether the "Data" Worksheet Found
                     WorkSheetFound = dtWorksheetName.Select("Table_NAME = 'Sheet1$'").Count();
                     FinalWorkSheetName = "Sheet1";


                     //End Program if "Data" Worksheet not found
                     if (WorkSheetFound <= 0)
                     {
                         _Message = "Your Excel do not have first worksheet named " + FinalWorkSheetName + ". Please rename first workseet as " + FinalWorkSheetName;
                         return;
                     }

                     //Read "Sheet1" Worksheet 
                     OleDbCommand objCmdSelect = null;
                     objCmdSelect = new OleDbCommand("SELECT * FROM [" + FinalWorkSheetName + "$] ", objConn);
                     objCmdSelect.CommandTimeout = 0;
                     OleDbDataAdapter objAdapter1 = new OleDbDataAdapter();
                     objAdapter1.SelectCommand = objCmdSelect;
                     DataTable objDataTableSheet1 = new DataTable();
                     objAdapter1.Fill(objDataTableSheet1);

                     if (!ValidateExcel(objDataTableSheet1))
                     {
                         _Message = "Invalid File format ";
                         return;
                     }
                     serverDate = wsretrival.GetServerDate();


                     //Nullable<DateTime> dt = null;
                     listtoRetrivedData = new List<tblRetrived> ();
                     listtoRetrivedData = (from _values in objDataTableSheet1.AsEnumerable()
                                             select new tblRetrived
                                             {
                                                 // Here WareHouseBarcode value pass through  CartonNo it is Seperated in CartonNo,FolderNo,FormNo In  DL
                                                 CAFBarcode = Convert.ToString(_values.Field<object>("CAFBarcode")),
                                                 MobileNo = Convert.ToInt64(_values.Field<object>("MobileNo")),
                                                 GivenTo = Convert.ToString(txtGivenTo.Text.Trim()),
                                                 ReasonForRetrival=Convert.ToString(txtResonForRetrival.Text.Trim()),
                                             }).ToList();
                     
                      
                         SetControlPropertyValue(lblTotalRecords, "Text", "Total Records: " + Convert.ToString(listtoRetrivedData.Count));

                         ArrayOfTblRetrived g = new  ArrayOfTblRetrived();
                         listtoRetrivedData.ForEach(tst => g.Add(tst));
                         List<V_WarehouseRetrivalBulkUpload> ErrorList = new List<V_WarehouseRetrivalBulkUpload>();
                         ErrorList = wsretrival.bulkExcelupload(g,Convert.ToInt64(FormMDI.LoginId), out _Message).ToList();
                         
                        ////if error list contains the data then wrinting that data to CSV
                         if (ErrorList.Count > 0)
                         {
                             string FileName = "Not_Retrived_List" + serverDate.ToString("dd_MM_yyyy_hhmmss") + ".CSV";
                             File.WriteAllText(_folderName + FileName, CreateCSVFromGenericList(ErrorList));
                             _Message += ".\n Not uploaded File (" + FileName + ") generated Successfully";
                             //return true;
                         }

                         listtoRetrivedData.Clear();
                         listtoRetrivedData = null;
                 }
                 catch (Exception ex)
                 {
                     _Message = ex.Message;
                 }
                 finally
                 {
                     objConn.Close();
                 }
            }
            else
            {
                _Message = "Please select file.";
            }
        }

        /// <summary>
        /// Validates the excel. 
        /// </summary>
        /// <param name="objDataTableSheet1">The obj data table sheet1.</param>
        /// <returns></returns>
        private bool ValidateExcel(DataTable objDataTableSheet1)
        {
            string sourceFile = Application.StartupPath + "\\StandardFormats\\RetrivedUploadFormat.xls";
            String sConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;" + "Data Source=" + sourceFile + ";" + "Extended Properties=ImportMixedTypes=Text;Excel 8.0;TypeGuessRows=0;HDR=Yes;IMEX=1;";
            OleDbConnection objConn = new OleDbConnection(sConnectionString);
            OleDbCommand objCmdSelect = null;
            objCmdSelect = new OleDbCommand("SELECT * FROM [" + FinalWorkSheetName + "$]", objConn);
            objCmdSelect.CommandTimeout = 0;
            OleDbDataAdapter objAdapter1 = new OleDbDataAdapter();
            objAdapter1.SelectCommand = objCmdSelect;
            DataTable objDataTableSheet2 = new DataTable();
            objAdapter1.Fill(objDataTableSheet2);

            //getting the source file columns
            List<string> SourceFileColumnList = new List<string>();
            for (int i = 0; i < objDataTableSheet2.Columns.Count; i++)
            {
                SourceFileColumnList.Add(objDataTableSheet2.Columns[i].ColumnName.ToString().Trim().ToUpper());
            }
            //getting the upload file columns
            List<string> UploadFileColumnList = new List<string>();
            for (int i = 0; i < objDataTableSheet1.Columns.Count; i++)
            {
                UploadFileColumnList.Add(objDataTableSheet1.Columns[i].ColumnName.ToString().Trim().ToUpper());
            }
            int count = 0;
            foreach (string item in SourceFileColumnList)
            {
                foreach (string item2 in UploadFileColumnList)
                {
                    if (item2 == item)
                    {
                        count++;
                    }
                }
            }
             bool result=false;
            if (SourceFileColumnList.Count == count)
            { 
                 result=true;
            }
            //checks the upload file columns with the source file columns
           // = SourceFileColumnList.SequenceEqual(UploadFileColumnList);
            objConn.Close();
            return result;
        }

       
        
        #endregion
        /// <summary>
        /// To down satandard XLS format
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void lbDownloadStandardFormat_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                string sourceFile = Application.StartupPath + "\\StandardFormats\\RetrivedUploadFormat.xls";
                string DestinationFile = string.Empty;
                string strMsg = string.Empty;

                FolderBrowserDialog fd = new FolderBrowserDialog();
                if (fd.ShowDialog() == DialogResult.OK)
                {
                    DestinationFile = fd.SelectedPath + "\\" + DateTime.Now.ToString().Replace('/', '_').Replace(':', '_').Replace(' ', '_') + ".xls";
                    File.Copy(sourceFile, DestinationFile);
                    MessageBox.Show("File downloaded successfully..", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    //Global.DownLoadStandardFormatFile("RetrivedUploadFormat.xls", "", fd.SelectedPath, out strMsg);
                    //MessageBox.Show(strMsg, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        

        /// <summary>
        /// Handles the Load event of the ucUploadSkyMail control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void ucUploadSkyMail_Load(object sender, EventArgs e)
        {
            
            DateTime serverDate;
            serverDate = wsretrival.GetServerDate();
            dtpRetrivalDate.Value = serverDate;
        }

        /// <summary>
        /// 
        /// </summary>
        delegate void SetControlValueCallback(Control oControl, string propName, object propValue);

        /// <summary>
        /// Sets the control property value.
        /// </summary>
        /// <param name="oControl">The o control.</param>
        /// <param name="propName">Name of the prop.</param>
        /// <param name="propValue">The prop value.</param>
        private void SetControlPropertyValue(Control oControl, string propName, object propValue)
        {
            if (oControl.InvokeRequired)
            {
                SetControlValueCallback d = new SetControlValueCallback(SetControlPropertyValue);
                oControl.Invoke(d, new object[] { oControl, propName, propValue });
            }
            else
            {
                Type t = oControl.GetType();
                PropertyInfo[] props = t.GetProperties();
                foreach (PropertyInfo p in props)
                {
                    if (p.Name.ToUpper() == propName.ToUpper())
                    {
                        p.SetValue(oControl, propValue, null);
                    }
                }
            }
        }
       
        /// <summary>
        /// Creates the CSV from generic list.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list">The list.</param>
        /// <returns></returns>
        public string CreateCSVFromGenericList<T>(List<T> list ) where T : class
        {

            if (list == null || list.Count == 0) return string.Empty;

            //get type from 0th member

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
                
                if (pi.Name.ToUpper() == "CAFBARCODE" || pi.Name.ToUpper() == "MOBILENO" || pi.Name.ToUpper() == "REMARK")
                { sw.Append(pi.Name.ToUpper() + ","); }
                else
                {
                   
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
                    if (pi.Name.ToUpper() == "CAFBARCODE" || pi.Name.ToUpper() == "MOBILENO" || pi.Name.ToUpper() == "REMARK")
                    { //this is the row+col intersection (the value)
                        string whatToWrite = string.Empty;

                        whatToWrite =

                                Convert.ToString(item.GetType()

                                .GetProperty(pi.Name)

                                .GetValue(item, null))

                                .Replace(',', ' ') + ',';

                        sw.Append(whatToWrite); }
                    else
                    {
                       

                    }  
                }

                sw.Append("\r\n");
            }
            return sw.ToString();
        }
    }
}
