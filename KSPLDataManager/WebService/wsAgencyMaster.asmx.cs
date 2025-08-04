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
    /// Summary description for wsAgencyMaster
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class wsAgencyMaster : System.Web.Services.WebService
    {
        DL_AgencyMaster dl = new DL_AgencyMaster();

        /// <summary>
        /// Gets the server date.
        /// </summary>
        /// <returns></returns>
        [WebMethod]
        public DateTime GetServerDate()
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            return _DataContext.GetSystemDate();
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


            /// <summary>
        /// Gets the agency by ID.
        /// </summary>
        /// <param name="AgencyId">The agency id.</param>
        /// <returns></returns>
        [WebMethod]
        public tblAgencyMaster GetAgencyByID(long AgencyId)
        {
            return dl.GetAgencyByID(AgencyId);
        }

        /// <summary>
        /// Inserts the into TBL agency master.
        /// </summary>
        /// <param name="objtoinsert">The objtoinsert.</param>
        /// <returns></returns>
        [WebMethod]
        public bool InsertIntoTblAgencyMaster(tblAgencyMaster objtoinsert)
        {
            return dl.InsertIntoTblAgencyMaster(objtoinsert);
        }

        /// <summary>
        /// Updates the into TBL agency master.
        /// </summary>
        /// <param name="objtoUpdate">The objto update.</param>
        /// <returns></returns>
        [WebMethod]
        public bool UpdateIntoTblAgencyMaster(tblAgencyMaster objtoUpdate)
        {
            return dl.UpdateIntoTblAgencyMaster(objtoUpdate);
        }

        /// <summary>
        /// Deletes the agency.
        /// </summary>
        /// <param name="agencyid">The agencyid.</param>
        /// <returns></returns>
        [WebMethod]
        public bool DeleteAgency(long agencyid,long LoginId)
        {
            return dl.DeleteAgency(agencyid, LoginId);
        }

        /// <summary>
        /// Checks the agency.
        /// </summary>
        /// <param name="_AgencyName">Name of the _ agency.</param>
        /// <returns></returns>
        [WebMethod]
        public bool CheckAgency(string _AgencyName)
        {
            return dl.CheckAgency(_AgencyName);
        }

        [WebMethod]
        public List<tblWHType> GetAllWHNames(int AgencyId)
        {
            return dl.GetAllWHNames(AgencyId);
        }
    }
}
