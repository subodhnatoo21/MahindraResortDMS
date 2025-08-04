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
    /// Summary description for wsSegregation
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class wsSegregation : System.Web.Services.WebService
    {


        Dl_Segregation dl = new Dl_Segregation();

        [WebMethod]
        public DateTime GetServerDate()
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            return _DataContext.GetSystemDate();
        }

        [WebMethod]
        public bool UpdateSegregationFlag(string CartonNo, int AgencyId, string WHName, string BoxCategory, string Barcode, long SegregationDoneBy, out string _Message)
        {
            return dl.UpdateSegregationFlag(CartonNo, AgencyId, WHName, BoxCategory, Barcode, SegregationDoneBy, out _Message);
        }

        [WebMethod]
        public int GetSegregationRecordCountOnCartonNo(string CartonNo, int AgencyId, string WHName, string BoxCategory, string Barcode, out string _Message, out int? returnStatus)
        {
            return dl.GetSegregationRecordCountOnCartonNo(CartonNo, AgencyId, WHName, BoxCategory, Barcode, out _Message, out returnStatus);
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
