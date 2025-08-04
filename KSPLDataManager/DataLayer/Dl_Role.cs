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
    public class Dl_Role
    {

        /// <summary>
        /// Gets all Role.
        /// </summary>
        /// <returns></returns>
        public List<tblRoleMaster> GetAllRole(long Roleid)
        {
            KSPLDataContext _objKSPLDataContextData = null;
            try
            {
                _objKSPLDataContextData = new KSPLDataContext();
                List<tblRoleMaster> objListtblRoleMaster;
                if (Roleid == 1)
                {

                    objListtblRoleMaster = (from Role in _objKSPLDataContextData.tblRoleMasters
                                            where Role.Active == true 
                                            select Role
                                      ).ToList();
                }
                else
                {


                    objListtblRoleMaster = (from RoleMaster in _objKSPLDataContextData.tblRoleMasters
                                            where RoleMaster.Active == true && RoleMaster.RoleID != 1
                                            select RoleMaster).ToList();
                }

                return objListtblRoleMaster;

            }
            catch (Exception ex)
            {

                return null;
            }
            finally
            {
                _objKSPLDataContextData = null;
            }

        }
        /// <summary>
        /// Gets the Role by ID.
        /// </summary>
        /// <param name="RoleID">The Role ID.</param>
        /// <returns></returns>
        public tblRoleMaster GetRoleByID(long RoleID)
        {
            KSPLDataContext _DataContext = null;
            try
            {
                _DataContext = new KSPLDataContext();
                var RoleObject = (from Role in _DataContext.tblRoleMasters
                                  where Role.Active == true && Role.RoleID == RoleID
                                  select Role
                                  ).SingleOrDefault();

                return RoleObject;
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
        /// Inserts the into TBL Role.
        /// </summary>
        /// <param name="objtoinsert">The objtoinsert.</param>
        /// <returns></returns>
        public bool InsertIntoTblRole(tblRoleMaster objtoinsert)
        {
            KSPLDataContext _DataContext = null;
            try
            {
                _DataContext = new KSPLDataContext();
                _DataContext.tblRoleMasters.InsertOnSubmit(objtoinsert);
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
        /// Updates the into TBL Role.
        /// </summary>
        /// <param name="objtoinsert">The objtoinsert.</param>
        /// <returns></returns>
        public bool UpdateIntoTblRole(tblRoleMaster objtoUpdate)
        {
            KSPLDataContext _DataContext = null;
            try
            {
                _DataContext = new KSPLDataContext();
                tblRoleMaster tbl = (from Role in _DataContext.tblRoleMasters
                                     where Role.Active == true && Role.RoleID == objtoUpdate.RoleID
                                     select Role
                                    ).SingleOrDefault();
                tbl.RoleName = objtoUpdate.RoleName;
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
        /// Deletes the Role.
        /// </summary>
        /// <param name="Roleid">The Roleid.</param>
        /// <returns></returns>
        public bool DeleteRole(long Roleid, long LoginId)
        {
            KSPLDataContext _DataContext = null;
            try
            {
                _DataContext = new KSPLDataContext();
                tblRoleMaster tbl = (from Role in _DataContext.tblRoleMasters
                                     where Role.Active == true && Role.RoleID == Roleid
                                     select Role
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
        /// Checks the Role.
        /// </summary>
        /// <param name="Roleid">The Roleid.</param>
        /// <returns></returns>
        public bool CheckRole(string _RoleName)
        {
            KSPLDataContext _DataContext = null;
            try
            {
                _DataContext = new KSPLDataContext();
                List<tblRoleMaster> tbl = (from Role in _DataContext.tblRoleMasters
                                           where Role.Active == true && Role.RoleName.ToUpper() == _RoleName.ToUpper()
                                           select Role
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


    }
}
