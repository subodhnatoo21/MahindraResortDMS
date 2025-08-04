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
    public class Dl_CartonConfiguration
    {

        /// <summary>
        /// Get All Agencies
        /// </summary>
        /// <returns></returns>
        public List<tblAgencyMaster> GetAllAgencies()
        {
            List<tblAgencyMaster> lstAgencyMaster = new List<tblAgencyMaster>();
            try
            {
                using (KSPLDataContext _DataContext = new KSPLDataContext())
                {

                    lstAgencyMaster = (from a in _DataContext.tblAgencyMasters
                                       where a.Active == true
                                       orderby a.AgencyName ascending
                                       select a).ToList();

                    return lstAgencyMaster;
                }
            }
            catch (Exception ex)
            {
                return lstAgencyMaster;
            }
        }

        /// <summary>
        /// Gets the Carton configuration by Agency ID.
        /// </summary>
        /// <param name="AgencyId">The Agency ID.</param>
        /// <returns></returns>
        public tblCartonConfiguration GetCartonConfigurationByAgencyId(long AgencyId)
        {
            try
            {
                using (KSPLDataContext _DataContext = new KSPLDataContext())
                {
                    var RoleObject = (from Config in _DataContext.tblCartonConfigurations
                                      where Config.Active == true && Config.AgencyID == AgencyId
                                      select Config
                                      ).SingleOrDefault();

                    return RoleObject;
                }
            }
            catch (Exception ex)
            {

                return null;
            }

        }

        /// <summary>
        /// Inserts the into table tblCartonConfiguration.
        /// </summary>
        /// <param name="objtoinsert">The objtoinsert.</param>
        /// <returns></returns>
        public bool InsertIntotblCartonConfiguration(tblCartonConfiguration objtoinsert)
        {

            try
            {
                using (KSPLDataContext _DataContext = new KSPLDataContext())
                {
                    _DataContext.tblCartonConfigurations.InsertOnSubmit(objtoinsert);
                    _DataContext.SubmitChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        /// <summary>
        /// Updates the into tblCartonConfiguration.
        /// </summary>
        /// <param name="objtoinsert">The objtoinsert.</param>
        /// <returns></returns>
        public bool UpdateIntotblCartonConfiguration(tblCartonConfiguration objtoUpdate)
        {

            try
            {
                using (KSPLDataContext _DataContext = new KSPLDataContext())
                {

                    tblCartonConfiguration tbl = (from Config in _DataContext.tblCartonConfigurations
                                                  where Config.Active == true && Config.ID == objtoUpdate.ID
                                                  select Config
                                        ).SingleOrDefault();
                    tbl.AgencyID = objtoUpdate.AgencyID;
                    tbl.FolderSize = objtoUpdate.FolderSize;
                    tbl.FormSize = objtoUpdate.FormSize;
                    tbl.ModifiedBy = objtoUpdate.ModifiedBy;
                    tbl.ModifiedOn = objtoUpdate.ModifiedOn;
                    _DataContext.SubmitChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }



        /// <summary>
        /// Gets the Carton configuration 
        /// </summary>
        /// <returns></returns>
        public List<V_CartonConfiguration> GetCartonConfiguration()
        {
            List<V_CartonConfiguration> lstCartonConfiguration = new List<V_CartonConfiguration>();
            try
            {
                using (KSPLDataContext _DataContext = new KSPLDataContext())
                {

                    lstCartonConfiguration = (from Config in _DataContext.V_CartonConfigurations
                                              select Config
                                              ).ToList();

                    return lstCartonConfiguration;
                }
            }
            catch (Exception ex)
            {

                return lstCartonConfiguration;
            }

        }

        /// <summary>
        /// Insert Or Updates the into tblCartonConfiguration.
        /// </summary>
        /// <param name="objtoinsert">The objtoinsert.</param>
        /// <returns></returns>
        public bool InsertOrUpdatetblCartonConfiguration(List<tblCartonConfiguration> objListToUpdate, int ModifiedBy, DateTime ModifiedOn, int formSize)
        {

            try
            {
                using (KSPLDataContext _DataContext = new KSPLDataContext())
                {
                    List<int> AgencyIds = _DataContext.tblAgencyMasters.Where(x => x.Active == true).Select(x => x.AgencyID).ToList();

                    foreach (tblCartonConfiguration obj in objListToUpdate)
                    {
                        foreach (int agencyId in AgencyIds)
                        {
                            tblCartonConfiguration tbl = (from Config in _DataContext.tblCartonConfigurations
                                                          where Config.Active == true && Config.AgencyID == agencyId && Config.CAFStatusID == obj.CAFStatusID
                                                          select Config).SingleOrDefault();
                            if (tbl != null)
                            {
                                tbl.FolderSize = obj.FolderSize;
                                tbl.FormSize = formSize;
                                tbl.ModifiedBy = ModifiedBy;
                                tbl.ModifiedOn = ModifiedOn;
                              //  _DataContext.SubmitChanges();
                            }
                            else
                            {
                                tblCartonConfiguration objToInsert = new tblCartonConfiguration();
                                objToInsert.CAFStatusID = obj.CAFStatusID;
                                objToInsert.AgencyID = agencyId;
                                objToInsert.FolderSize = obj.FolderSize;
                                objToInsert.FormSize = formSize;
                                objToInsert.CreatedBy = ModifiedBy;
                                objToInsert.CreatedOn = ModifiedOn;
                                objToInsert.Active = true;
                                _DataContext.tblCartonConfigurations.InsertOnSubmit(objToInsert);
                            }
                            _DataContext.SubmitChanges();
                        }
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }


    }
}
