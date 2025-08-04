using KSPLDataManager.DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace KSPLDataManager.WebService
{
    /// <summary>
    /// Summary description for wsReceipt
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class wsManualReceipt : System.Web.Services.WebService
    {
        Dl_ManualReceipt dl = new Dl_ManualReceipt();

        [WebMethod]
        public DateTime GetServerDate()
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            return _DataContext.GetSystemDate();
        }

        [WebMethod]
        public List<STP_ManualReceipt_GetActiveCartonLisTOnUserIdResult> GetActiveCartonListOnUserID(int? UserID)
        {
            return dl.GetActiveCartonListOnUserID(UserID);
        }

        [WebMethod]
        public List<STP_ManualReceipt_GetMultipleDumpDetailsOnCafBarcodeResult> GetMultipleDumpDetailsOnCafBarcode(string CafBarcode)
        {
            return dl.GetMultipleDumpDetailsOnCafBarcode(CafBarcode);
        }

        [WebMethod]
        public List<STP_ManualReceipt_GetMultipleDumpDetailsOnMobileNoResult> GetMultipleDumpDetailsOnMobileNo(long MobileNo)
        {
            return dl.GetMultipleDumpDetailsOnMobileNo(MobileNo);
        }

        [WebMethod]
        public STP_ManaulReceipt_GetCartonResult GetCarton(int? UserID)
        {
            return dl.GetCarton(UserID);
        }

        [WebMethod]
        public STP_ManualReceipt_GetMaxActiveFolderFormNoOnCartonNoResult GetMaxActiveFolderFormNoOnCartonNo(long CartonNo, int? UserID)
        {
            return dl.GetMaxActiveFolderFormNoOnCartonNo(CartonNo, UserID);
        }

        [WebMethod]
        public int GetUserwiseDailyProductivityCount(int UserId)
        {
            return dl.GetUserwiseDailyProductivityCount(UserId);
        }

        [WebMethod]
        public bool InsertIntotblWarehouseReceipt(tblWarehouseManualReceipt objWH, out string _Message, out int? returnStatus)
        {
            return dl.InsertIntotblWarehouseReceipt(objWH, out _Message, out returnStatus);
        }

        //[WebMethod]
        //public STP_Receipt_GetDumpDetailsOnCafBarcodeResult GetDumpDetailsOnCafBarcode(string CafBarcode, int? UserID, out long? CartonNo, out long? FolderNo, out long? FormNo, out int? returnStatus, out string _Message)
        //{
        //    return dl.GetDumpDetailsOnCafBarcode(CafBarcode, UserID, out CartonNo, out FolderNo, out FormNo, out returnStatus, out _Message);
        //}
        //[WebMethod]
        //public List<STP_Receipt_GetDumpDetailsOnMobileNoResult> GetDumpDetailsOnMobileNo(long MobileNo, out string _Message)
        //{
        //    return dl.GetDumpDetailsOnMobileNo(MobileNo, out _Message);
        //}











    }
}
