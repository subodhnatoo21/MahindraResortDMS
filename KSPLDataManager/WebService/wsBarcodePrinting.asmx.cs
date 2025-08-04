using KSPLDataManager.DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace KSPLDataManager.WebService
{
    /// <summary>
    /// Summary description for wsBarcodePrinting
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class wsBarcodePrinting : System.Web.Services.WebService
    {
        Dl_BarcodePrint dl = new Dl_BarcodePrint();

        [WebMethod]
        public List<STP_BarcodePrinting_GetPrintOutDetailsOnCartonAgencyResult> GetRecordsforPrinting(string CartonNo, int? AgencyID, string WHName, string BoxCategory, long? LoginID, int? roleID, out string _strPrintCartons, out string _message)
        {
            return dl.GetRecordsforPrinting(CartonNo, AgencyID, WHName, BoxCategory, LoginID, roleID, out _strPrintCartons, out _message);
        }

        [WebMethod]
        public List<tblAgencyMaster> GetAllAgencies()
        {
            return dl.GetAllAgencies();
        }
        [WebMethod]
        public bool UpdatePrintingFlag(string CartonNo, int? AgencyID, string WHName, string BoxCategory, long? LoginID, out string _message)
        {
            return dl.UpdatePrintingFlag(CartonNo, AgencyID, WHName, BoxCategory,LoginID, out _message);
        }

        [WebMethod]
        public List<tblWHType> GetAllWHNames(int AgencyId)
        {
            return dl.GetAllWHNames(AgencyId);
        }

        [WebMethod]
        public List<tblBoxCategory> GetAllBoxCategory(int WHNameId)
        {
            return dl.GetAllBoxCategory(WHNameId);
        }
    }
}
