using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Collections.Generic;

namespace KSPLDataManager.DataLayer
{
    public class DL_SpokeMasterWL
    {


        /// <summary>
        /// Gets all spokes.
        /// </summary>
        /// <returns></returns>
        public List<tblSpokeMaster> GetAllSpokes()
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            try
            {
                _DataContext = new KSPLDataContext();
                var Object = (from a in _DataContext.tblSpokeMasters
                              where a.Active == true
                              orderby a.SpokeName ascending
                              select a
                                  ).ToList();

                return Object;
            }
            catch (Exception ex)
            {

                return null;
            }
            finally
            {
                _DataContext = null;
            }

        }

        /// <summary>
        /// Gets the spoke by ID.
        /// </summary>
        /// <param name="_SpokeID">The _ spoke ID.</param>
        /// <returns></returns>
        public tblSpokeMaster GetSpokeByID(long _SpokeID)
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            try
            {
                _DataContext = new KSPLDataContext();
                var Object = (from a in _DataContext.tblSpokeMasters
                              where a.Active == true && a.SpokeID == _SpokeID
                              select a
                                  ).SingleOrDefault();

                return Object;
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                _DataContext = null;
            }

        }



        /// <summary>
        /// Inserts the into TBL spoke master.
        /// </summary>
        /// <param name="objtoinsert">The objtoinsert.</param>
        /// <returns></returns>
        public bool InsertIntoTblSpokeMaster(tblSpokeMaster objtoinsert)
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            try
            {
                _DataContext = new KSPLDataContext();
                _DataContext.tblSpokeMasters.InsertOnSubmit(objtoinsert);
                _DataContext.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                _DataContext = null;
            }

        }


        /// <summary>
        /// Updates the into TBL spoke master.
        /// </summary>
        /// <param name="objtoUpdate">The objto update.</param>
        /// <returns></returns>
        public bool UpdateIntoTblSpokeMaster(tblSpokeMaster objtoUpdate)
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            try
            {
                _DataContext = new KSPLDataContext();
                tblSpokeMaster tbl = (from a in _DataContext.tblSpokeMasters
                                      where a.Active == true && a.SpokeID == objtoUpdate.SpokeID
                                      select a
                                  ).SingleOrDefault();
                tbl.HubID = objtoUpdate.HubID;
                tbl.SpokeName = objtoUpdate.SpokeName;
                tbl.ModifiedBy = objtoUpdate.ModifiedBy;
                tbl.ModifiedOn = objtoUpdate.ModifiedOn;
                _DataContext.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                _DataContext = null;
            }

        }


        /// <summary>
        /// Deletes the spoke.
        /// </summary>
        /// <param name="_SpokeId">The _ spoke id.</param>
        /// <returns></returns>
        public bool DeleteSpoke(long _SpokeId, long LoginId)
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            try
            {
                _DataContext = new KSPLDataContext();
                tblSpokeMaster tbl = (from a in _DataContext.tblSpokeMasters
                                      where a.Active == true && a.SpokeID == _SpokeId
                                      select a
                                    ).SingleOrDefault();

                tbl.Active = false;
                tbl.ModifiedBy = LoginId;
                tbl.ModifiedOn = _DataContext.GetSystemDate();
                _DataContext.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                _DataContext = null;
            }

        }


        /// <summary>
        /// Checks the spoke.
        /// </summary>
        /// <param name="_SpokeName">Name of the _ spoke.</param>
        /// <returns></returns>
        public bool CheckSpoke(string _SpokeName)
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            try
            {
                _DataContext = new KSPLDataContext();
                List<tblSpokeMaster> tbl = (from a in _DataContext.tblSpokeMasters
                                            where a.Active == true && a.SpokeName.ToUpper() == _SpokeName.ToUpper()
                                            select a
                                    ).ToList();

                if (tbl.Count > 0)
                {
                    return true;
                }
                else
                    return false;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                _DataContext = null;
            }

        }

        ///// <summary>
        ///// Gets all hub.
        ///// </summary>
        ///// <returns></returns>
        //public List<tblHubMaster> GetAllHub()
        //{
        //    KSPLDataContext _DataContext = new KSPLDataContext();
        //    try
        //    {
        //        _DataContext = new KSPLDataContext();
        //        var obj = (from k in _DataContext.tblHubMasters
        //                   where k.Active == true
        //                   orderby k.HubName ascending 
        //                   select k).ToList();

        //        return obj;
        //    }
        //    catch (Exception)
        //    {
        //        return null;
        //    }
        //    finally
        //    {
        //        _DataContext = null;
        //    }
        //}
    }
}
