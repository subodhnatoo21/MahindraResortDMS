using KSPLDataManager.DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace KSPLDataManager.WebService
{
    /// <summary>
    /// Summary description for wsMissingReceipt
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class wsMissingReceipt : System.Web.Services.WebService
    {

        Dl_MissingReceipt dl = new Dl_MissingReceipt();

        [WebMethod]
        public DateTime GetServerDate()
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            return _DataContext.GetSystemDate();
        }

        [WebMethod]
        public List<tblAgencyMaster> GetAllAgencies()
        {
            return dl.GetAllAgencies();
        }
        [WebMethod]
        public STP_MissingReceipt_GetCAFDetailsCafBarcodeResult GetCAFDetailsOnCafBarcode(string CafBarcode, out int? returnStatus, out string _Message)
        {
            return dl.GetCAFDetailsOnCafBarcode(CafBarcode, out returnStatus, out _Message);
        }
        [WebMethod]
        public List<STP_MissingReceipt_GetCAFDetailsOnMobileNoResult> GetCAFDetailsOnMobileNo(long MobileNo, out int? returnStatus, out string _Message)
        {
            return dl.GetCAFDetailsOnMobileNo(MobileNo, out returnStatus, out _Message);
        }

        [WebMethod]
        public bool UpdateMissingFlag(long inwardId, long MissingEntryDoneBy, out string _Message)
        {
            return dl.UpdateMissingFlag(inwardId, MissingEntryDoneBy, out _Message);
        }

    }
}
