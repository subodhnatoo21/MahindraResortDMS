using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace KSPLDataManager.DataLayer
{
    public class DL_CartonReassignment
    {
        public List<tblUser> GetAllUser()
        {
            using (KSPLDataContext _DataContext = new KSPLDataContext())
            {
                List<tblUser> objListtblUser = new List<tblUser>();
                try
                {
                    objListtblUser = (from UserMaster in _DataContext.tblUsers
                                      where UserMaster.Active == true
                                      select UserMaster).ToList();

                    return objListtblUser;
                }
                catch (Exception ex)
                {
                    return objListtblUser;
                }
            }
        }

        public List<tblUser> GetAllUserForReassignment(int UserId)
        {
            using (KSPLDataContext _DataContext = new KSPLDataContext())
            {
                List<tblUser> objListtblUser = new List<tblUser>();
                try
                {
                    objListtblUser = (from UserMaster in _DataContext.tblUsers
                                      where UserMaster.Active == true && UserMaster.UserID != UserId
                                      select UserMaster).ToList();

                    return objListtblUser;
                }
                catch (Exception ex)
                {
                    return objListtblUser;
                }
            }
        }

        public List<STP_CartonReassignment_GetAllActiveCartonsResult> GetAllActiveCartonsForReassignment(int UserId)
        {
            using (KSPLDataContext _DataContext = new KSPLDataContext())
            {
                List<STP_CartonReassignment_GetAllActiveCartonsResult> lstCartons = new List<STP_CartonReassignment_GetAllActiveCartonsResult>();
                try
                {
                    lstCartons = _DataContext.STP_CartonReassignment_GetAllActiveCartons(UserId).ToList();

                    return lstCartons;
                }
                catch (Exception ex)
                {
                    return lstCartons;
                }
            }
        }

        public bool ReassignCartonToUser(List<long> CartonNoList, int UserId, int ModifiedBy)
        {
            using (KSPLDataContext _DataContext = new KSPLDataContext())
            {
                var CartonNos = CartonNoList;
                var stringsArray = CartonNos.Select(i => i.ToString()).ToArray();
                var strCartonNos = string.Join(",", stringsArray);

                try
                {
                    _DataContext.STP_CartonReassignment_ReassignCartonsToNewUser(strCartonNos, UserId, ModifiedBy);

                    return true;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
        }


    }
}