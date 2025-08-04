using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace KSPLDataManager.DataLayer
{
    public class Dl_ManualReceipt
    {
        /// <summary>
        /// Get Active Carton List on UserID
        /// </summary>
        /// <param name="UserID"></param>
        /// <returns></returns>
        public List<STP_ManualReceipt_GetActiveCartonLisTOnUserIdResult> GetActiveCartonListOnUserID(int? UserID)
        {
            List<STP_ManualReceipt_GetActiveCartonLisTOnUserIdResult> objActiveCartons = new List<STP_ManualReceipt_GetActiveCartonLisTOnUserIdResult>();
            try
            {
                using(KSPLDataContext _DataContext = new KSPLDataContext())
                {
                    objActiveCartons = _DataContext.STP_ManualReceipt_GetActiveCartonLisTOnUserId(UserID).ToList();
                }
                return objActiveCartons;
            }
            catch(Exception)
            {
                return objActiveCartons;
            }
        }

        public List<STP_ManualReceipt_GetMultipleDumpDetailsOnCafBarcodeResult> GetMultipleDumpDetailsOnCafBarcode(string CafBarcode)
        {
            List<STP_ManualReceipt_GetMultipleDumpDetailsOnCafBarcodeResult> objDumpDetails = new List<STP_ManualReceipt_GetMultipleDumpDetailsOnCafBarcodeResult>();
            try
            {
                using(KSPLDataContext _DataContext = new KSPLDataContext())
                {
                    objDumpDetails = _DataContext.STP_ManualReceipt_GetMultipleDumpDetailsOnCafBarcode(CafBarcode).ToList();
                }
                return objDumpDetails;
            }
            catch(Exception)
            {
                return objDumpDetails;
            }
        }

        public List<STP_ManualReceipt_GetMultipleDumpDetailsOnMobileNoResult> GetMultipleDumpDetailsOnMobileNo(long MobileNo)
        {
            List<STP_ManualReceipt_GetMultipleDumpDetailsOnMobileNoResult> objDumpDetails = new List<STP_ManualReceipt_GetMultipleDumpDetailsOnMobileNoResult>();
            try
            {
                using(KSPLDataContext _DataContext = new KSPLDataContext())
                {
                    objDumpDetails = _DataContext.STP_ManualReceipt_GetMultipleDumpDetailsOnMobileNo(MobileNo).ToList();
                }
                return objDumpDetails;
            }
            catch(Exception)
            {
                return objDumpDetails;
            }
        }

        public STP_ManaulReceipt_GetCartonResult GetCarton(int? UserID)
        {
            STP_ManaulReceipt_GetCartonResult objCarton = new STP_ManaulReceipt_GetCartonResult();
            try
            {
                using(KSPLDataContext _DataContext = new KSPLDataContext())
                {
                    objCarton = _DataContext.STP_ManaulReceipt_GetCarton(UserID).FirstOrDefault();
                }
                return objCarton;
            }
            catch(Exception)
            {
                return objCarton;
            }
        }

        public STP_ManualReceipt_GetMaxActiveFolderFormNoOnCartonNoResult GetMaxActiveFolderFormNoOnCartonNo(long CartonNo, int? UserID)
        {
            STP_ManualReceipt_GetMaxActiveFolderFormNoOnCartonNoResult objCartonDetails = new STP_ManualReceipt_GetMaxActiveFolderFormNoOnCartonNoResult();
            try
            {
                using(KSPLDataContext _DataContext = new KSPLDataContext())
                {
                    objCartonDetails = _DataContext.STP_ManualReceipt_GetMaxActiveFolderFormNoOnCartonNo(CartonNo, UserID).FirstOrDefault();
                }
                return objCartonDetails;
            }
            catch(Exception)
            {
                return objCartonDetails;
            }
        }

        public int GetUserwiseDailyProductivityCount(int UserId)
        {
            int productivityCount = 0;
            try
            {
                using(KSPLDataContext _DataContext = new KSPLDataContext())
                {
                    productivityCount = _DataContext.STP_ManualReceipt_GetUserwiseDailyProductivityCount(UserId).Select(x => x.ProductivityCount).FirstOrDefault();
                }
                return productivityCount;
            }
            catch(Exception)
            {
                return productivityCount;
            }
        }

        public bool InsertIntotblWarehouseReceipt(tblWarehouseManualReceipt objWH, out string _Message, out int? returnStatus)
        {
            _Message = string.Empty;
            returnStatus = 0;
            try
            {
                using(KSPLDataContext _DataContext = new KSPLDataContext())
                {
                    _DataContext.STP_Insert_WarehouseManualReceipt(
                        objWH.CAFStatusID,
                        objWH.WHCartonNo,
                        objWH.WHFolderNo,
                        objWH.WHFormNo,
                        objWH.MobileNo,
                        objWH.CAFBarcode,
                        objWH.CustomerName,
                        objWH.WHName,
                        objWH.BoxCat,
                        objWH.FolderNo,
                        objWH.CAFStatus,
                        objWH.CreatedBy,
                        ref _Message,
                        ref returnStatus);
                    return true;
                }
            }
            catch(Exception ex)
            {
                return false;
            }
        }

        ////Idea MP Churn
        //public STP_Receipt_GetDumpDetailsOnCafBarcodeResult GetDumpDetailsOnCafBarcode(string CafBarcode, int? UserID, out long? CartonNo, out long? FolderNo, out long? FormNo, out int? returnStatus, out string _Message)
        //{
        //    STP_Receipt_GetDumpDetailsOnCafBarcodeResult objDumpDetails = new STP_Receipt_GetDumpDetailsOnCafBarcodeResult();
        //    returnStatus = 0;
        //    _Message = string.Empty;
        //    CartonNo = 0;
        //    FolderNo = 0;
        //    FormNo = 0;
        //    try
        //    {
        //        using (KSPLDataContext _DataContext = new KSPLDataContext())
        //        {
        //            objDumpDetails = _DataContext.STP_Receipt_GetDumpDetailsOnCafBarcode(CafBarcode, UserID, ref CartonNo, ref FolderNo, ref FormNo, ref returnStatus, ref _Message).FirstOrDefault();
        //        }
        //        return objDumpDetails;
        //    }
        //    catch (Exception)
        //    {
        //        return objDumpDetails;

        //    }
        //}

        //public List<STP_Receipt_GetDumpDetailsOnMobileNoResult> GetDumpDetailsOnMobileNo(long MobileNo, out string _Message)
        //{
        //    List<STP_Receipt_GetDumpDetailsOnMobileNoResult> objDumpDetails = new List<STP_Receipt_GetDumpDetailsOnMobileNoResult>();
        //    _Message = string.Empty;
        //    try
        //    {

        //        using (KSPLDataContext _DataContext = new KSPLDataContext())
        //        {
        //            objDumpDetails = _DataContext.STP_Receipt_GetDumpDetailsOnMobileNo(MobileNo).ToList();


        //            if (objDumpDetails.Count == 0)
        //            {
        //                _Message = "Record is not found";
        //            }
        //            else if (objDumpDetails.Where(a => a.IsWarehouseDone == true).ToList().Count == objDumpDetails.Count)
        //            {
        //                _Message = "Receipt is already done";
        //                objDumpDetails = new List<STP_Receipt_GetDumpDetailsOnMobileNoResult>();
        //            }
        //            else
        //            {
        //                objDumpDetails = objDumpDetails.Where(a => a.IsWarehouseDone == false).ToList();
        //            }

        //            //if (objDumpDetails.Count == 0)
        //            //{
        //            //    _Message = "record is not found";
        //            //}
        //        }
        //        return objDumpDetails;
        //    }
        //    catch (Exception ex)
        //    {
        //        return objDumpDetails;

        //    }
        //}













    }
}