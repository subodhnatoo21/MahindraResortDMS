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
    public class DL_RegionWL
    {

        /// <summary>
        /// Gets all region.
        /// </summary>
        /// <returns></returns>
        public List<tblRegionMaster> GetAllRegion( )
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            try
            {
                _DataContext = new KSPLDataContext();
                var regionObject = (from region in _DataContext.tblRegionMasters
                                    where region.Active == true
                                    orderby region.RegionName ascending
                                    select region
                                  ).ToList();

                return regionObject;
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
        /// Gets the region by ID.
        /// </summary>
        /// <param name="RegionID">The region ID.</param>
        /// <returns></returns>
        public  tblRegionMaster  GetRegionByID(long RegionID)
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            try
            {
                _DataContext = new KSPLDataContext();
                var regionObject = (from region in _DataContext.tblRegionMasters
                                    where region.Active == true && region.RegionID == RegionID
                                    select region
                                  ).SingleOrDefault();

                return regionObject;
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
        /// Inserts the into TBL region.
        /// </summary>
        /// <param name="objtoinsert">The objtoinsert.</param>
        /// <returns></returns>
        public bool InsertIntoTblRegion( tblRegionMaster objtoinsert)
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            try
            {
                _DataContext = new KSPLDataContext();
                _DataContext.tblRegionMasters.InsertOnSubmit(objtoinsert);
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
        /// Updates the into TBL region.
        /// </summary>
        /// <param name="objtoinsert">The objtoinsert.</param>
        /// <returns></returns>
        public bool UpdateIntoTblRegion(tblRegionMaster objtoUpdate)
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            try
            {
                _DataContext = new KSPLDataContext();
              tblRegionMaster tbl = (from region in _DataContext.tblRegionMasters
                                    where region.Active == true && region.RegionID == objtoUpdate.RegionID
                                    select region
                                  ).SingleOrDefault();
              tbl.RegionName = objtoUpdate.RegionName;
              tbl.SpokeId = objtoUpdate.SpokeId;
              tbl.RegionCode = objtoUpdate.RegionCode;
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
        /// Deletes the region.
        /// </summary>
        /// <param name="regionid">The regionid.</param>
        /// <returns></returns>
        public bool DeleteRegion(long regionid, long LoginId)
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            try
            {
                _DataContext = new KSPLDataContext();
                tblRegionMaster tbl = (from region in _DataContext.tblRegionMasters
                                       where region.Active == true && region.RegionID == regionid
                                       select region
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
        /// Checks the region.
        /// </summary>
        /// <param name="regionid">The regionid.</param>
        /// <returns></returns>
        public bool CheckRegion(string  _RegionName)
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            try
            {
                _DataContext = new KSPLDataContext();
                List<tblRegionMaster> tbl = (from region in _DataContext.tblRegionMasters
                                       where region.Active == true && region.RegionName.ToUpper() == _RegionName.ToUpper()
                                       select region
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

    }
}
