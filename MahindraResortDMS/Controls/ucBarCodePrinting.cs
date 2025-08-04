using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
//using CrystalDecisions.CrystalReports.Engine;
using BarcodePRINTER;
//using CrystalDecisions.Shared;
using System.Collections;
//using ROBPostpaid.Reports;
using MPWarehouseChurn.UI.Style;

namespace MPWarehouseChurn.UI.Controls
{
    public partial class ucBarCodePrinting : UserControl
    {
        //ServiceBarcodePrint.wsBarcodePrintingSoapClient wsBarcodePrint = new ServiceBarcodePrint.wsBarcodePrintingSoapClient();
        //ServiceBarcodePrint.tblReceiptBox tblobj = new ServiceBarcodePrint.tblReceiptBox();
        //List<ServiceBarcodePrint.tblReceiptBox> lstBarcode = new List<ServiceBarcodePrint.tblReceiptBox>();

        Int64 fromBarcodeValid, toBarcodeValid;
        string _message = string.Empty;

        public ucBarCodePrinting()
        {
            InitializeComponent();
            Painter.Paint(this);
            PrintEvent();
        }

        /// Print Event
        public void PrintEvent()
        {
            //foreach (Control control in crViewer.Controls)
            //{
            //    if (control is System.Windows.Forms.ToolStrip)
            //    {
            //        //Default Print Button
            //        ToolStripItem tsItem = ((ToolStrip)control).Items[1];
            //        tsItem.Click += new EventHandler(tsItem_Click);
            //    }
            //}
        }
        
        /// <summary>
        /// Handles the Click event of the tClose control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void tClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void txtBoxNoFrom_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= (char)48 & e.KeyChar <= (char)57) | e.KeyChar == (char)8 | e.KeyChar == (char)3 | e.KeyChar == 22)
            {
            }
            else
            {
                e.Handled = true;
            }
        }

        private void txtBoxNoTo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= (char)48 & e.KeyChar <= (char)57) | e.KeyChar == (char)8 | e.KeyChar == (char)3 | e.KeyChar == 22)
            {
            }
            else
            {
                e.Handled = true;
            }
        }

        private void ucBarCodePrinting_Load(object sender, EventArgs e)
        {
            cmbAgency.SelectedIndex = 1;
            //comboBox1.SelectedIndex = 0;
        }

        /// <summary>
        /// Code to Validate data
        /// </summary>
        /// <returns></returns>
        private bool Valid()
        {
            if (txtCartonNo.Text.Trim() == "")
            {
                MessageBox.Show(this, "Please Enter Box No.From", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCartonNo.Focus();
                return false;
            }

            //if (txtBoxNoTo.Text.Trim() == "")
            //{
            //    MessageBox.Show(this, "Please Enter Box No.To", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    txtBoxNoTo.Focus();
            //    return false;
            //}

            //if (Convert.ToInt64(txtBoxNoFrom.Text) > Convert.ToInt64(txtBoxNoTo.Text))
            //{
            //    MessageBox.Show("Box No.To should be greater than Box No.From", "Info");
            //    txtBoxNoTo.Focus();
            //    return false;
            //}
            //if (comboBox1.SelectedIndex < 0)
            //{

            //    MessageBox.Show("Please Select Type of Mailing Label", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    comboBox1.Focus();
            //    return false;
            //}

            //if (cmbTypeofBox.SelectedIndex < 0)
            //{

            //    MessageBox.Show("Please Select Type Box", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    cmbTypeofBox.Focus();
            //    return false;
            //}
            return true;
        }

        String Lables = "";
        private void btnGenerateBarCode_Click(object sender, EventArgs e)
        {

            //if (Valid() == false)
            //{
            //    return;
            //}
            //txtBoxNoTo.Text = txtBoxNoFrom.Text;
            //ArrayList Range = new ArrayList();
            //for (Int32 i = 0; i < Convert.ToInt32(txtBoxNoTo.Text.Trim()) - Convert.ToInt32(txtBoxNoFrom.Text.Trim()) + 1; i++)
            //{
            //    Int32 Boxno = Convert.ToInt32(txtBoxNoFrom.Text.Trim()) + i;
            //    Range.Add(Boxno);
            //}
            //string str = string.Empty;

            ////Get List of FolderNo's having BarcodeFlag==False
            //lstBarcode = wsBarcodePrint.GetFolderNo(Convert.ToInt64(txtBoxNoFrom.Text), Convert.ToInt64(txtBoxNoTo.Text), FormMDI.LoginId, out _message).ToList();
            //if (lstBarcode.Count > 0)
            //{
            //    ArrayList barcodeList = new ArrayList();
            //    foreach (ServiceBarcodePrint.tblReceiptBox item in lstBarcode)
            //    {
            //        Range.Remove(Convert.ToInt32(item.FolderNo));
            //    }

            //    if (Range.Count >= 1)
            //    {
            //        txtBoxNoTo.Text = "";
            //        txtBoxNoFrom.Text = "";
            //        txtBoxNoFrom.Focus();
            //        for (int i = 0; i <= Range.Count - 1; i++)
            //        {
            //            str += (i == Range.Count - 1 ? Range[i].ToString() + "." : Range[i].ToString() + "," + Environment.NewLine);
            //        }
            //        MessageBox.Show("Already Printed Box No. :" + Environment.NewLine + str, "Information");
            //        return;
            //    }

            //    fromBarcodeValid = Convert.ToInt64(lstBarcode[0].FolderNo);
            //    toBarcodeValid = Convert.ToInt64(lstBarcode[lstBarcode.Count - 1].FolderNo);

            //    #region Code for Barcode Printing

            //    if (!Valid())
            //        return;

            //    int Result = 0;
            //    //if (cmbTypeofBox.SelectedIndex == 0)
            //    //{
            //    //    Result = 50;
            //    //}
            //    //else
            //    //{
            //    //    Result = 100;
            //    //}
            //    //Cursor = Cursors.WaitCursor;

            //    Result = 50;

            //    #region AssignData
            //    //if (comboBox1.SelectedIndex == 0)
            //    //{
            //    //    Lables = "65";
            //    //}
            //    //else
            //    //{
            //    //    Lables = "100";
            //    //}
            //    Lables = "100";
            //    DataTable Dt = new DataTable();
            //    DataColumn BoxFileColumn = new DataColumn();
            //    BoxFileColumn.ColumnName = "BoxFile";
            //    BoxFileColumn.DataType = System.Type.GetType("System.String");
            //    Dt.Columns.Add(BoxFileColumn);

            //    DataColumn BarCodeColumn = new DataColumn();
            //    BarCodeColumn.ColumnName = "BarCode";
            //    BarCodeColumn.DataType = System.Type.GetType("System.String");
            //    Dt.Columns.Add(BarCodeColumn);

            //    #endregion

            //    //if (textBox1.Text.Trim() != "")
            //    {
            //        #region getdata

            //        if (toBarcodeValid >= fromBarcodeValid)
            //        {
            //            for (int j = 0; j <= toBarcodeValid - fromBarcodeValid; j++)
            //            {
            //                //String S = Convert.ToString(txtBoxNoFrom.Text.Trim());
            //                String S = Convert.ToString(fromBarcodeValid);
            //                S = S.PadLeft(7, '0');
            //                Int64 BoxFile = 0;
            //                string BarCode = "";
            //                BoxFile = Convert.ToInt64(S) + j;

            //                _2of5 obj = null;
            //                for (int i = 1; i <= Result; i++)
            //                {
            //                    string A1 = Convert.ToString(BoxFile).PadLeft(7, '0') + Convert.ToString(i).PadLeft(3, '0');
            //                    obj = new _2of5();
            //                    BarCode = obj.PrecisionID_ITF(Convert.ToString(A1));
            //                    DataRow newRow = Dt.NewRow();
            //                    newRow["BoxFile"] = Convert.ToString(A1);
            //                    newRow["BarCode"] = BarCode;
            //                    Dt.Rows.Add(newRow);
            //                }
            //            }
            //        }
            //        else
            //        {
            //            MessageBox.Show("Box No.To should be greater than Box No.From", "Info");
            //            return;
            //        }
            //        #endregion

            //        if (Dt.Rows.Count > 0)
            //        {
            //            if (Lables == "100")
            //            {
            //                rptBarcodePrinter objxx = new rptBarcodePrinter();
            //                objxx.SetDataSource(Dt);
            //                foreach (ReportObject rptObject in objxx.Section3.ReportObjects)
            //                {
            //                    #region FontStyle

            //                    CrystalDecisions.CrystalReports.Engine.FieldObject fldObject;
            //                    Font font = new Font("PrecisionID ITF 04 DEMO", 16f, FontStyle.Regular);
            //                    switch (rptObject.Kind.ToString())
            //                    {
            //                        case "FieldObject":
            //                            fldObject = (CrystalDecisions.CrystalReports.Engine.FieldObject)
            //                              rptObject;
            //                            if (fldObject.Name.ToUpper().Contains("BarCode"))
            //                                fldObject.ApplyFont(font);
            //                            break;
            //                        default:
            //                            break;
            //                    }
            //                    #endregion
            //                }

            //                objxx.PrintOptions.PaperSize = CrystalDecisions.Shared.PaperSize.PaperA4;
            //                crViewer.ReportSource = objxx;
            //            }
            //            //else if (Lables == "65")
            //            //{
            //            //    rptBarcodePrinter65Labels objxx = new rptBarcodePrinter65Labels();
            //            //    objxx.SetDataSource(Dt);
            //            //    foreach (ReportObject rptObject in objxx.Section3.ReportObjects)
            //            //    {
            //            //        #region FontStyle

            //            //        CrystalDecisions.CrystalReports.Engine.FieldObject fldObject;
            //            //        Font font = new Font("PrecisionID ITF 04 DEMO", 16f, FontStyle.Regular);
            //            //        switch (rptObject.Kind.ToString())
            //            //        {
            //            //            case "FieldObject":
            //            //                fldObject = (CrystalDecisions.CrystalReports.Engine.FieldObject)
            //            //                  rptObject;
            //            //                if (fldObject.Name.ToUpper().Contains("BarCode"))
            //            //                    fldObject.ApplyFont(font);
            //            //                break;
            //            //            default:
            //            //                break;
            //            //        }
            //            //        #endregion
            //            //    }
            //            //    crViewer.ReportSource = objxx;
            //            //}
            //        }
            //    }

            //    #endregion

            //    #region Code for Updating BarcodeFlag in table tblReceiptBox

            //    ///// Code to Update BarcodeFlag=True in table tblReceiptBox and not for HOAdmin Login
            //    //if (FormMDI.LoginId != 1)
            //    //{
            //    //    if (toBarcodeValid >= fromBarcodeValid)
            //    //    {
            //    //        for (Int64 count = fromBarcodeValid; count <= toBarcodeValid; count++)
            //    //        {
            //    //            tblobj.BarcodeFlag = true;
            //    //            wsBarcodePrint.UpdateBarCodeFlag(count, tblobj);
            //    //        }
            //    //    }
            //    //}

            //    #endregion
            //}
            //else
            //{
            //    MessageBox.Show(this, _message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    crViewer.ReportSource = null;
            //}


        }

        /// <summary>
        /// Handles event of Print button of Crystal Report Viewer
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void tsItem_Click(object sender, EventArgs e)
        {
            #region Code for Updating BarcodeFlag in table tblReceiptBox

            /// Code to Update BarcodeFlag=True in table tblReceiptBox and not for HOAdmin Login
            if (FormMDI.LoginId != 1)
            {
                if (toBarcodeValid >= fromBarcodeValid)
                {
                    for (Int64 count = fromBarcodeValid; count <= toBarcodeValid; count++)
                    {
                       // tblobj.BarcodeFlag = true;
                      //  wsBarcodePrint.UpdateBarCodeFlag(count, tblobj);
                    }
                }
            }

            #endregion
        }
    }
}


