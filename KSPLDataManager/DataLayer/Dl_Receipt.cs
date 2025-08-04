using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace KSPLDataManager.DataLayer
{
    public class Dl_Receipt
    {

        //Idea MP Churn
        public STP_Receipt_GetDumpDetailsOnCafBarcodeResult GetDumpDetailsOnCafBarcode(string CafBarcode, int? UserID, out long? CartonNo, out long? FolderNo, out long? FormNo, out int? returnStatus, out string _Message)
        {
            STP_Receipt_GetDumpDetailsOnCafBarcodeResult objDumpDetails = new STP_Receipt_GetDumpDetailsOnCafBarcodeResult();
            returnStatus = 0;
            _Message = string.Empty;
            CartonNo = 0;
            FolderNo = 0;
            FormNo = 0;
            try
            {
                using (KSPLDataContext _DataContext = new KSPLDataContext())
                {
                    objDumpDetails = _DataContext.STP_Receipt_GetDumpDetailsOnCafBarcode(CafBarcode, UserID, ref CartonNo, ref FolderNo, ref FormNo, ref returnStatus, ref _Message).FirstOrDefault();
                }
                return objDumpDetails;
            }
            catch (Exception)
            {
                return objDumpDetails;

            }
        }

        public List<STP_Receipt_GetDumpDetailsOnMobileNoResult> GetDumpDetailsOnMobileNo(long MobileNo, out string _Message)
        {
            List<STP_Receipt_GetDumpDetailsOnMobileNoResult> objDumpDetails = new List<STP_Receipt_GetDumpDetailsOnMobileNoResult>();
            _Message = string.Empty;
            try
            {

                using (KSPLDataContext _DataContext = new KSPLDataContext())
                {
                    objDumpDetails = _DataContext.STP_Receipt_GetDumpDetailsOnMobileNo(MobileNo).ToList();


                    if (objDumpDetails.Count == 0)
                    {
                        _Message = "Record is not found";
                    }
                    else if (objDumpDetails.Where(a => a.IsWarehouseDone == true).ToList().Count == objDumpDetails.Count)
                    {
                        _Message = "Receipt is already done";
                        objDumpDetails = new List<STP_Receipt_GetDumpDetailsOnMobileNoResult>();
                    }
                    else
                    {
                        objDumpDetails = objDumpDetails.Where(a => a.IsWarehouseDone == false).ToList();
                    }

                    //if (objDumpDetails.Count == 0)
                    //{
                    //    _Message = "record is not found";
                    //}
                }
                return objDumpDetails;
            }
            catch (Exception ex)
            {
                return objDumpDetails;

            }
        }


        public List<STP_Receipt_GetMultipleDumpDetailsOnCafBarcodeResult> GetMultipleDumpDetailsOnCafBarcode(string CafBarcode, int? UserID, out long? CartonNo, out long? FolderNo, out long? FormNo, out int? returnStatus, out string _Message)
        {
            List<STP_Receipt_GetMultipleDumpDetailsOnCafBarcodeResult> objDumpDetails = new List<STP_Receipt_GetMultipleDumpDetailsOnCafBarcodeResult>();
            returnStatus = 0;
            _Message = string.Empty;
            CartonNo = 0;
            FolderNo = 0;
            FormNo = 0;
            try
            {

                using (KSPLDataContext _DataContext = new KSPLDataContext())
                {
                    objDumpDetails = _DataContext.STP_Receipt_GetMultipleDumpDetailsOnCafBarcode(CafBarcode, UserID, ref CartonNo, ref FolderNo, ref FormNo, ref returnStatus, ref _Message).ToList();


                    if (objDumpDetails.Count == 0)
                    {
                        returnStatus = 2;
                        _Message = "Barcode is not found enter Mobile Number";
                    }
                    else if (objDumpDetails.Where(a => a.IsWarehouseDone == true).ToList().Count == objDumpDetails.Count)
                    {
                        returnStatus = 1;
                        _Message = "Receipt is already done";
                        objDumpDetails = new List<STP_Receipt_GetMultipleDumpDetailsOnCafBarcodeResult>();
                    }
                    else if (objDumpDetails.Where(a => a.IsSegregationDone == false).ToList().Count == objDumpDetails.Count)
                    {
                        returnStatus = 1;
                        _Message = "Segregation pending";
                        objDumpDetails = new List<STP_Receipt_GetMultipleDumpDetailsOnCafBarcodeResult>();
                    }
                    else
                    {
                        returnStatus = 0;
                        _Message = string.Empty;
                        objDumpDetails = objDumpDetails.Where(a => a.IsWarehouseDone == false && a.IsSegregationDone == true).ToList();
                    }
                }
                return objDumpDetails;
            }
            catch (Exception)
            {
                return objDumpDetails;
            }
        }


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

        public bool InsertIntotblWarehouseReceipt(int agencyId, int cafStatusId, long mobileNo, string cafBarcode, string customerName, int userId, long churnDumpId, long CartonNo,string CAFBarcodeEntryStatus, int Status, string RejectReasons, out string _Message, out int? returnStatus)
        {
            _Message = string.Empty;
            returnStatus = 0;
            try
            {
                using (KSPLDataContext _DataContext = new KSPLDataContext())
                {
                    _DataContext.STP_Insert_WarehouseReceipt(agencyId, cafStatusId, mobileNo, cafBarcode, customerName, userId, churnDumpId, CartonNo, CAFBarcodeEntryStatus, Status, RejectReasons, ref _Message, ref returnStatus);
                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public STP_Receipt_GetWarehouseCartonResult GetWarehouseCarton(string CafBarcode, long MobileNo, int? UserID)
        {
            STP_Receipt_GetWarehouseCartonResult objCarton = new STP_Receipt_GetWarehouseCartonResult();
            try
            {
                using (KSPLDataContext _DataContext = new KSPLDataContext())
                {
                    objCarton = _DataContext.STP_Receipt_GetWarehouseCarton(CafBarcode, MobileNo, UserID).FirstOrDefault();
                }
                return objCarton;
            }
            catch (Exception)
            {
                return objCarton;
            }
        }

        //get active carton no by userid and caf status
        public List<STP_Receipt_GetActiveCartonLisTOnUserIdResult> GetActiveWarehouseCartonListOnUserID(string CafBarcode, int? UserID, int? CAFStatusID)
        {
            List<STP_Receipt_GetActiveCartonLisTOnUserIdResult> objActiveCartons = new List<STP_Receipt_GetActiveCartonLisTOnUserIdResult>();
            try
            {
                using (KSPLDataContext _DataContext = new KSPLDataContext())
                {
                    objActiveCartons = _DataContext.STP_Receipt_GetActiveCartonLisTOnUserId(CafBarcode, UserID, CAFStatusID).ToList();
                }
                return objActiveCartons;
            }
            catch (Exception)
            {
                return objActiveCartons;
            }
        }

        public STP_Receipt_GetMaxActiveFolderFormNoOnCartonNoResult GetMaxActiveFolderFormNoOnCartonNo(long CartonNo, int? UserID, int? CAFStatusID)
        {
            STP_Receipt_GetMaxActiveFolderFormNoOnCartonNoResult objCartonDetails = new STP_Receipt_GetMaxActiveFolderFormNoOnCartonNoResult();
            try
            {
                using (KSPLDataContext _DataContext = new KSPLDataContext())
                {
                    objCartonDetails = _DataContext.STP_Receipt_GetMaxActiveFolderFormNoOnCartonNo(CartonNo, UserID, CAFStatusID).FirstOrDefault();
                }
                return objCartonDetails;
            }
            catch (Exception)
            {
                return objCartonDetails;
            }
        }

        public int GetUserwiseDailyProductivityCount(int UserId)
        {
            int productivityCount = 0;
            try
            {
                using (KSPLDataContext _DataContext = new KSPLDataContext())
                {
                    productivityCount = _DataContext.STP_Receipt_GetUserwiseDailyProductivityCount(UserId).Select(x => x.ProductivityCount).FirstOrDefault();
                }
                return productivityCount;
            }
            catch (Exception)
            {
                return productivityCount;
            }
        }

        public List<tblRejectReason> GetRejectReasons()
        {
            List<tblRejectReason> lstRejectReason = new List<tblRejectReason>();
            try
            {
                using (KSPLDataContext _DataContext = new KSPLDataContext())
                {

                    lstRejectReason = (from a in _DataContext.tblRejectReasons.Where(a => a.Active == true)select a).ToList();

                    return lstRejectReason;
                }
            }
            catch (Exception ex)
            {
                return lstRejectReason;
            }
        }

        public STP_Receipt_GetWarehouseCarton_ActiveResult GetWarehouseCarton_Active(string CafBarcode, long MobileNo, int? UserID,int cafStatusId)
        {
            STP_Receipt_GetWarehouseCarton_ActiveResult objCarton = new STP_Receipt_GetWarehouseCarton_ActiveResult();
            try
            {
                using (KSPLDataContext _DataContext = new KSPLDataContext())
                {
                    objCarton = _DataContext.STP_Receipt_GetWarehouseCarton_Active(CafBarcode, MobileNo, UserID, cafStatusId).FirstOrDefault();
                }
                return objCarton;
            }
            catch (Exception)
            {
                return objCarton;
            }
        }
    }
}