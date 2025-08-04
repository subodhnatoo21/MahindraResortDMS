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
    public class DL_AgencyMaster
    {


        /// <summary>
        /// Gets all agencies.
        /// </summary>
        /// <returns></returns>
        public List<tblAgencyMaster> GetAllAgencies( )
        {
            KSPLDataContext _DataContext = null;
            try
            {
                _DataContext = new KSPLDataContext();
                var  Object = (from a in _DataContext.tblAgencyMasters
                                    where a.Active == true
                                    orderby a.AgencyName ascending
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
        /// Gets the agency by ID.
        /// </summary>
        /// <param name="AgencyId">The agency id.</param>
        /// <returns></returns>
        public tblAgencyMaster GetAgencyByID(long AgencyId)
        {
            KSPLDataContext _DataContext = null;
            try
            {
                _DataContext = new KSPLDataContext();
                var  Object = (from a in _DataContext.tblAgencyMasters
                               where a.Active == true //&& a.ID == AgencyId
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
        /// Inserts the into TBL agency master.
        /// </summary>
        /// <param name="objtoinsert">The objtoinsert.</param>
        /// <returns></returns>
        public bool InsertIntoTblAgencyMaster( tblAgencyMaster objtoinsert)
        {
            KSPLDataContext _DataContext = null;
            try
            {
                _DataContext = new KSPLDataContext();
                _DataContext.tblAgencyMasters.InsertOnSubmit(objtoinsert);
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
        /// Updates the into TBL agency master.
        /// </summary>
        /// <param name="objtoUpdate">The objto update.</param>
        /// <returns></returns>
        public bool UpdateIntoTblAgencyMaster(tblAgencyMaster objtoUpdate)
        {
            KSPLDataContext _DataContext = null;
            try
            {
                _DataContext = new KSPLDataContext();
                tblAgencyMaster tbl = (from a in _DataContext.tblAgencyMasters
                                    where a.Active == true //&& a.ID == objtoUpdate.ID
                                    select a
                                  ).SingleOrDefault();
                tbl.AgencyName = objtoUpdate.AgencyName;
            //  tbl.ModifiedBy = objtoUpdate.ModifiedBy;
            //  tbl.ModifiedOn = objtoUpdate.ModifiedOn;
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
        /// Deletes the agency.
        /// </summary>
        /// <param name="agencyid">The agencyid.</param>
        /// <returns></returns>
        public bool DeleteAgency(long agencyid,long LoginId  )
        {
            KSPLDataContext _DataContext = null;
            try
            {
                _DataContext = new KSPLDataContext();
                tblAgencyMaster tbl = (from a in _DataContext.tblAgencyMasters
                                       where a.Active == true// && a.ID == agencyid
                                       select a
                                    ).SingleOrDefault();

                tbl.Active = false;
               // tbl.ModifiedBy = LoginId;
             //   tbl.ModifiedOn = _DataContext.GetSystemDate();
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
        /// Checks the agency.
        /// </summary>
        /// <param name="_AgencyName">Name of the _ agency.</param>
        /// <returns></returns>
        public bool CheckAgency(string  _AgencyName)
        {
            KSPLDataContext _DataContext = null;
            try
            {
                _DataContext = new KSPLDataContext();
                List<tblAgencyMaster> tbl = (from a in _DataContext.tblAgencyMasters
                                             where a.Active == true && a.AgencyName.ToUpper() == _AgencyName.ToUpper()
                                       select a
                                    ).ToList();

                if (tbl.Count>0)
                {
                    return true;
                }else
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

        public List<tblWHType> GetAllWHNames(int AgencyId)
        {
            KSPLDataContext _DataContext = null;
            try
            {
                _DataContext = new KSPLDataContext();
                var Object = (from a in _DataContext.tblWHTypes
                              where a.Active == true && a.AgencyId == AgencyId
                              orderby a.WHName ascending
                              select a).ToList();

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

    }
}
