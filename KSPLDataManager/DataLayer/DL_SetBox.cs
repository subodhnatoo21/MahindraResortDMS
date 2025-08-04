using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace KSPLDataManager.DataLayer
{
    public class DL_SetBox
    {
        /// <summary>
        /// Gets all lock folder.
        /// </summary>
        /// <param name="regionid">The regionid.</param>
        /// <returns></returns>
        public List<tblReceiptBox> GetAllLockFolderofActive()
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            try
            {
                var ListToreturn = (from a in _DataContext.tblReceiptBoxes
                                    where a.Active == 0 && a.FormNo < 100 
                                    select a).ToList();
                return ListToreturn;
            }
            catch (Exception ex)
            {

                throw;
            }
            finally
            {
                _DataContext = null;
            }
        }

        /// <summary>
        /// Updates the lock folder.
        /// </summary>
        /// <param name="_receiptID">The _receipt ID.</param>
        /// <returns></returns>
        public bool UpdateLockFolderofActive(long _receiptID)
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            try
            {
                tblReceiptBox tbl = (from a in _DataContext.tblReceiptBoxes
                                     where a.ReceiptBoxID == _receiptID
                                     select a).SingleOrDefault();
                if (tbl != null)
                {
                    tbl.Active = 1;
                    _DataContext.SubmitChanges();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {

                return false;
            }
            finally
            {
                _DataContext = null;
            }
        }

        /// <summary>
        /// Gets all set folder region.
        /// </summary>
        /// <returns></returns>
        public List<tblRegionMaster> GetAllSetFolderRegion()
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


        public List<tblReceiptBoxPulp> GetAllLockFolderofTobePulp()
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            try
            {
                var ListToreturn = (from a in _DataContext.tblReceiptBoxPulps
                                    where a.Active == 0 && a.FormNo < 100
                                    select a).ToList();
                return ListToreturn;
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

        public bool UpdateLockFolderofTobePulp(long _receiptID)
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            try
            {
                tblReceiptBoxPulp tbl = (from a in _DataContext.tblReceiptBoxPulps
                                     where a.ReceiptBoxID == _receiptID
                                     select a).SingleOrDefault();
                if (tbl != null)
                {
                    tbl.Active = 1;
                    _DataContext.SubmitChanges();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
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