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
    /// Summary description for wsLoginWL
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class wsLoginWL : System.Web.Services.WebService
    {
        DL_LoginWL dl = new DL_LoginWL();

        [WebMethod]
        public string HelloWorld()
        {
            return "Hello World";
        }

        [WebMethod]
        public tblUser CheckLogin(tblUser objectToMatch, out string Message)
        {
           
            return dl.CheckLogin(objectToMatch, out Message);
        }

        
        [WebMethod]
        public List<tblUser> GetAllUser()
        {
            
            return dl.GetAllUser();
        }


        [WebMethod]
        public tblUser GeUserByID(long userId)
        {
           
            return dl.GeUserByID(userId);
        }

        [WebMethod]
        public List<tblRoleMaster> GetAllRole(long Roleid)
        {
            Dl_Role dl = new Dl_Role();
            return dl.GetAllRole(Roleid);
        }


        [WebMethod]
        public bool InsertIntotblUser(tblUser objtblUser)
        {
           
            return dl.InsertIntotblUser(objtblUser);
        }
        [WebMethod]
        public bool UpdateIntotblUser(tblUser objtblToUpdate)
        {
            return dl.UpdateIntotblUser(objtblToUpdate);
        }

        [WebMethod]
        public bool DeleteUser(long UserId,long LoginId)
        {
            return dl.DeleteUser(UserId,LoginId);
        }
        [WebMethod]
        public bool CheckUser(string UserNameToCheck)
        {
            return dl.CheckUser(UserNameToCheck);
        }

        [WebMethod]
        public void updatePassword(tblUser user, out string _message)
        {
            dl.updatePassword(user, out _message);
        }

        [WebMethod]
        public bool IsMobileNumberExist(long lMobileNmber)
        {
            return dl.IsMobileNumberExist(lMobileNmber);
        }

        [WebMethod]
        public DateTime GetServerDate()
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            return _DataContext.GetSystemDate();

        }

        /// <summary>
        /// Gets all region by spoke ID.
        /// </summary>
        /// <param name="_SpokeId">The _ spoke id.</param>
        /// <returns></returns>
        [WebMethod]
        public List<tblRegionMaster> GetAllRegionBySpokeID(long _SpokeId)
        {
            return dl.GetAllRegionBySpokeID(_SpokeId);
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

        /// <summary>
        /// Gets the spoke name by ID.
        /// </summary>
        /// <param name="_Spokeid">The _ spokeid.</param>
        /// <returns></returns>
        [WebMethod]
        public string GetSpokeNameByID(long _Spokeid)
        {
            return dl.GetSpokeNameByID(_Spokeid);
        }
        [WebMethod]
        public string GetRegionNameByID(long _RegionID)
        {
            return dl.GetRegionNameByID(_RegionID);
        }


        /// <summary>
        /// Gets all agencies.
        /// </summary>
        /// <returns></returns>

        [WebMethod]
        public List<tblAgencyMaster> GetAllAgencies()
        {
            return dl.GetAllAgencies();
        }

        //[WebMethod]
        //public tblConfiguration GetConfiguration()
        //{
        //    Dl_login dl = new Dl_login();

        //    return dl.GetConfiguration();
        //}

        [WebMethod]
        public int GetConfigurationPickupTime()
        {
            DL_LoginWL dl = new DL_LoginWL();
            return dl.GetConfigurationPickupTime();
        }


        [WebMethod]
        public tblConfiguration GetAllConfiguration()
        {
            DL_LoginWL dl = new DL_LoginWL();
            return dl.GetAllConfiguration();
        }

    }
}
