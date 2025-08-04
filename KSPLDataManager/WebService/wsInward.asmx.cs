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
    /// Summary description for wsInward
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class wsInward : System.Web.Services.WebService
    {

        Dl_Inward dl = new Dl_Inward();

        [WebMethod]
        public DateTime GetServerDate()
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            return _DataContext.GetSystemDate();
        }

        [WebMethod]
        public List<STP_Inward_GetDumpDetailsOnCartonNoResult> GetChurnDumpDetails(string CartonNo, int AgencyId, out string _Message)
        {
            return dl.GetChurnDumpDetails(CartonNo, AgencyId, out _Message);
        }

        [WebMethod]
        public bool UpdateInwardFlag(string CartonNo, int AgencyId, string WHName, string BoxCategory, long InwardDoneBy, out string _Message, out int? returnStatus)
        {
            return dl.UpdateInwardFlag(CartonNo, AgencyId, InwardDoneBy, WHName, BoxCategory, out _Message, out returnStatus);
        }

        [WebMethod]
        public int GetInwardRecordCountOnCartonNo(string CartonNo, int AgencyId, string WHName, string BoxCategory, out string _Message)
        {
            return dl.GetInwardRecordCountOnCartonNo(CartonNo, AgencyId, WHName, BoxCategory, out _Message);
        }

        [WebMethod]
        public List<tblWHType> GetAllWHNames(int AgencyId)
        {
            return dl.GetAllWHNames(AgencyId);
        }
        [WebMethod]
        public bool CheckIsInwardAlreadyDone(string CartonNo, int AgencyId, string WHName, string BoxCategory, out string _Message)
        {
            return dl.CheckIsInwardAlreadyDone(CartonNo, AgencyId, WHName,BoxCategory, out _Message);
        }

        [WebMethod]
        public List<tblBoxCategory> GetAllBoxCategory(int WHNameId)
        {
            return dl.GetAllBoxCategory(WHNameId);
        }
    }
}
