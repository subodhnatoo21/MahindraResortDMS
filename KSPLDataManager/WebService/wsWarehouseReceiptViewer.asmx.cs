using KSPLDataManager.DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace KSPLDataManager.WebService
{
    /// <summary>
    /// Summary description for wsWarehouseReceiptViewer
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class wsWarehouseReceiptViewer : System.Web.Services.WebService
    {

        DL_Viewer dl = new DL_Viewer();

        [WebMethod]
        public DateTime GetServerDate()
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            return _DataContext.GetSystemDate();
        }

        [WebMethod]
        public List<STP_GetWarehouseDetailsResult> GetWarehouseReceiptDetails(string CAFBarcode, long MobileNo)
        {
            return dl.GetWarehouseReceiptDetails(CAFBarcode, MobileNo);
        }

        [WebMethod]
        public List<STP_GetManualWarehouseDetailsResult> GetManualWarehouseReceiptDetails(string CAFBarcode, long MobileNo)
        {
            return dl.GetManualWarehouseReceiptDetails(CAFBarcode, MobileNo);
        }

        [WebMethod]
        public List<STP_GetChurnDumpDetailsResult> GetChurnDumpDetails(string CAFBarcode, long MobileNo)
        {
            return dl.GetChurnDumpDetails(CAFBarcode, MobileNo);
        }

        [WebMethod]
        public List<STP_Viewer_GetInwardDetailsResult> GetInwardDetails(string CAFBarcode, long MobileNo)
        {
            return dl.GetInwardDetails(CAFBarcode, MobileNo);
        }
    }
}
