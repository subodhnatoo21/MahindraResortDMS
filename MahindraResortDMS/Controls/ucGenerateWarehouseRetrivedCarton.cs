using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MahindraResortDMS.UI.Style;
using MahindraResortDMS.UI.ServiceRetrivedReceipt;

namespace MahindraResortDMS.UI.Controls
{
    public partial class ucGenerateWarehouseRetrivedCarton : UserControl
    {
        wsRetrivedReceiptSoapClient wsgencarton = new wsRetrivedReceiptSoapClient();
        
        public ucGenerateWarehouseRetrivedCarton()
        {
            InitializeComponent();
            Painter.Paint(this);
        }


        private void tClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            dataGridViewOfDs.DataSource = null;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnNewCarton_Click(object sender, EventArgs e)
        {
            try
            {

            
            if (MessageBox.Show("Are you sure you want to create a new Carton ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.No)
            {
                return;
            }

            Cursor.Current = Cursors.WaitCursor;
            long folderNo = 0;
            long _CatronNo = Convert.ToInt64(Convert.ToString(wsgencarton.GetMAxCartonNo())) + 1;

            ///check above carton is already created
            ///
            if (wsgencarton.CheckCartonAlreadyExist(_CatronNo))
            {
                MessageBox.Show("Carton " + _CatronNo + " is already created", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {

                ///Creates the carton with 10 active folders
                //// folderNo = Convert.ToInt64(wsgencarton.GetMaxFolderNo()) + 1;

                folderNo = 0;
                DateTime ServiceDate;
                ServiceDate = wsgencarton.GetServerDate();
                List<tblRetrivedBox> listToinsert = new List<tblRetrivedBox>();


                var list = wsgencarton.GetFolderNo();

                int foldercount = Convert.ToInt32(list.NoOfFolders);

                for (int i = 1; i <= foldercount; i++)
                {
                    tblRetrivedBox tblobj = new tblRetrivedBox();
                    tblobj.FolderNo = i;
                    tblobj.FormNo = 0;
                    tblobj.CreatedBy = FormMDI.LoginName;
                    tblobj.Active = 1;
                    tblobj.CartonNo = _CatronNo;
                    tblobj.CreatedOn = ServiceDate;
                    listToinsert.Add(tblobj);
                    folderNo++;
                }

                ArrayOfTblRetrivedBox g = new  ArrayOfTblRetrivedBox();
                listToinsert.ForEach(tst => g.Add(tst));
                wsgencarton.InsertBoxNORecord(g);
                BindDataGrid();

            }
            Cursor.Current = Cursors.Default;
            }
            catch (Exception ex)
            {
                
            }
        }

        /// <summary>
        /// Bind the grid with boxno's where active flag is 0
        /// </summary>
        public void BindDataGrid()
        {
            
            var query = wsgencarton.GetAllCartonsDetails().ToList();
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
      
        private void ucGenerateWarehouseRetrivedCarton_Load(object sender, EventArgs e)
        {
            BindDataGrid();
            btnNewCarton.Focus();
        }
    }
}
