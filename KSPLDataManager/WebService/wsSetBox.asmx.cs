using KSPLDataManager.DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace KSPLDataManager.WebService
{
    /// <summary>
    /// Summary description for wsSetBox
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class wsSetBox : System.Web.Services.WebService
    {
        DL_SetBox dl = new DL_SetBox();

        [WebMethod]
        public string HelloWorld()
        {
            return "Hello World";
        }

        [WebMethod]
        public List<tblReceiptBox> GetAllLockFolderofActive()
        {           
            return dl.GetAllLockFolderofActive();
        }
        [WebMethod]
        public bool UpdateLockFolderofActive(long _receiptID)
        {            
            return dl.UpdateLockFolderofActive(_receiptID);
        }
        [WebMethod]
        public List<tblReceiptBoxPulp> GetAllLockFolderofTobePulp()
        {
            return dl.GetAllLockFolderofTobePulp();
        }
        [WebMethod]
        public bool UpdateLockFolderofTobePulp(long _receiptID)
        {
            return dl.UpdateLockFolderofTobePulp(_receiptID);
        }

        [WebMethod]
        public List<tblRegionMaster> GetAllSetFolderRegion()
        {
            return dl.GetAllSetFolderRegion();
        }
    }
}
