using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Xml.Linq;
using System.Collections.Generic;
using KSPLDataManager.DataLayer;

namespace KSPLDataManager.WebService
{
    /// <summary>
    /// Summary description for wsGenerateCartonWL
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class wsCartonConfiguration : System.Web.Services.WebService
    {
        Dl_CartonConfiguration dl = new Dl_CartonConfiguration();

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
        public tblCartonConfiguration GetCartonConfigurationByAgencyId(long AgencyId)
        {
            return dl.GetCartonConfigurationByAgencyId(AgencyId);
        }

        [WebMethod]
        public bool InsertIntotblCartonConfiguration(tblCartonConfiguration objtoinsert)
        {
            return dl.InsertIntotblCartonConfiguration(objtoinsert);
        }

        [WebMethod]
        public bool UpdateIntotblCartonConfiguration(tblCartonConfiguration objtoUpdate)
        {
            return dl.UpdateIntotblCartonConfiguration(objtoUpdate);
        }

        [WebMethod]
        public List<V_CartonConfiguration> GetCartonConfiguration()
        {
            return dl.GetCartonConfiguration();
        }

        [WebMethod]
        public bool InsertOrUpdatetblCartonConfiguration(List<tblCartonConfiguration> objListToUpdate, int ModifiedBy, DateTime ModifiedOn, int formSize)
        {
            return dl.InsertOrUpdatetblCartonConfiguration(objListToUpdate, ModifiedBy, ModifiedOn, formSize);
        }
    }
}
