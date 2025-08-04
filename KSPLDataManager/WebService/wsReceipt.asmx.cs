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
    public class wsReceipt : System.Web.Services.WebService
    {
        Dl_Receipt dl = new Dl_Receipt();

        [WebMethod]
        public DateTime GetServerDate()
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            return _DataContext.GetSystemDate();
        }

        //Idea MP Churn

        [WebMethod]
        public List<tblAgencyMaster> GetAllAgencies()
        {
            return dl.GetAllAgencies();
        }
        [WebMethod]
        public STP_Receipt_GetDumpDetailsOnCafBarcodeResult GetDumpDetailsOnCafBarcode(string CafBarcode, int? UserID, out long? CartonNo, out long? FolderNo, out long? FormNo, out int? returnStatus, out string _Message)
        {
            return dl.GetDumpDetailsOnCafBarcode(CafBarcode, UserID, out CartonNo, out FolderNo, out FormNo, out returnStatus, out _Message);
        }
        [WebMethod]
        public List<STP_Receipt_GetDumpDetailsOnMobileNoResult> GetDumpDetailsOnMobileNo(long MobileNo, out string _Message)
        {
            return dl.GetDumpDetailsOnMobileNo(MobileNo, out _Message);
        }

        [WebMethod]
        public bool InsertIntotblWarehouseReceipt(int agencyId, int cafStatusId, long mobileNo, string cafBarcode, string customerName, int userId, long churnDumpId, long CartonNo, string CAFBarcodeEntryStatus, int Status, string RejectReasons, out string _Message, out int? returnStatus)
        {
            return dl.InsertIntotblWarehouseReceipt(agencyId, cafStatusId, mobileNo, cafBarcode, customerName, userId, churnDumpId, CartonNo, CAFBarcodeEntryStatus, Status, RejectReasons, out _Message, out returnStatus);
        }

        [WebMethod]
        public STP_Receipt_GetWarehouseCartonResult GetWarehouseCartonDetails(string CafBarcode, long MobileNo, int? UserID)
        {
            return dl.GetWarehouseCarton(CafBarcode, MobileNo, UserID);
        }

        [WebMethod]
        public List<STP_Receipt_GetActiveCartonLisTOnUserIdResult> GetActiveWarehouseCartonListOnUserID(string CafBarcode, int? UserID, int? CAFStatusID)
        {
            return dl.GetActiveWarehouseCartonListOnUserID(CafBarcode, UserID, CAFStatusID);
        }

        [WebMethod]
        public STP_Receipt_GetMaxActiveFolderFormNoOnCartonNoResult GetMaxActiveFolderFormNoOnCartonNo(long CartonNo, int? UserID, int? CAFStatusID)
        {
            return dl.GetMaxActiveFolderFormNoOnCartonNo(CartonNo, UserID, CAFStatusID);
        }

        [WebMethod]
        public int GetUserwiseDailyProductivityCount(int UserId)
        {
            return dl.GetUserwiseDailyProductivityCount(UserId);
        }

        [WebMethod]
        public List<STP_Receipt_GetMultipleDumpDetailsOnCafBarcodeResult> GetMultipleDumpDetailsOnCafBarcode(string CafBarcode, int? UserID, out long? CartonNo, out long? FolderNo, out long? FormNo, out int? returnStatus, out string _Message)
        {
            return dl.GetMultipleDumpDetailsOnCafBarcode(CafBarcode, UserID, out CartonNo, out FolderNo, out FormNo, out returnStatus, out _Message);
        }

        [WebMethod]
        public List<tblRejectReason> GetRejectReasons()
        {
            return dl.GetRejectReasons();
        }

        [WebMethod]
        public STP_Receipt_GetWarehouseCarton_ActiveResult GetWarehouseCartonDetails_Active(string CafBarcode, long MobileNo, int? UserID,int cafStatusId)
        {
            return dl.GetWarehouseCarton_Active(CafBarcode, MobileNo, UserID, cafStatusId);
        }
    }
}
