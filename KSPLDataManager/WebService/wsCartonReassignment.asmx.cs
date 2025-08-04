using KSPLDataManager.DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;


namespace KSPLDataManager.WebService
{
    /// <summary>
    /// Summary description for wsCartonReassignment
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class wsCartonReassignment : System.Web.Services.WebService
    {
        DL_CartonReassignment dl = new DL_CartonReassignment();

        [WebMethod]
        public List<tblUser> GetAllUser()
        {
            return dl.GetAllUser();
        }

        [WebMethod]
        public List<tblUser> GetAllUserForReassignment(int UserId)
        {
            return dl.GetAllUserForReassignment(UserId);
        }

        [WebMethod]
        public List<STP_CartonReassignment_GetAllActiveCartonsResult> GetAllActiveCartonsForReassignment(int UserId)
        {
            return dl.GetAllActiveCartonsForReassignment(UserId);
        }

        [WebMethod]
        public bool ReassignCartonToUser(List<long> CartonNo, int UserId, int ModifiedBy)
        {
            return dl.ReassignCartonToUser(CartonNo, UserId, ModifiedBy);
        }
    }
}
