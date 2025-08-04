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

using KSPLDataManager;

namespace KSPLDataManager.DataLayer
{
    public class DI_RoleManagement
    {
        KSPLDataContext _DataContext = new KSPLDataContext();
        public List<tblRoleMaster> GetAllRoles()
        {
            List<tblRoleMaster> Roles = new List<tblRoleMaster>();
            try
            {
                _DataContext = new KSPLDataContext();
                 Roles = (
                             from Role in _DataContext.tblRoleMasters
                             where Role.Active == true
                             select Role
                             ).ToList();

                return Roles;
            }
            catch (Exception ex)
            {
                return Roles;
            }
            finally
            {
                _DataContext = null;
            }

        }


        public List<STP_MenuRoleRelationResult> GetAllMenu(long RoleId)
        {
            _DataContext = new KSPLDataContext();
            List<STP_MenuRoleRelationResult> Menus = new List<STP_MenuRoleRelationResult>();
            try
            {
                _DataContext = new KSPLDataContext();
                 Menus = (_DataContext.STP_MenuRoleRelation(RoleId)).ToList();

                return Menus;
            }
            catch (Exception ex)
            {
                return Menus;
            }
            finally
            {
                _DataContext = null;
            }

        }

        public void AssignControlToRole(Int64 RoleId, Int64 MenuId, bool Active, Int64 ModifiedBy, Int64 flag)
        {
            KSPLDataContext _DataContext;
            try
            {
                _DataContext = new KSPLDataContext();
                _DataContext.STP_AssignControls(RoleId, MenuId, Active, ModifiedBy, flag);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                _DataContext = null;
            }


        }


        public List<STP_CheckControlPermissionResult> GetControlPermission(long RoleID)
        {
            KSPLDataContext _DataContext;
            List<STP_CheckControlPermissionResult> Controls = new List<STP_CheckControlPermissionResult>();
            try
            {
                _DataContext = new KSPLDataContext();
                Controls = (_DataContext.STP_CheckControlPermission(RoleID)).ToList();

                return Controls;
            }
            catch 
            {
                return Controls;
            }
            finally
            {
                _DataContext = null;
            }

        }


        /// <summary>
        /// This Method Returns All the Active Main Menus
        /// </summary>
        /// <returns></returns>
        public List<tblMainMenuMaster> getAllMainMenu()
        {
            KSPLDataContext _DataContext = null;
            List<tblMainMenuMaster> allMainMenu = new List<tblMainMenuMaster>();

            try
            {
                _DataContext = new KSPLDataContext();

                allMainMenu = (from m in _DataContext.tblMainMenuMasters
                                                       where m.Active == true
                                                       select m).ToList();

                return allMainMenu;
            }
            catch (Exception ex)
            {
                return allMainMenu;
            }
            finally
            {
                _DataContext = null;
            }
        }

    }
}