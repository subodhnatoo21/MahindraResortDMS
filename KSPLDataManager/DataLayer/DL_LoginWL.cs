using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace KSPLDataManager.DataLayer
{
    public class DL_LoginWL
    {
        public tblUser CheckLogin(tblUser objectToMatch, out string Message)
        {
            KSPLDataContext _DataContext = null;
            try
            {
                _DataContext = new KSPLDataContext();
                tblUser userObject = new tblUser();
                //Check where the username and Password in database and if exist then 
                //allow user to login
                userObject = (from user in _DataContext.tblUsers
                                  where user.UserName == objectToMatch.UserName && user.Password == objectToMatch.Password && user.Active == true
                                  select user
                                  ).FirstOrDefault();

                //If user is valid then set Message to Null and return user Object
                if (userObject != null)
                {
                    Message = null;
                }
                else
                {
                    Message = "Invalid User Name Or Password,Please try again!";
                }
                return userObject;
            }
            catch (Exception ex)
            {
                Message = ex.Message;
                return null;
            }
            finally
            {
                _DataContext = null;
            }
        }


        /// <summary>
        /// GetAllUser List
        /// </summary>
        /// <returns></returns>
        public List<tblUser> GetAllUser()
        {
            KSPLDataContext _objKSPLDataContextData = null;

            try
            {
                _objKSPLDataContextData = new KSPLDataContext();
                List<tblUser> objListtblUser = (from UserMaster in _objKSPLDataContextData.tblUsers
                                                   where UserMaster.Active == true
                                                   select UserMaster).ToList();

                return objListtblUser;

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
        /// GetUserByID
        /// </summary>
        /// <param name="DistributorId"></param>
        /// <returns></returns>

        public tblUser GeUserByID(long userId)
        {
            KSPLDataContext _objKSPLDataContextData = null;

            try
            {
                _objKSPLDataContextData = new KSPLDataContext();

                tblUser objtblUser = (from UserMaster in _objKSPLDataContextData.tblUsers
                                         where UserMaster.Active == true && UserMaster.UserID == userId
                                         select UserMaster).SingleOrDefault();

                return objtblUser;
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
        /// InsertIntotblUser
        /// </summary>
        /// <param name="objtblUser"></param>
        /// <returns></returns>

        public bool InsertIntotblUser(tblUser objtblUser)
        {
            KSPLDataContext _objKSPLDataContextData = null;

            try
            {
                _objKSPLDataContextData = new KSPLDataContext();
                objtblUser.PasswordExpiryDays = 15;
                objtblUser.PasswordExpiry = _objKSPLDataContextData.GetSystemDate();
                _objKSPLDataContextData.tblUsers.InsertOnSubmit(objtblUser);
                _objKSPLDataContextData.SubmitChanges();
                
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                _objKSPLDataContextData = null;
            }

        }
        /// <summary>
        /// UpdateIntotblUser
        /// </summary>
        /// <param name="objtblToUpdate"></param>
        /// <returns></returns>

        public bool UpdateIntotblUser(tblUser objtblToUpdate)
        {
            KSPLDataContext _objKSPLDataContextData = null;
            try
            {
                _objKSPLDataContextData = new KSPLDataContext();

                tblUser objtblUser = (from UserMaster in _objKSPLDataContextData.tblUsers
                                         where UserMaster.Active == true && UserMaster.UserID == objtblToUpdate.UserID
                                         select UserMaster).SingleOrDefault();

                objtblUser.UserName = objtblToUpdate.UserName;
                objtblUser.Password = objtblToUpdate.Password;
                objtblUser.FirstName = objtblToUpdate.FirstName;
                objtblUser.LastName = objtblToUpdate.LastName;
                objtblUser.RegionID = objtblToUpdate.RegionID;
                objtblUser.RoleID = objtblToUpdate.RoleID;
                objtblUser.IsFirstLogin = objtblToUpdate.IsFirstLogin;
                objtblUser.ModifiedBy = objtblToUpdate.ModifiedBy;
                objtblUser.ModifiedOn = objtblToUpdate.ModifiedOn;
                objtblUser.SpokeId = objtblToUpdate.SpokeId;
                objtblUser.MobileNo = objtblToUpdate.MobileNo;
                objtblUser.EmployeeCode = objtblToUpdate.EmployeeCode;
                objtblUser.AgencyID = objtblToUpdate.AgencyID;
                objtblUser.Active = true;

                _objKSPLDataContextData.SubmitChanges();
                return true;

            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                _objKSPLDataContextData = null;
            }
        }
                
        public bool DeleteUser(long UserId, long LoginId)
        {
            KSPLDataContext _objKSPLDataContextData = null;

            try
            {
                _objKSPLDataContextData = new KSPLDataContext();

                tblUser objtblUser = (from UserMaster in _objKSPLDataContextData.tblUsers
                                         where UserMaster.Active == true && UserMaster.UserID == UserId
                                         select UserMaster).SingleOrDefault();

                objtblUser.Active = false;
                objtblUser.ModifiedBy = LoginId;
                objtblUser.ModifiedOn = _objKSPLDataContextData.GetSystemDate();
                _objKSPLDataContextData.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                _objKSPLDataContextData = null;
            }


        }

        /// <summary>
        /// CODE BY SOMNATH ON 17-APR-2013
        /// </summary>
        /// <param name="user"></param>
        /// <param name="_message"></param>
        public void updatePassword(tblUser user, out string _message)
        {
            KSPLDataContext _DataContext = null;
            try
            {
                _DataContext = new KSPLDataContext();
                tblUser objUser = (from u in _DataContext.tblUsers
                                      where u.UserID == user.UserID
                                      select u).FirstOrDefault();
                objUser.Password = user.Password;
                objUser.PasswordExpiry = _DataContext.GetSystemDate().AddDays(Convert.ToDouble(objUser.PasswordExpiryDays));

                _DataContext.SubmitChanges();
                _message = "Success";

            }
            catch (Exception e)
            {
                _message = "Error";
            }
            finally
            {
                _DataContext = null;
            }

        }

        /// <summary>
        /// Checks the user.
        /// </summary>
        /// <param name="UserNameToCheck">The user name to check.</param>
        /// <returns></returns>
        public bool CheckUser(string UserNameToCheck)
        {
            KSPLDataContext _objKSPLDataContextData = null;

            try
            {
                _objKSPLDataContextData = new KSPLDataContext();

                List<tblUser> objListtblUser = (from UserMaster in _objKSPLDataContextData.tblUsers
                                                   where UserMaster.Active == true && UserMaster.UserName.ToUpper() == UserNameToCheck.ToUpper()
                                                   select UserMaster).ToList();

                if (objListtblUser.Count > 0)
                { return true; }
                else return false;

            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                _objKSPLDataContextData = null;
            }
        }

        /// <summary>
        /// Checks the user.
        /// </summary>
        /// <param name="UserNameToCheck">The if mobile number for runner is already present or not.</param>
        /// <returns></returns>
        public bool IsMobileNumberExist(long lMobileNumber)
        {
            KSPLDataContext _objKSPLDataContextData = null;

            try
            {
                _objKSPLDataContextData = new KSPLDataContext();

                List<tblUser> objListtblUser = (from UserMaster in _objKSPLDataContextData.tblUsers
                                                   where UserMaster.Active == true && UserMaster.MobileNo == lMobileNumber
                                                   select UserMaster).ToList();

                if (objListtblUser.Count > 0)
                { return true; }
                else return false;

            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                _objKSPLDataContextData = null;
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



        /// <summary>
        /// Gets all region by spoke ID.
        /// </summary>
        /// <param name="_SpokeId">The _ spoke id.</param>
        /// <returns></returns>
        public List<tblRegionMaster> GetAllRegionBySpokeID(long _SpokeId)
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            try
            {
                _DataContext = new KSPLDataContext();
                var regionObject = (from region in _DataContext.tblRegionMasters
                                    where region.Active == true && region.SpokeId == _SpokeId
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
        /// Gets the spoke name by ID.
        /// </summary>
        /// <param name="_Spokeid">The _ spokeid.</param>
        /// <returns></returns>
        public string GetSpokeNameByID(long _Spokeid)
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            try
            {
                _DataContext = new KSPLDataContext();
                //List<string> SpokeName = (from a in _DataContext.tblSpokeMasters
                //                    where
                //                    a.SpokeID == _Spokeid && a.Active == true
                //                    select   a.SpokeName
                //                      ).ToList();
                //return SpokeName[0].ToString();
                string SpokeName = (from a in _DataContext.tblSpokeMasters
                                    where a.SpokeID == _Spokeid && a.Active == true
                                    select a.SpokeName).FirstOrDefault();
                if (string.IsNullOrEmpty(SpokeName))
                {
                    throw new Exception("Please try again, your spoke has been deleted by Admin.");
                }
                return SpokeName.ToString();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Gets the region name by ID.
        /// </summary>
        /// <param name="_RegionID">The _ region ID.</param>
        /// <returns></returns>
        public string GetRegionNameByID(long _RegionID)
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            try
            {
                _DataContext = new KSPLDataContext();

                List<string> RegionName = (from a in _DataContext.tblRegionMasters
                                           where
                                           a.RegionID == _RegionID && a.Active == true
                                           select a.RegionName
                                      ).ToList();
                return Convert.ToString(RegionName[0]);
            }
            catch (Exception)
            {

                throw;
            }
        }




        /// <summary>
        /// Gets all agencies.
        /// </summary>
        /// <returns></returns>
        public List<tblAgencyMaster> GetAllAgencies()
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            try
            {
                _DataContext = new KSPLDataContext();
                var Object = (from a in _DataContext.tblAgencyMasters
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

        /// Code by aditya on 5-3-2014 for
        /// This code is kept seperately in another service in Idea application
        /// 


        /*public tblConfiguration GetConfiguration()
        {
            KSPLDataContextData dc = new KSPLDataContextData();

            var obj = (from o in dc.tblConfigurations
                       select o).Take(1).SingleOrDefault();

            return obj;
        }*/

        public tblConfiguration GetAllConfiguration()
        {
            KSPLDataContext _DataContext = null;

            try
            {
                _DataContext = new KSPLDataContext();

                var objDetails = (from u in _DataContext.tblConfigurations
                                  select u).SingleOrDefault();
                return objDetails;

            }
            catch (Exception e)
            {
                return null;
            }
            finally
            {
                _DataContext = null;
            }
        }


        public int GetConfigurationPickupTime()
        {
            KSPLDataContext dc = new KSPLDataContext();
            var obj = (from o in dc.tblConfigurations
                       select o).Take(1).SingleOrDefault();

            return Convert.ToInt32(obj.PickupTime);
        }

        //public int GetConfigurationTelecallingTime()
        //{
        //    KSPLDataContextData dc = new KSPLDataContextData();

        //    var obj = (from o in dc.tblConfigurations
        //               select o).Take(1).SingleOrDefault();

        //    return Convert.ToInt32(obj.TelecallingTime);
        //}

        ///--------------------------------------------------------

        #region Is EmployeeCode already exists
        /*public bool CheckEmployeeCodeExists(string employeeCode)
        {
            KSPLDataContextData _DataContext = null;

            try
            {
                _DataContext = new KSPLDataContextData();

                List<tblUser> objUsers = (from u in _DataContext.tblUser
                                             where u.EmployeeCode == employeeCode && u.Active == true
                                             select u).ToList();

                if (objUsers.Count > 0)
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
        #endregion
         * */

        //------------------Block User functionality------

        /*public List<tblUser> getAllBlockedUsers()
        {
            KSPLDataContextData _DataContext = null;

            try
            {
                _DataContext = new KSPLDataContextData();

                var loggedUsers = (from u in _DataContext.tblUser
                                   where (u.IsUserBlocked == 1) &&
                                   u.RoleID != 1 && u.RoleID != 8 &&
                                   u.Active == true
                                   orderby u.UserName ascending
                                   select u).ToList();
                return loggedUsers;

            }
            catch (Exception e)
            {
                return null;
            }
            finally
            {
                _DataContext = null;
            }

        }
        */

        /* public void updateUserBlockingStatus(long userID, int status)
         {
             KSPLDataContextData _DataContext = null;
             try
             {
                 _DataContext = new KSPLDataContextData();

                 var userObject = (from user in _DataContext.tblUser
                                   where user.UserID == userID && user.Active == true
                                   select user
                                   ).FirstOrDefault();
                 //If user is valid then set Message to Null and return user Object
                 if (userObject != null)
                 {
                     userObject.IsUserBlocked = (byte)status;
                     userObject.PasswordExpiry = _DataContext.GetSystemDate().AddDays(Convert.ToInt64(6));
                     _DataContext.SubmitChanges();
                 }
                 else
                 {

                 }

             }
             catch (Exception ex)
             {


             }
             finally
             {
                 _DataContext = null;
             }

         }
         */
        #endregion
    }
}