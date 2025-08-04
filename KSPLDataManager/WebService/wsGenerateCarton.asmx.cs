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

namespace KSPLDataManager
{
    /// <summary>
    /// Summary description for wsGenerateCartonWL
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class wsGenerateCarton : System.Web.Services.WebService
    {
        Dl_CreateCarton dl = new Dl_CreateCarton();


        [WebMethod]
        public List<tblRegionMaster> GetAllRegion()
        {
            return dl.GetAllRegion();
        }

        [WebMethod]
        public List<tblReceiptBox> GetAllCartonsDetails()
        {
            return dl.GetAllCartonsDetails();
        }

        [WebMethod]
        public bool InsertBoxNORecord(List<tblReceiptBox> obj)
        {
            return dl.InsertBoxNORecord(obj);
        }


        [WebMethod]
        public string GetMAxCartonNo()
        {
            return dl.GetMAxCartonNo();
        }

        [WebMethod]
        public long GetMaxFolderNo()
        {
            return dl.GetMaxFolderNo();
        }

        [WebMethod]
        public bool CheckCartonAlreadyExist(string _CartonNo)
        {
            return dl.CheckCartonAlreadyExist(_CartonNo);
        }
        [WebMethod]
        public DateTime GetServerDate()
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            return _DataContext.GetSystemDate();
        }

        [WebMethod]
        public tblCartonMaster GetFolderNo()
        {
            return dl.GetFolderNo();
        }
        [WebMethod]
        public bool CheckFolderAlreadyExist(long _FolderNo)
        {
            return dl.CheckFolderAlreadyExist(_FolderNo);
        }

    }
}
