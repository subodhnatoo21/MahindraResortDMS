using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using KSPLDataManager.DataLayer;


namespace KSPLDataManager.WebService
{
    /// <summary>
    /// Summary description for wsRoleManagement
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]

    public class wsRoleManagement : System.Web.Services.WebService
    {
        DI_RoleManagement dl = new DI_RoleManagement();

        [WebMethod]
        public string HelloWorld()
        {
            return "Hello World";
        }

        [WebMethod]
        public List<STP_MenuRoleRelationResult> GetAllMenu(long RoleId)
        {
            return dl.GetAllMenu(RoleId);
        }

        [WebMethod]
        public List<tblRoleMaster> GetAllRoles()
        {
            return dl.GetAllRoles();

        }

        [WebMethod]
        public void AssignControlToRole(Int64 RoleId, Int64 MenuId, bool Active, Int64 ModifiedBy, Int64 flag)
        {
            dl.AssignControlToRole(RoleId, MenuId, Active, ModifiedBy, flag);
        }

        [WebMethod]
        public List<STP_CheckControlPermissionResult> GetControlPermission(long RoleID)
        {
            return dl.GetControlPermission(RoleID);
        }


        [WebMethod]
        public List<tblMainMenuMaster> getAllMainMenu()
        {
            return dl.getAllMainMenu();
        }

      
    }
}
