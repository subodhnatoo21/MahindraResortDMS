using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using KaireeSystemsNumberTextBox;
using System.IO;
using System.Xml;
using System.Configuration;
using System.ServiceModel.Configuration;

namespace MahindraResortDMS.UI.Classes
{


    class GlobalVaribles
    {
        public static string Login;
        public static DateTime LoginDateTime;
        public static int handover;
        public static int SelectedIndex;
        public static string mobileno;
        public static string recid;
        public static long? boxno { get; set; }
        public static int? fileno { get; set; }
    }

    public static class Global
    {

        public static long FolderNo { get; set; }
        public static long FormNo { get; set; }
        public static string CatronNo { get; set; }
        public static long DataEntryCartonNo { get; set; }
        public static long DataEntryFolderNo { get; set; }
        public static long DataEntryFormNo { get; set; }
        public static long FolderNoPostPaid { get; set; }
        public static long FormNoPostPaid { get; set; }
        public static long CatronNoPostPaid { get; set; }
        public static long PickupTime { get; set; }
        public static bool IsLogout { get; set; }

        public static string SuppotedRejectRemark { get; set; }
        public static DateTime? CafDate { get; set; }
        public static bool isCafDate { get; set; }

        public static string IP1 { get; set; }
        public static string IP2 { get; set; }
        public static string getIP { get; set; }
        public static long userSpecificRegionId { get; set; }
        public static string userSpecificRegionName { get; set; }

        public static long R_CatronNo { get; set; }
        public static long R_FolderNo { get; set; }
        public static long R_FormNo { get; set; }

        public static int ReceiptType { get; set; }

        public static List<ServiceRetrivedReceipt.STP_WarehouseRetrivalByMobileResult> objlstWhIdeaMainGlobal = new List<ServiceRetrivedReceipt.STP_WarehouseRetrivalByMobileResult>();

        private static string circleName;
        public static string CircleName
        {
            get { return circleName; }
            set { circleName = value; }
        }

        private static DateTime serverDate;
        public static DateTime ServerDate
        {
            get { return serverDate; }
            set { serverDate = value; }

        }

        private static Int64 userid;
        public static Int64 Userid
        {
            get { return userid; }
            set { userid = value; }
        }
        private static Int64 roleid;
        public static Int64 globalRoleid
        {
            get { return roleid; }
            set { roleid = value; }
        }
        public static void ClearForm(Control parentControl)
        {

            foreach (Control cnt in parentControl.Controls)
            {

                string type = cnt.GetType().Name;

                switch (type)
                {

                    case "TextBox":

                        ((TextBox)cnt).Text = string.Empty;

                        break;

                    case "NumberTextBox":

                        ((NumberTextBox)cnt).Text = string.Empty;

                        break;

                    case "ComboBox":
                        if (((ComboBox)cnt).Items.Count > 0)
                            ((ComboBox)cnt).SelectedIndex = 0;
                        else
                        {
                            ((ComboBox)cnt).Text = "";
                        }
                        break;

                    case "CheckBox":
                        ((CheckBox)cnt).Checked = false;
                        break;

                    case "CheckedListBox":
                        // ((CheckedListBox)cnt).SelectedItems.Clear();

                        foreach (int i in ((CheckedListBox)cnt).CheckedIndices)
                        {
                            ((CheckedListBox)cnt).SetItemCheckState(i, CheckState.Unchecked);
                        }

                        break;
                }

            }

        }

        public static void DisableForm(Control parentControl)
        {

            foreach (Control cnt in parentControl.Controls)
            {

                string type = cnt.GetType().Name;

                switch (type)
                {

                    case "TextBox":

                        ((TextBox)cnt).Enabled = false;

                        break;

                    case "ComboBox":

                        ((ComboBox)cnt).Enabled = false;

                        break;



                }

            }

        }

        public static void AlignRightForm(Control parentControl)
        {

            foreach (Control cnt in parentControl.Controls)
            {

                string type = cnt.GetType().Name;

                switch (type)
                {

                    case "TextBox":

                        ((TextBox)cnt).TextAlign = HorizontalAlignment.Right;

                        break;

                    //case "ComboBox":

                    // ((ComboBox)cnt).Enabled = false;

                    // break;

                    //case "DataGridView":

                    // ((DataGridView)cnt).Enabled = false;

                    // break;

                }

            }

        }

        public static string EncryptString(string strText, string key)
        {
            try
            {
                byte[] buffer = new MD5CryptoServiceProvider().ComputeHash(Encoding.ASCII.GetBytes(key));
                TripleDESCryptoServiceProvider provider = new TripleDESCryptoServiceProvider();
                provider.Key = buffer;
                provider.Mode = CipherMode.ECB;
                byte[] bytes = Encoding.ASCII.GetBytes(strText);
                string str = Convert.ToBase64String(provider.CreateEncryptor().TransformFinalBlock(bytes, 0, bytes.Length));
                provider = null;
                return str;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        // Using key for decryption
        public static string DecryptString(string strText, string key)
        {
            try
            {
                byte[] buffer = new MD5CryptoServiceProvider().ComputeHash(Encoding.ASCII.GetBytes(key));
                TripleDESCryptoServiceProvider provider = new TripleDESCryptoServiceProvider();
                provider.Key = buffer;
                provider.Mode = CipherMode.ECB;
                byte[] inputBuffer = Convert.FromBase64String(strText);
                return Encoding.ASCII.GetString(provider.CreateDecryptor().TransformFinalBlock(inputBuffer, 0, inputBuffer.Length));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public static bool IsValidEmailAddress(string EmailAddress)
        {    //[a-zA-Z0-9] replaced [a-zA-Z]
            Regex regEmail = new Regex(@"^[a-zA-Z0-9][\w\.-]*[a-zA-Z0-9]@[a-zA-Z0-9][\w\.-]*[a-zA-Z0-9]\.[a-zA-Z][a-zA-Z\.]*[a-zA-Z]$");
            if (regEmail.IsMatch(EmailAddress))
            {
                return true;
            }
            else
            {
                return false;

            }
        }

        public static int Set_Control(int Displaywidth, int ControlWidth)
        {
            int finalwidth, finalwidth1;
            finalwidth = ControlWidth - Displaywidth;
            finalwidth1 = finalwidth / 2;
            return finalwidth1;

        }


        internal static void EnableForm(Control parentControl)
        {


            foreach (Control cnt in parentControl.Controls)
            {

                string type = cnt.GetType().Name;

                switch (type)
                {

                    case "TextBox":

                        ((TextBox)cnt).Enabled = true;

                        break;

                    case "ComboBox":

                        ((ComboBox)cnt).Enabled = true;

                        break;



                }

            }

        }

        public static void UpdateAppConfig(string param)
        {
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

                if (!ReferenceEquals(null, adressAttribute))
                {
                    adressAttribute.Value = string.Format("http://{0}" + strValue[4].ToString() + "", param);
                }
            }
            doc.Save(path);

        }

        public enum CAFStatusColor
        {
            Green = 1,
            Blue = 2,
            Yellow = 3,
            White = 4,
            Red = 5,
            Orange=6,

        }

        public static T GetEnumValue<T>(int intValue) where T : struct, IConvertible
        {
            if (!typeof(T).IsEnum)
            {
                throw new Exception("T must be an Enumeration type.");
            }
            T val = ((T[])Enum.GetValues(typeof(T)))[0];

            foreach (T enumValue in (T[])Enum.GetValues(typeof(T)))
            {
                if (Convert.ToInt32(enumValue).Equals(intValue))
                {
                    val = enumValue;
                    break;
                }
            }
            return val;
        }

        public static Dictionary<CAFStatusColor, System.Drawing.Color> colors = new Dictionary<CAFStatusColor, System.Drawing.Color>()
        {
            {CAFStatusColor.Green,System.Drawing.Color.Green },
            {CAFStatusColor.Blue,System.Drawing.Color.Blue },
            {CAFStatusColor.Yellow,System.Drawing.Color.Yellow },
            {CAFStatusColor.White,System.Drawing.Color.White },
            {CAFStatusColor.Red,System.Drawing.Color.Red },
            {CAFStatusColor.Orange,System.Drawing.Color.Orange },
        };

        public static void SetBackColor(CAFStatusColor R, Control control)
        {
            control.BackColor = colors[R];
        }

        public static void SetForeColor(CAFStatusColor R, Control control)
        {
            control.ForeColor = colors[R];
        }

    }


}
