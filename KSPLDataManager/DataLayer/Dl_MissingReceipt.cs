using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace KSPLDataManager.DataLayer
{
    public class Dl_MissingReceipt
    {

        //Idea MP Churn
        public STP_MissingReceipt_GetCAFDetailsCafBarcodeResult GetCAFDetailsOnCafBarcode(string CafBarcode, out int? returnStatus, out string _Message)
        {
            STP_MissingReceipt_GetCAFDetailsCafBarcodeResult objCAFDetails = new STP_MissingReceipt_GetCAFDetailsCafBarcodeResult();
            returnStatus = 0;
            _Message = string.Empty;
            try
            {
                using (KSPLDataContext _DataContext = new KSPLDataContext())
                {
                    objCAFDetails = _DataContext.STP_MissingReceipt_GetCAFDetailsCafBarcode(CafBarcode, ref returnStatus, ref _Message).FirstOrDefault();
                }
                return objCAFDetails;
            }
            catch (Exception)
            {
                return objCAFDetails;

            }
        }

        public List<STP_MissingReceipt_GetCAFDetailsOnMobileNoResult> GetCAFDetailsOnMobileNo(long MobileNo, out int? returnStatus, out string _Message)
        {
            List<STP_MissingReceipt_GetCAFDetailsOnMobileNoResult> objDumpDetails = new List<STP_MissingReceipt_GetCAFDetailsOnMobileNoResult>();
            _Message = string.Empty;
            returnStatus = 0;
            try
            {

                using (KSPLDataContext _DataContext = new KSPLDataContext())
                {
                    objDumpDetails = _DataContext.STP_MissingReceipt_GetCAFDetailsOnMobileNo(MobileNo, ref returnStatus, ref _Message).ToList();
                    //if (objDumpDetails.Count == 0)
                    //{
                    //    _Message = "Record not found";
                    //}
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

        public bool UpdateMissingFlag(long inwardId, long MissingEntryDoneBy, out string _Message)
        {
            using (KSPLDataContext _DataContext = new KSPLDataContext())
            {
                int? returnStatus = 0;
                _Message = string.Empty;
                try
                {
                    _DataContext.STP_MissingReceipt_UpdateMissingFlag(inwardId, MissingEntryDoneBy, ref _Message, ref returnStatus);
                    if (returnStatus == 1)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                }
                catch (Exception ex)
                {
                    return false;
                }
            }
        }

    }
}