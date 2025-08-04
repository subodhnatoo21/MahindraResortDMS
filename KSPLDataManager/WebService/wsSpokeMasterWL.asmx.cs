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
    /// Summary description for wsSpokeMasterWL
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class wsSpokeMasterWL : System.Web.Services.WebService
    {

        DL_SpokeMasterWL dl = new DL_SpokeMasterWL();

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
        /// Gets the spoke by ID.
        /// </summary>
        /// <param name="_SpokeID">The _ spoke ID.</param>
        /// <returns></returns>
        [WebMethod]
        public tblSpokeMaster GetSpokeByID(long _SpokeID)
        {
            return dl.GetSpokeByID(_SpokeID);
        }

        /// <summary>
        /// Inserts the into TBL spoke master.
        /// </summary>
        /// <param name="objtoinsert">The objtoinsert.</param>
        /// <returns></returns>
        [WebMethod]
        public bool InsertIntoTblSpokeMaster(tblSpokeMaster objtoinsert)
        {
            return dl.InsertIntoTblSpokeMaster(objtoinsert);
        }


        /// <summary>
        /// Updates the into TBL spoke master.
        /// </summary>
        /// <param name="objtoUpdate">The objto update.</param>
        /// <returns></returns>
        [WebMethod]
        public bool UpdateIntoTblSpokeMaster(tblSpokeMaster objtoUpdate)
        {
            return dl.UpdateIntoTblSpokeMaster(objtoUpdate);
        }


        /// <summary>
        /// Deletes the spoke.
        /// </summary>
        /// <param name="_SpokeId">The _ spoke id.</param>
        /// <returns></returns>
        [WebMethod]
        public bool DeleteSpoke(long _SpokeId, long loginId)
        {
            return dl.DeleteSpoke(_SpokeId, loginId);
        }


        /// <summary>
        /// Checks the spoke.
        /// </summary>
        /// <param name="_SpokeName">Name of the _ spoke.</param>
        /// <returns></returns>
        [WebMethod]
        public bool CheckSpoke(string _SpokeName)
        {
            return dl.CheckSpoke(_SpokeName);
        }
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
        /// Gets all hub.
        /// </summary>
        /// <returns></returns>
        //[WebMethod]
        //public List<tblHubMaster> GetAllHub()
        //{
        //    return dl.GetAllHub();
        //}


    }
}
