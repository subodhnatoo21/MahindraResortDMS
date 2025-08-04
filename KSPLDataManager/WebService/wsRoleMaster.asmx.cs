using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using KSPLDataManager.DataLayer;

namespace KSPLDataManager
{
    /// <summary>
    /// Summary description for wsRoleMaster
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class wsRoleMaster : System.Web.Services.WebService
    {

        Dl_Role dl = new Dl_Role();
        [WebMethod]
        public string HelloWorld()
        {
            return "Hello World";
        }
        [WebMethod]
        public List<tblRoleMaster> GetAllRole(long roleId)
        {
            return dl.GetAllRole(roleId);
        }
        [WebMethod]
        public tblRoleMaster GetRoleByID(long roleId)
        {
            return dl.GetRoleByID(roleId);
        }
        [WebMethod]
        public bool InsertIntoTblRole(tblRoleMaster objtoinsert)
        {
            return dl.InsertIntoTblRole(objtoinsert);
        }
        [WebMethod]
        public bool DeleteRole(long roleID,long LoginId)
        {
            return dl.DeleteRole(roleID, LoginId);
        }
        [WebMethod]
        public bool CheckRole(string roleName)
        {
            return dl.CheckRole(roleName);
        }
         [WebMethod]
        public DateTime GetServerDate()
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            return _DataContext.GetSystemDate();
        }
         [WebMethod]
         public bool UpdateIntoTblRole(tblRoleMaster objtoinsert)
         {
             return dl.UpdateIntoTblRole(objtoinsert);
         }

    }
}
