using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Xml.Linq;
using KSPLDataManager.DataLayer;
using System.Collections.Generic;

namespace KSPLDataManager
{
    /// <summary>
    /// Summary description for wsRegionWL
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class wsRegionWL : System.Web.Services.WebService
    {
        DL_RegionWL dl = new DL_RegionWL();
        [WebMethod]
        public string HelloWorld()
        {
            return "Hello World";
        }

        [WebMethod]
        public List<tblRegionMaster> GetAllRegion()
        {
            return dl.GetAllRegion().ToList();
        }

        [WebMethod]
        public tblRegionMaster GetRegionByID(long RegionID)
        {
            return dl.GetRegionByID(RegionID);
        }

        [WebMethod]
        public bool InsertIntoTblRegion(tblRegionMaster objtoinsert)
        {
            return dl.InsertIntoTblRegion(objtoinsert);
        }
        [WebMethod]
        public DateTime GetServerDate()
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            return _DataContext.GetSystemDate();
        }
        [WebMethod]
        public bool UpdateIntoTblRegion(tblRegionMaster objtoUpdate)
        {
            return dl.UpdateIntoTblRegion(objtoUpdate);
        }

        [WebMethod]
        public bool DeleteRegion(long regionID,long loginId)
        {
            return dl.DeleteRegion(regionID, loginId);
        }
        [WebMethod]
        public bool CheckRegion(string RegionName)
        {
            return dl.CheckRegion(RegionName);
        }


        /// <summary>
        /// Gets all spokes.
        /// </summary>
        /// <returns></returns>
        [WebMethod]
        public List<tblSpokeMaster> GetAllSpokes()
        {
            return dl.GetAllSpokes();
        }
    }
}
