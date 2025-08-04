using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace KSPLDataManager.DataLayer
{
    public class Dl_Segregation
    {
        public int GetSegregationRecordCountOnCartonNo(string CartonNo, int AgencyId, string WHName, string BoxCategory, string Barcode, out string _Message, out int? returnStatus)
        {
            using (KSPLDataContext _DataContext = new KSPLDataContext())
            {
                returnStatus = 0;
                _Message = string.Empty;
                STP_Segregation_GetSegregationRecordCountOnCartonNoOrBarcodeResult lstSegregationRecordDetails = new STP_Segregation_GetSegregationRecordCountOnCartonNoOrBarcodeResult();
                try
                {
                    _DataContext.ObjectTrackingEnabled = false;

                    lstSegregationRecordDetails = _DataContext.STP_Segregation_GetSegregationRecordCountOnCartonNoOrBarcode(CartonNo, AgencyId, WHName, BoxCategory, Barcode, ref _Message, ref returnStatus).FirstOrDefault();
                    if (returnStatus != 1)
                    {
                        _Message = "Inward is pending";
                    }
                    return Convert.ToInt32(lstSegregationRecordDetails.SegregationRecordCount);
                }
                catch (Exception ex)
                {
                    return Convert.ToInt32(lstSegregationRecordDetails.SegregationRecordCount);
                }
            }
        }

        public bool UpdateSegregationFlag(string CartonNo, int AgencyId, string WHName, string BoxCategory, string Barcode, long SegregationDoneBy, out string _Message)
        {
            using (KSPLDataContext _DataContext = new KSPLDataContext())
            {
                int? returnStatus = 0;
                _Message = string.Empty;
                try
                {
                    _DataContext.STP_Segregation_UpdateSegregationFlag(CartonNo, AgencyId, WHName, BoxCategory, Barcode, SegregationDoneBy, ref _Message, ref returnStatus);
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

        public List<tblWHType> GetAllWHNames(int AgencyId)
        {
            KSPLDataContext _DataContext = null;
            try
            {
                _DataContext = new KSPLDataContext();
                var Object = (from a in _DataContext.tblWHTypes
                              where a.Active == true && a.AgencyId == AgencyId
                              orderby a.WHName ascending
                              select a).ToList();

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

        public List<tblBoxCategory> GetAllBoxCategory(int WHNameId)
        {
            KSPLDataContext _DataContext = null;
            try
            {
                _DataContext = new KSPLDataContext();
                var Object = (from a in _DataContext.tblBoxCategories
                              where a.WHNameId == WHNameId
                              select a).ToList();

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
    }
}