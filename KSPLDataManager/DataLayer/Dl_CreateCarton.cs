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
    public class Dl_CreateCarton
    {

        /// <summary>
        /// Gets all region.
        /// </summary>
        /// <returns></returns>
        public List<tblRegionMaster> GetAllRegion()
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
        /// Gets all cartons details.
        /// </summary>
        /// <param name="regionid">The regionid.</param>
        /// <returns></returns>
        public List<tblReceiptBox> GetAllCartonsDetails()
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            try
            {
                var ListToreturn = (from a in _DataContext.tblReceiptBoxes
                                    where a.FormNo < 100 
                                    select a).ToList();
                return ListToreturn;
            }
            catch (Exception ex)
            {

                return null ;
            }
            finally
            {
                _DataContext = null;
            }




        }

        /// <summary>
        /// Inserts the box NO record.
        /// </summary>
        /// <param name="obj">The obj.</param>
        /// <returns></returns>
        public bool InsertBoxNORecord(List<tblReceiptBox> obj)
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            try
            {
               
                _DataContext.tblReceiptBoxes.InsertAllOnSubmit(obj);
                _DataContext.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
                throw;
            }
            finally
            {
                _DataContext = null;
            }

        }

        /// <summary>
        /// Gets the Max carton no.
        /// </summary>
        /// <returns></returns>
        public string GetMAxCartonNo()
        {

            KSPLDataContext _DataContext = new KSPLDataContext();
            try
            {


                var query = (from a in _DataContext.tblReceiptBoxes
                             select a.CartonNo
                             ).Count();
                if (query > 0)
                {
                    var cartonno = (from a in _DataContext.tblReceiptBoxes
                                    select a.CartonNo
                                    ).Max();

                    if (Convert.ToString(cartonno) == (0).ToString())
                        return ("A1000");
                    else

                        return Convert.ToString(cartonno);
                }
                else
                    return ("A1000");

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



        /// <summary>
        /// Gets the max folder no.
        /// </summary>
        /// <returns></returns>
        public long GetMaxFolderNo()
        {

            KSPLDataContext _DataContext = new KSPLDataContext();
            try
            {

                var query = (from a in _DataContext.tblReceiptBoxes
                             select a.FolderNo
                             ).Count();
                if (query > 0)
                {

                    var Folderno = (from a in _DataContext.tblReceiptBoxes
                                    select a.FolderNo
                           ).Max();
                    if (Convert.ToInt64(Folderno) == 0)
                        return 1000;
                    else

                        return Convert.ToInt64(Folderno);
                }
                else
                    return 1000;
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
        /// <summary>
        /// Checks the carton already exist.
        /// </summary>
        /// <param name="_CartonNo">The _ carton no.</param>
        /// <returns></returns>
        public bool CheckCartonAlreadyExist(string _CartonNo)
        {

            KSPLDataContext _DataContext = new KSPLDataContext();
            try
            {  
                var query = (from a in _DataContext.tblReceiptBoxes
                             where a.CartonNo == _CartonNo
                             select a).ToList();
                if (query.Count > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {
                
               return true;
            }
            finally
            {
                _DataContext = null;
            }

        }

        public tblCartonMaster GetFolderNo()
        {

            KSPLDataContext _DataContext = new KSPLDataContext();
            try
            {
                tblCartonMaster query = (from a in _DataContext.tblCartonMasters
                                                  select a).FirstOrDefault();
                return query;

            }
            catch (Exception)
            {
                return null;

            }
            finally
            {
                _DataContext = null;
            }

        }

        /// <summary>
        /// Checks the folder already exist.
        /// </summary>
        /// <param name="_CartonNo">The _folder no.</param>
        /// <returns></returns>
        public bool CheckFolderAlreadyExist(long _FolderNo)
        {

            KSPLDataContext _DataContext = new KSPLDataContext();
            try
            {
                var query = (from a in _DataContext.tblReceiptBoxes
                             where a.FolderNo == _FolderNo
                             select a).ToList();
                if (query.Count > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {

                return true;
            }
            finally
            {
                _DataContext = null;
            }

        }

    }
}
