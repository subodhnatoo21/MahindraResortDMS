using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Reflection;
using System.Xml;
using System.IO;
using System.Configuration;
using System.Data.SqlClient;
using MahindraResortDMS.UI.Classes;
using MahindraResortDMS.UI.Controls;
using MahindraResortDMS.UI.Style;
using MahindraResortDMS.UI.ServiceRetrivedReceipt;

namespace MahindraResortDMS.UI
{

    /// <summary>
    /// 
    /// </summary>
    public partial class FormMDI : Form
    {

        public static DateTime SQLServerDate;
        ServiceLoginWL.wsLoginWLSoapClient webclient = new ServiceLoginWL.wsLoginWLSoapClient();


        public bool flag = true;
        long SerialID = 0;
        public FormMDI()
        {

            InitializeComponent();
            Painter.Paint(this);
            toolStripStatusLoggedUser.Text = string.Empty;
            toolStripStatusServerDate.Text = string.Empty;
        }

        #region Local Variables
        /// <summary>
        /// Define Local Variables here
        /// </summary>
        /// 

        private ucLoginManager loginManager = null;
        private ucUserMaster ucUserMasterWL = null;
        private ucAgencyMaster ucAgencyMaster = null;
        private ucRoleMaster ucRoleMaster = null;
        private ucRoleManagement ucRoleManagement = null;
        private ucReceipt ucReceipt = null;
        private ucReceiptViewer ucReceiptViewer = null;
        private ucCartonConfiguration ucCartonConfiguration = null;
        private ucInward ucInward = null;
        private ucSegregation ucSegregation = null;
        private ucMissingReceipt ucMissingReceipt = null;
        private ucInwardReport ucInwardReport = null;
        private ucSegregationReport ucSegregationReport = null;
        private ucMissingReport ucMissingReport = null;
        private ucCartonReassignment ucCartonReassignment = null;
        private ucInwardBarcodePrinting ucInwardBarcodePrinting = null;
        private ucWarehouseReceiptReport ucWarehouseReceiptReport = null;
        private ucIncompleteCartonReport ucIncompleteCartonReport = null;
        private ucCompleteCartonReport ucCompleteCartonReport = null;
        private ucHourlyProductivityReceiptReport ucHourlyProductivityReceiptReport = null;
        private ucBoxPrint ucBoxPrint = null;
        private ucGenerateWarehouseRetrivedCarton ucGenerateWarehouseRetrivedCarton = null;
        private ucWareHouseRetrival ucWareHouseRetrival = null;
        private ucRetrivedReceipt ucRetrivedReceipt = null;
        private ucRetrievalReport ucRetrievalReport = null;
        private ucRetrievalReceiptPendingReport ucRetrievalReceiptPendingReport = null;
        private ucSetRetrievalFolder ucSetRetrievalFolder = null;
        private ucRetrivalUpload ucRetrivalUpload = null;
        private ucManualReceipt ucManualReceipt = null;
        private ucWarehouseManualReceiptReport ucWarehouseManualReceiptReport = null;

        public static bool IsAdmin = false;
        public static long LoginId { get; set; }
        public static long RoleID { get; set; }
        public static long RegionID { get; set; }
        public static string RegionName { get; set; }
        public static long Spoke_ID { get; set; }
        public static string SpokeName { get; set; }
        public static string CircleName { get; set; }
        public static string LoginName = string.Empty;

        string message = string.Empty;

        #endregion


        #region Additional Methods

        /// <summary>
        /// This Mehtod loads the login control at left penl of the MDI
        /// </summary>
        private void LoadLoginControl()
        {

            // Condition to check for the loginManager object, if does not exist then new object is created, else existing control active.
            if (loginManager != null && loginManager.IsDisposed == false)
            {
                loginManager.Show(); // Showing current object                
            }
            else
            {
                // Initializing user control loginManager object and placing it to left panel of split panel container
                loginManager = new ucLoginManager();
                loginManager.Parent = this.panelLeft;
                this.panelLeft.Controls.Add(this.loginManager);
                this.loginManager.Dock = System.Windows.Forms.DockStyle.Fill;
                this.loginManager.MinimumSize = new System.Drawing.Size(20, 20);
                this.loginManager.Name = "Login Manager";
                this.loginManager.Size = new System.Drawing.Size(577, 350);
                this.loginManager.TabIndex = 0;
                this.loginManager.AccessibleName = "login";
                this.loginManager.OnLogIn += new EventHandler(LogOn);
            }
        }

        /// <summary>
        /// This Event will occure on Login Button click
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void LogOn(object sender, EventArgs e)
        {
            backgroundWorker1.RunWorkerAsync();
        }

        private void LogInProcess()
        {

            try
            {

                if (InvokeRequired) // Line #1
                {
                    this.Invoke(new MethodInvoker(LogInProcess));
                    return;
                }

                // //Disable Login Button on click
                SetControlPropertyValue(loginManager.panelButtons, "Enabled", false);
                ServiceLoginWL.tblUser objtbluser = new ServiceLoginWL.tblUser();

                objtbluser.UserName = loginManager.LoginName;
                objtbluser.Password = loginManager.Password;

                // //Set message

                SetControlPropertyValue(loginManager.txtErrorMessage, "Text", "Please wait connecting to Database...");

                //Check Login credential and take tblUser data if success
                objtbluser = webclient.CheckLogin(objtbluser, out message);
                //Check whether the user is admin or normal user and give access accordingly
                tsslCurrentUser.Text = "";
                if (objtbluser != null)
                {
                    Global.Userid = objtbluser.UserID;
                    LoginId = objtbluser.UserID;
                    FormMDI.LoginName = objtbluser.FirstName + " " + objtbluser.LastName;
                    FormMDI.RoleID = Convert.ToInt64(objtbluser.RoleID);
                    Global.globalRoleid = Convert.ToInt64(objtbluser.RoleID);
                    Global.ServerDate = webclient.GetServerDate();
                    toolStripStatusLoggedUser.Text = "Logged User-" + FormMDI.LoginName;
                    toolStripStatusServerDate.Text = "Server Date-" + webclient.GetServerDate().ToString("dd-MMM-yyyy");
                    ManageMDIsLeftPanel();


                    Global.ServerDate = webclient.GetServerDate();

                    SetControlPropertyValue(loginManager.txtErrorMessage, "Text", "");
                    SetControlPropertyValue(menuStrip1, "Enabled", true);

                }
                else
                {
                    SetControlPropertyValue(loginManager.panelButtons, "Enabled", true);
                    SetControlPropertyValue(loginManager.txtErrorMessage, "Text", message);
                    SetControlPropertyValue(menuStrip1, "Enabled", false);

                }

                //Store SQL Server Date and Display SQL Server Date on MDI
                SQLServerDate = webclient.GetServerDate();
                tsslServerDate.Text = SQLServerDate.ToString("dd/MMM/yyyy");
                tsslCurrentUser.Text += "     Welcome -  " + FormMDI.LoginName;// +"  Region Name -" + Convert.ToString(objtbluser.tblRegionMaster.RegionName);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }

        /// <summary>
        /// This function will dispose the Login Control 
        /// </summary>
        private void ManageMDIsLeftPanel()
        {

            SetControlPropertyValue(loginManager, "Visible", false);
            SetControlPropertyValue(splitContainer1, "SplitterDistance", 0);
            SetControlPropertyValue(splitContainer1, "SplitterWidth", 1);
            SetControlPropertyValue(splitContainer1, "Panel1Collapsed", true);

        }

        #endregion

        /// <summary>
        /// Form Load event is called here
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FormMDI_Load(object sender, EventArgs e)
        {
            Global.IsLogout = false;
            AppSettingsReader reader = new AppSettingsReader();
            //string Serverurl = reader.GetValue("IP2", Type.GetType("System.String")).ToString();

            Global.IP1 = reader.GetValue("IP1", Type.GetType("System.String")).ToString();
            Global.IP2 = reader.GetValue("IP2", Type.GetType("System.String")).ToString();
            //  Global.PickupTime = webclient.GetConfigurationPickupTime();

            ///here to get the configuration file name of the application
            FileInfo fi = new FileInfo(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);
            var doc = new XmlDocument();
            string path = Application.StartupPath + "/" + fi.Name.ToString();
            doc.Load(path);
            XmlNodeList endpoints = doc.GetElementsByTagName("endpoint");
            char ch = '/';

            foreach (XmlNode item in endpoints)
            {
                var adressAttribute = item.Attributes["address"];
                string[] strValue = adressAttribute.Value.ToString().Split(ch);
                Global.getIP = strValue[2].ToString() + "/" + strValue[3].ToString() + "/" + strValue[4].ToString() + "/";
                break;


            }
            LoadLoginControl();

            string str_link = string.Empty;

            if (Global.getIP.ToUpper() == Global.IP1.ToUpper())
            {
                str_link += " IP1";

            }
            else if (Global.getIP == Global.IP2)
            {
                str_link += " IP2";
            }
            DateTime SrDate = Global.ServerDate = webclient.GetServerDate();

            // End code


        }

        public void ControlAuthorization()
        {
            if (InvokeRequired) // Line #1
            {
                this.Invoke(new MethodInvoker(ControlAuthorization));
                return;
            }

            ServiceRoleManag.wsRoleManagementSoapClient wsAccessRights = new ServiceRoleManag.wsRoleManagementSoapClient();
            List<ServiceRoleManag.STP_CheckControlPermissionResult> controls = new List<ServiceRoleManag.STP_CheckControlPermissionResult>();
            List<ServiceRoleManag.tblMainMenuMaster> allMeinMenu = wsAccessRights.getAllMainMenu();

            long RoleID = FormMDI.RoleID;
            controls = wsAccessRights.GetControlPermission(RoleID).ToList();

            List<ToolStripMenuItem> myItems = GetItems(this.menuStrip1);
            foreach (ServiceRoleManag.STP_CheckControlPermissionResult control in controls)
            {
                Console.WriteLine(control.ControlName);
                foreach (var item in myItems)
                {
                    if (item.Name == control.ControlName)
                    {
                        if (control.Active == true)
                        {
                            //if control access to particular role is active the make it true and break 
                            item.Visible = true;
                            break;
                        }
                        else
                        {
                            item.Visible = false;
                            break;
                        }
                    }
                }
            }

            if (RoleID != 8)    //Do not perform This for Super Admin.
            {
                foreach (ServiceRoleManag.tblMainMenuMaster menu in allMeinMenu)
                {
                    ServiceRoleManag.STP_CheckControlPermissionResult menuID = (from c in controls
                                                                                where c.Active == true && c.MainMenuID == menu.MenuID
                                                                                select c).FirstOrDefault();
                    if (menuID == null)
                    {

                        foreach (var item in myItems)
                        {
                            if (item.Name == menu.ControlName)
                            {
                                item.Visible = false;
                                break;
                            }
                        }
                    }
                }
            }
            menuStrip1.Visible = true;
            menuStrip1.Enabled = true;
        }

        public static List<ToolStripMenuItem> GetItems(MenuStrip menuStrip)
        {
            List<ToolStripMenuItem> myItems = new List<ToolStripMenuItem>();
            foreach (ToolStripMenuItem i in menuStrip.Items)
            {
                GetMenuItems(i, myItems);
            }
            return myItems;
        }

        private static void GetMenuItems(ToolStripMenuItem item, List<ToolStripMenuItem> items)
        {
            items.Add(item);
            foreach (ToolStripItem i in item.DropDownItems)
            {
                if (i is ToolStripMenuItem)
                {
                    GetMenuItems((ToolStripMenuItem)i, items);
                }
            }
        }


        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            LogInProcess();
            if (RoleID > 0)
            {
                // ControlAuthorization();
            }
        }


        //Step 3 - Write Delegate
        delegate void SetControlValueCallback(Control oControl, string propName, object propValue);

        //Step 4 - For Accessing Control Method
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

        private void FormMDI_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (Global.IsLogout == false)
            {
                if (MessageBox.Show("Are you sure to exit the system?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question).Equals(DialogResult.No))
                {
                    e.Cancel = true;
                }
                //else
                //{
                //    if (Global.FolderNo != 0)
                //    {
                //        //ServiceAcceptReceipt.wsAcceptReceiptSoapClient wsReceiptClient = new ServiceAcceptReceipt.wsAcceptReceiptSoapClient();
                //        //ServiceAcceptReceipt.tblReceiptBox objtbl = new ServiceAcceptReceipt.tblReceiptBox();
                //        //objtbl.Active = 1;
                //        //objtbl.FolderNo = Global.FolderNo;
                //        //objtbl.CartonNo = Global.CatronNo;
                //        //objtbl.Status = "Receipt";
                //        //if (wsReceiptClient.UpdateFolderNORecord(objtbl))
                //        //{ }
                //    }
                //}
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void userMasterWLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoaducUserMasterWL();
        }

        private void LoaducUserMasterWL()
        {
            ucUserMasterWL = new ucUserMaster();
            ucUserMasterWL.Parent = this.panelContaint;
            this.panelLeft.Visible = false;
            this.panelContaint.Controls.Clear();
            this.panelContaint.Controls.Add(this.ucUserMasterWL);
            this.ucUserMasterWL.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucUserMasterWL.MinimumSize = new System.Drawing.Size(20, 20);
            this.ucUserMasterWL.Name = "ucUserMasterWL";
            this.ucUserMasterWL.Size = new System.Drawing.Size(577, 350);
            this.ucUserMasterWL.TabIndex = 0;
            this.ucUserMasterWL.AccessibleName = "ucUserMasterWL";
        }

        private void roleMasterWLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadRoleMasterWL();
        }

        private void LoadRoleMasterWL()
        {
            ucRoleMaster = new ucRoleMaster();
            ucRoleMaster.Parent = this.panelContaint;
            this.panelLeft.Visible = false;
            this.panelContaint.Controls.Clear();
            this.panelContaint.Controls.Add(this.ucRoleMaster);
            this.ucRoleMaster.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucRoleMaster.MinimumSize = new System.Drawing.Size(20, 20);
            this.ucRoleMaster.Name = "ucRoleMaster";
            this.ucRoleMaster.Size = new System.Drawing.Size(577, 350);
            this.ucRoleMaster.TabIndex = 0;
            this.ucRoleMaster.AccessibleName = "ucRoleMaster";
        }

        private void roleManagementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoaducRoleManagement();
        }

        private void LoaducRoleManagement()
        {
            ucRoleManagement = new ucRoleManagement();
            ucRoleManagement.Parent = this.panelContaint;
            this.panelLeft.Visible = false;
            this.panelContaint.Controls.Clear();
            this.panelContaint.Controls.Add(this.ucRoleManagement);
            this.ucRoleManagement.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucRoleManagement.MinimumSize = new System.Drawing.Size(20, 20);
            this.ucRoleManagement.Name = "ucRoleManagement";
            this.ucRoleManagement.Size = new System.Drawing.Size(577, 350);
            this.ucRoleManagement.TabIndex = 0;
            this.ucRoleManagement.AccessibleName = "ucRoleManagement";
            setUserControlToolStripName(this.ucRoleManagement, SerialID);

        }

        private void setUserControlToolStripName(UserControl controlName, long SerialID)
        {
            foreach (Control myChild in controlName.Controls)
            {
                if (myChild is ToolStrip)
                {
                    ToolStrip ts = (ToolStrip)myChild;
                    foreach (var name in ts.Items)
                    {
                        if (name is ToolStripLabel)
                        {
                            ((ToolStripLabel)name).Text = (name + " - " + SerialID).ToString();
                            return;
                        }
                    }
                }
                else if (myChild is Panel)
                {
                    foreach (Control temp in myChild.Controls.Find("tsToolBox", true))
                    {
                        if (temp is ToolStrip)
                        {
                            ToolStrip ts = (ToolStrip)temp;
                            foreach (var name in ts.Items)
                            {
                                if (name is ToolStripLabel)
                                {
                                    ((ToolStripLabel)name).Text = (name + " - " + SerialID).ToString();
                                    return;
                                }
                            }
                        }
                    }
                }

            }
        }

        private void cartonConfigurationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoaducCartonConfiguration();
        }
        private void LoaducCartonConfiguration()
        {
            ucCartonConfiguration = new ucCartonConfiguration();
            ucCartonConfiguration.Parent = this.panelContaint;
            this.panelLeft.Visible = false;
            this.panelContaint.Controls.Clear();
            this.panelContaint.Controls.Add(this.ucCartonConfiguration);
            this.ucCartonConfiguration.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucCartonConfiguration.MinimumSize = new System.Drawing.Size(20, 20);
            this.ucCartonConfiguration.Name = "ucCartonConfiguration";
            this.ucCartonConfiguration.Size = new System.Drawing.Size(577, 350);
            this.ucCartonConfiguration.TabIndex = 0;
            this.ucCartonConfiguration.AccessibleName = "ucCartonConfiguration";
            // setUserControlToolStripName(this.ucSummaryReport, SerialID);

        }

        private void warehouseReceiptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoaducReceipt();
        }
        private void LoaducReceipt()
        {
            ucReceipt = new ucReceipt();
            ucReceipt.Parent = this.panelContaint;
            this.panelLeft.Visible = false;
            this.panelContaint.Controls.Clear();
            this.panelContaint.Controls.Add(this.ucReceipt);
            this.ucReceipt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucReceipt.MinimumSize = new System.Drawing.Size(20, 20);
            this.ucReceipt.Name = "ucReceipt";
            this.ucReceipt.Size = new System.Drawing.Size(577, 350);
            this.ucReceipt.TabIndex = 0;
            this.ucReceipt.AccessibleName = "ucReceipt";
            // setUserControlToolStripName(this.ucSummaryReport, SerialID);

        }

        private void warehouseReceiptViewerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoaducReceiptViewer();
        }

        private void LoaducReceiptViewer()
        {
            ucReceiptViewer = new ucReceiptViewer();
            ucReceiptViewer.Parent = this.panelContaint;
            this.panelLeft.Visible = false;
            this.panelContaint.Controls.Clear();
            this.panelContaint.Controls.Add(this.ucReceiptViewer);
            this.ucReceiptViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucReceiptViewer.MinimumSize = new System.Drawing.Size(20, 20);
            this.ucReceiptViewer.Name = "ucReceiptViewer";
            this.ucReceiptViewer.Size = new System.Drawing.Size(577, 350);
            this.ucReceiptViewer.TabIndex = 0;
            this.ucReceiptViewer.AccessibleName = "ucReceiptViewer";
            // setUserControlToolStripName(this.ucSummaryReport, SerialID);

        }

        private void inwardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoaducInward();
        }

        private void LoaducInward()
        {
            ucInward = new ucInward();
            ucInward.Parent = this.panelContaint;
            this.panelLeft.Visible = false;
            this.panelContaint.Controls.Clear();
            this.panelContaint.Controls.Add(this.ucInward);
            this.ucInward.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucInward.MinimumSize = new System.Drawing.Size(20, 20);
            this.ucInward.Name = "ucInward";
            this.ucInward.Size = new System.Drawing.Size(577, 350);
            this.ucInward.TabIndex = 0;
            this.ucInward.AccessibleName = "ucInward";
            // setUserControlToolStripName(this.ucSummaryReport, SerialID);

        }

        private void segregationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoaducSegregation();
        }

        private void LoaducSegregation()
        {
            ucSegregation = new ucSegregation();
            ucSegregation.Parent = this.panelContaint;
            this.panelLeft.Visible = false;
            this.panelContaint.Controls.Clear();
            this.panelContaint.Controls.Add(this.ucSegregation);
            this.ucSegregation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucSegregation.MinimumSize = new System.Drawing.Size(20, 20);
            this.ucSegregation.Name = "ucSegregation";
            this.ucSegregation.Size = new System.Drawing.Size(577, 350);
            this.ucSegregation.TabIndex = 0;
            this.ucSegregation.AccessibleName = "ucSegregation";
            // setUserControlToolStripName(this.ucSummaryReport, SerialID);

        }

        private void missingReceiptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoaducMissingReceipt();
        }

        private void LoaducMissingReceipt()
        {
            ucMissingReceipt = new ucMissingReceipt();
            ucMissingReceipt.Parent = this.panelContaint;
            this.panelLeft.Visible = false;
            this.panelContaint.Controls.Clear();
            this.panelContaint.Controls.Add(this.ucMissingReceipt);
            this.ucMissingReceipt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucMissingReceipt.MinimumSize = new System.Drawing.Size(20, 20);
            this.ucMissingReceipt.Name = "ucMissingReceipt";
            this.ucMissingReceipt.Size = new System.Drawing.Size(577, 350);
            this.ucMissingReceipt.TabIndex = 0;
            this.ucMissingReceipt.AccessibleName = "ucMissingReceipt";
            // setUserControlToolStripName(this.ucSummaryReport, SerialID);

        }

        private void inwardReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoaducInwardReport();
        }

        private void LoaducInwardReport()
        {
            ucInwardReport = new ucInwardReport();
            ucInwardReport.Parent = this.panelContaint;
            this.panelLeft.Visible = false;
            this.panelContaint.Controls.Clear();
            this.panelContaint.Controls.Add(this.ucInwardReport);
            this.ucInwardReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucInwardReport.MinimumSize = new System.Drawing.Size(20, 20);
            this.ucInwardReport.Name = "ucInwardReport";
            this.ucInwardReport.Size = new System.Drawing.Size(577, 350);
            this.ucInwardReport.TabIndex = 0;
            this.ucInwardReport.AccessibleName = "ucInwardReport";
            // setUserControlToolStripName(this.ucSummaryReport, SerialID);

        }

        private void segregationReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoaducSegregationReport();
        }

        private void LoaducSegregationReport()
        {
            ucSegregationReport = new ucSegregationReport();
            ucSegregationReport.Parent = this.panelContaint;
            this.panelLeft.Visible = false;
            this.panelContaint.Controls.Clear();
            this.panelContaint.Controls.Add(this.ucSegregationReport);
            this.ucSegregationReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucSegregationReport.MinimumSize = new System.Drawing.Size(20, 20);
            this.ucSegregationReport.Name = "ucSegregationReport";
            this.ucSegregationReport.Size = new System.Drawing.Size(577, 350);
            this.ucSegregationReport.TabIndex = 0;
            this.ucSegregationReport.AccessibleName = "ucSegregationReport";
            // setUserControlToolStripName(this.ucSummaryReport, SerialID);

        }

        private void missingReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoaducMissingReport();
        }

        private void LoaducMissingReport()
        {
            ucMissingReport = new ucMissingReport();
            ucMissingReport.Parent = this.panelContaint;
            this.panelLeft.Visible = false;
            this.panelContaint.Controls.Clear();
            this.panelContaint.Controls.Add(this.ucMissingReport);
            this.ucMissingReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucMissingReport.MinimumSize = new System.Drawing.Size(20, 20);
            this.ucMissingReport.Name = "ucMissingReport";
            this.ucMissingReport.Size = new System.Drawing.Size(577, 350);
            this.ucMissingReport.TabIndex = 0;
            this.ucMissingReport.AccessibleName = "ucMissingReport";
            // setUserControlToolStripName(this.ucSummaryReport, SerialID);

        }

        private void cartonReassignmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoaducCartonReassignment();
        }

        private void LoaducCartonReassignment()
        {
            ucCartonReassignment = new ucCartonReassignment();
            ucCartonReassignment.Parent = this.panelContaint;
            this.panelLeft.Visible = false;
            this.panelContaint.Controls.Clear();
            this.panelContaint.Controls.Add(this.ucCartonReassignment);
            this.ucCartonReassignment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucCartonReassignment.MinimumSize = new System.Drawing.Size(20, 20);
            this.ucCartonReassignment.Name = "ucCartonReassignment";
            this.ucCartonReassignment.Size = new System.Drawing.Size(577, 350);
            this.ucCartonReassignment.TabIndex = 0;
            this.ucCartonReassignment.AccessibleName = "ucCartonReassignment";
            // setUserControlToolStripName(this.ucSummaryReport, SerialID);

        }

        private void inwardBarcodePrintingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoaducInwardBarcodePrinting();
        }

        private void LoaducInwardBarcodePrinting()
        {
            ucInwardBarcodePrinting = new ucInwardBarcodePrinting();
            ucInwardBarcodePrinting.Parent = this.panelContaint;
            this.panelLeft.Visible = false;
            this.panelContaint.Controls.Clear();
            this.panelContaint.Controls.Add(this.ucInwardBarcodePrinting);
            this.ucInwardBarcodePrinting.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucInwardBarcodePrinting.MinimumSize = new System.Drawing.Size(20, 20);
            this.ucInwardBarcodePrinting.Name = "ucInwardBarcodePrinting";
            this.ucInwardBarcodePrinting.Size = new System.Drawing.Size(577, 350);
            this.ucInwardBarcodePrinting.TabIndex = 0;
            this.ucInwardBarcodePrinting.AccessibleName = "ucInwardBarcodePrinting";
            // setUserControlToolStripName(this.ucSummaryReport, SerialID);

        }

        private void warehouseReceiptReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoaducWarehouseReceiptReport();
        }

        private void LoaducWarehouseReceiptReport()
        {
            ucWarehouseReceiptReport = new ucWarehouseReceiptReport();
            ucWarehouseReceiptReport.Parent = this.panelContaint;
            this.panelLeft.Visible = false;
            this.panelContaint.Controls.Clear();
            this.panelContaint.Controls.Add(this.ucWarehouseReceiptReport);
            this.ucWarehouseReceiptReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucWarehouseReceiptReport.MinimumSize = new System.Drawing.Size(20, 20);
            this.ucWarehouseReceiptReport.Name = "ucWarehouseReceiptReport";
            this.ucWarehouseReceiptReport.Size = new System.Drawing.Size(577, 350);
            this.ucWarehouseReceiptReport.TabIndex = 0;
            this.ucWarehouseReceiptReport.AccessibleName = "ucWarehouseReceiptReport";
            // setUserControlToolStripName(this.ucSummaryReport, SerialID);

        }

        private void incompleteCartonReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoaducIncompleteCartonReport();
        }

        private void LoaducIncompleteCartonReport()
        {
            ucIncompleteCartonReport = new ucIncompleteCartonReport();
            ucIncompleteCartonReport.Parent = this.panelContaint;
            this.panelLeft.Visible = false;
            this.panelContaint.Controls.Clear();
            this.panelContaint.Controls.Add(this.ucIncompleteCartonReport);
            this.ucIncompleteCartonReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucIncompleteCartonReport.MinimumSize = new System.Drawing.Size(20, 20);
            this.ucIncompleteCartonReport.Name = "ucIncompleteCartonReport";
            this.ucIncompleteCartonReport.Size = new System.Drawing.Size(577, 350);
            this.ucIncompleteCartonReport.TabIndex = 0;
            this.ucIncompleteCartonReport.AccessibleName = "ucIncompleteCartonReport";
            // setUserControlToolStripName(this.ucSummaryReport, SerialID);

        }

        private void completeCartonReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoaducCompleteCartonReport();
        }

        private void LoaducCompleteCartonReport()
        {
            ucCompleteCartonReport = new ucCompleteCartonReport();
            ucCompleteCartonReport.Parent = this.panelContaint;
            this.panelLeft.Visible = false;
            this.panelContaint.Controls.Clear();
            this.panelContaint.Controls.Add(this.ucCompleteCartonReport);
            this.ucCompleteCartonReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucCompleteCartonReport.MinimumSize = new System.Drawing.Size(20, 20);
            this.ucCompleteCartonReport.Name = "ucCompleteCartonReport";
            this.ucCompleteCartonReport.Size = new System.Drawing.Size(577, 350);
            this.ucCompleteCartonReport.TabIndex = 0;
            this.ucCompleteCartonReport.AccessibleName = "ucCompleteCartonReport";
            // setUserControlToolStripName(this.ucSummaryReport, SerialID);

        }

        private void hourlyWarehouseReceiptProductivityReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoaducHourlyProductivityReceiptReport();
        }

        private void LoaducHourlyProductivityReceiptReport()
        {
            ucHourlyProductivityReceiptReport = new ucHourlyProductivityReceiptReport();
            ucHourlyProductivityReceiptReport.Parent = this.panelContaint;
            this.panelLeft.Visible = false;
            this.panelContaint.Controls.Clear();
            this.panelContaint.Controls.Add(this.ucHourlyProductivityReceiptReport);
            this.ucHourlyProductivityReceiptReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucHourlyProductivityReceiptReport.MinimumSize = new System.Drawing.Size(20, 20);
            this.ucHourlyProductivityReceiptReport.Name = "ucHourlyProductivityReceiptReport";
            this.ucHourlyProductivityReceiptReport.Size = new System.Drawing.Size(577, 350);
            this.ucHourlyProductivityReceiptReport.TabIndex = 0;
            this.ucHourlyProductivityReceiptReport.AccessibleName = "ucHourlyProductivityReceiptReport";
            // setUserControlToolStripName(this.ucSummaryReport, SerialID);

        }

        private void boxPrintToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoaducBoxPrint();
        }

        private void LoaducBoxPrint()
        {
            ucBoxPrint = new ucBoxPrint();
            ucBoxPrint.Parent = this.panelContaint;
            this.panelLeft.Visible = false;
            this.panelContaint.Controls.Clear();
            this.panelContaint.Controls.Add(this.ucBoxPrint);
            this.ucBoxPrint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucBoxPrint.MinimumSize = new System.Drawing.Size(20, 20);
            this.ucBoxPrint.Name = "ucBoxPrint";
            this.ucBoxPrint.Size = new System.Drawing.Size(577, 350);
            this.ucBoxPrint.TabIndex = 0;
            this.ucBoxPrint.AccessibleName = "ucBoxPrint";
            // setUserControlToolStripName(this.ucSummaryReport, SerialID);
        }

        private void retrievalCartonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoaducGenerateWarehouseRetrivedCarton();
        }

        private void LoaducGenerateWarehouseRetrivedCarton()
        {
            ucGenerateWarehouseRetrivedCarton = new ucGenerateWarehouseRetrivedCarton();
            ucGenerateWarehouseRetrivedCarton.Parent = this.panelContaint;
            this.panelLeft.Visible = false;
            this.panelContaint.Controls.Clear();
            this.panelContaint.Controls.Add(this.ucGenerateWarehouseRetrivedCarton);
            this.ucGenerateWarehouseRetrivedCarton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucGenerateWarehouseRetrivedCarton.MinimumSize = new System.Drawing.Size(20, 20);
            this.ucGenerateWarehouseRetrivedCarton.Name = "ucGenerateWarehouseRetrivedCarton";
            this.ucGenerateWarehouseRetrivedCarton.Size = new System.Drawing.Size(577, 350);
            this.ucGenerateWarehouseRetrivedCarton.TabIndex = 0;
            this.ucGenerateWarehouseRetrivedCarton.AccessibleName = "ucGenerateWarehouseRetrivedCarton";
        }

        private void retrievalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoaducWareHouseRetrival();
        }

        private void LoaducWareHouseRetrival()
        {
            ucWareHouseRetrival = new ucWareHouseRetrival();
            ucWareHouseRetrival.Parent = this.panelContaint;
            this.panelLeft.Visible = false;
            this.panelContaint.Controls.Clear();
            this.panelContaint.Controls.Add(this.ucWareHouseRetrival);
            this.ucWareHouseRetrival.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucWareHouseRetrival.MinimumSize = new System.Drawing.Size(20, 20);
            this.ucWareHouseRetrival.Name = "ucWareHouseRetrival";
            this.ucWareHouseRetrival.Size = new System.Drawing.Size(577, 350);
            this.ucWareHouseRetrival.TabIndex = 0;
            this.ucWareHouseRetrival.AccessibleName = "ucWareHouseRetrival";
        }

        public void retrievalReceiptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ServiceRetrivedReceipt.wsRetrivedReceiptSoapClient wsRetrivedReceipt = new ServiceRetrivedReceipt.wsRetrivedReceiptSoapClient();
            List<V_RetrivedBox> lstRetrivedBox = new List<V_RetrivedBox>();
            lstRetrivedBox = wsRetrivedReceipt.GetAllopenBox().ToList();
            frmRetrivedGenerateBox gen = new frmRetrivedGenerateBox(lstRetrivedBox);
            gen.ShowDialog();
            if (gen.DialogResult == DialogResult.Cancel)
            { }
            else
            {
                LoadRetrivalReceiptControl();
            }
        }

        private void LoadRetrivalReceiptControl()
        {
            ucRetrivedReceipt = new ucRetrivedReceipt();
            ucRetrivedReceipt.Parent = this.panelContaint;
            this.panelLeft.Visible = false;
            this.panelContaint.Controls.Clear();
            this.panelContaint.Controls.Add(this.ucRetrivedReceipt);
            this.ucRetrivedReceipt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucRetrivedReceipt.MinimumSize = new System.Drawing.Size(20, 20);
            this.ucRetrivedReceipt.Name = "ucRetrivedReceipt";
            this.ucRetrivedReceipt.Size = new System.Drawing.Size(577, 350);
            this.ucRetrivedReceipt.TabIndex = 0;
            this.ucRetrivedReceipt.AccessibleName = "ucRetrivedReceipt";
        }

        private void retrievalReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadRetrivalReport();
        }


        private void LoadRetrivalReport()
        {
            ucRetrievalReport = new ucRetrievalReport();
            ucRetrievalReport.Parent = this.panelContaint;
            this.panelLeft.Visible = false;
            this.panelContaint.Controls.Clear();
            this.panelContaint.Controls.Add(this.ucRetrievalReport);
            this.ucRetrievalReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucRetrievalReport.MinimumSize = new System.Drawing.Size(20, 20);
            this.ucRetrievalReport.Name = "ucRetrievalReport";
            this.ucRetrievalReport.Size = new System.Drawing.Size(577, 350);
            this.ucRetrievalReport.TabIndex = 0;
            this.ucRetrievalReport.AccessibleName = "ucRetrievalReport";
        }

        private void retrievalReceiptPendingReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadRetrivalReceiptPendingReport();
        }

        private void LoadRetrivalReceiptPendingReport()
        {
            ucRetrievalReceiptPendingReport = new ucRetrievalReceiptPendingReport();
            ucRetrievalReceiptPendingReport.Parent = this.panelContaint;
            this.panelLeft.Visible = false;
            this.panelContaint.Controls.Clear();
            this.panelContaint.Controls.Add(this.ucRetrievalReceiptPendingReport);
            this.ucRetrievalReceiptPendingReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucRetrievalReceiptPendingReport.MinimumSize = new System.Drawing.Size(20, 20);
            this.ucRetrievalReceiptPendingReport.Name = "ucRetrievalReceiptPendingReport";
            this.ucRetrievalReceiptPendingReport.Size = new System.Drawing.Size(577, 350);
            this.ucRetrievalReceiptPendingReport.TabIndex = 0;
            this.ucRetrievalReceiptPendingReport.AccessibleName = "ucRetrievalReceiptPendingReport";
        }

        private void setRetrievalFolderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadSetRetrievalFolder();
        }

        private void LoadSetRetrievalFolder()
        {
            ucSetRetrievalFolder = new ucSetRetrievalFolder();
            ucSetRetrievalFolder.Parent = this.panelContaint;
            this.panelLeft.Visible = false;
            this.panelContaint.Controls.Clear();
            this.panelContaint.Controls.Add(this.ucSetRetrievalFolder);
            this.ucSetRetrievalFolder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucSetRetrievalFolder.MinimumSize = new System.Drawing.Size(20, 20);
            this.ucSetRetrievalFolder.Name = "ucSetRetrievalFolder";
            this.ucSetRetrievalFolder.Size = new System.Drawing.Size(577, 350);
            this.ucSetRetrievalFolder.TabIndex = 0;
            this.ucSetRetrievalFolder.AccessibleName = "ucSetRetrievalFolder";
        }

        private void retrievalUploadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadRetrievalUpload();
        }

        private void LoadRetrievalUpload()
        {
            ucRetrivalUpload = new ucRetrivalUpload();
            ucRetrivalUpload.Parent = this.panelContaint;
            this.panelLeft.Visible = false;
            this.panelContaint.Controls.Clear();
            this.panelContaint.Controls.Add(this.ucRetrivalUpload);
            this.ucRetrivalUpload.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucRetrivalUpload.MinimumSize = new System.Drawing.Size(20, 20);
            this.ucRetrivalUpload.Name = "ucRetrivalUpload";
            this.ucRetrivalUpload.Size = new System.Drawing.Size(577, 350);
            this.ucRetrivalUpload.TabIndex = 0;
            this.ucRetrivalUpload.AccessibleName = "ucRetrivalUpload";
        }

        private void manualReceiptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ucManualReceipt = new ucManualReceipt();
            ucManualReceipt.Parent = this.panelContaint;
            this.panelLeft.Visible = false;
            this.panelContaint.Controls.Clear();
            this.panelContaint.Controls.Add(this.ucManualReceipt);
            this.ucManualReceipt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucManualReceipt.MinimumSize = new System.Drawing.Size(20, 20);
            this.ucManualReceipt.Name = "ucManualReceipt";
            this.ucManualReceipt.Size = new System.Drawing.Size(577, 350);
            this.ucManualReceipt.TabIndex = 0;
            this.ucManualReceipt.AccessibleName = "ucManualReceipt";
        }

        private void warehouseManualReceiptReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ucWarehouseManualReceiptReport = new ucWarehouseManualReceiptReport();
            ucWarehouseManualReceiptReport.Parent = this.panelContaint;
            this.panelLeft.Visible = false;
            this.panelContaint.Controls.Clear();
            this.panelContaint.Controls.Add(this.ucWarehouseManualReceiptReport);
            this.ucWarehouseManualReceiptReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucWarehouseManualReceiptReport.MinimumSize = new System.Drawing.Size(20, 20);
            this.ucWarehouseManualReceiptReport.Name = "ucWarehouseManualReceiptReport";
            this.ucWarehouseManualReceiptReport.Size = new System.Drawing.Size(577, 350);
            this.ucWarehouseManualReceiptReport.TabIndex = 0;
            this.ucWarehouseManualReceiptReport.AccessibleName = "ucWarehouseManualReceiptReport";
        }
    }
}
