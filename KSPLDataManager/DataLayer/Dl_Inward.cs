using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace KSPLDataManager.DataLayer
{ 
    public class Dl_Inward
    {
        public List<STP_Inward_GetDumpDetailsOnCartonNoResult> GetChurnDumpDetails(string CartonNo, int AgencyId, out string _Message)
        {
            using (KSPLDataContext _DataContext = new KSPLDataContext())
            {
                int? returnStatus = 0;
                _Message = string.Empty;
                List<STP_Inward_GetDumpDetailsOnCartonNoResult> lstChurnDumpDetails = new List<STP_Inward_GetDumpDetailsOnCartonNoResult>();
                try
                {
                    lstChurnDumpDetails = _DataContext.STP_Inward_GetDumpDetailsOnCartonNo(CartonNo, AgencyId, ref _Message, ref returnStatus).ToList();
                    if (returnStatus != 1)
                    {
                        _Message = "Carton number is not found";
                    }
                    return lstChurnDumpDetails;
                }
                catch (Exception ex)
                {
                    return lstChurnDumpDetails;
                }
            }
        }

        public bool UpdateInwardFlag(string CartonNo, int AgencyId, long InwardDoneBy, string WHName, string BoxCategory, out string _Message, out int? returnStatus)
        {
            using (KSPLDataContext _DataContext = new KSPLDataContext())
            {
                returnStatus = 0;
                _Message = string.Empty;
                try
                {
                    _DataContext.STP_Inward_UpdateInwardFlag(CartonNo, AgencyId, WHName, InwardDoneBy, BoxCategory, ref _Message, ref returnStatus);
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

        public int GetInwardRecordCountOnCartonNo(string CartonNo, int AgencyId, string WHName,string BoxCategory, out string _Message)
        {
            using (KSPLDataContext _DataContext = new KSPLDataContext())
            {
                int? returnStatus = 0;
                int? inwardRecordCount = 0;
                _Message = string.Empty;
                //STP_Inward_GetInwardRecordCountOnCartonNoResult lstInwardRecordDetails = new STP_Inward_GetInwardRecordCountOnCartonNoResult();
                try
                {
                    _DataContext.ObjectTrackingEnabled = false;

                    _DataContext.STP_Inward_GetInwardRecordCountOnCartonNo(CartonNo, AgencyId, WHName,BoxCategory, ref _Message, ref returnStatus, ref inwardRecordCount);
                    if (returnStatus != 1)
                    {
                        _Message = "Carton number is not found";
                    }
                    return Convert.ToInt32(inwardRecordCount);
                }
                catch (Exception ex)
                {
                    return Convert.ToInt32(inwardRecordCount);
                }
            }
        }

        public bool CheckIsInwardAlreadyDone(string CartonNo, int AgencyId, string WHName,string BoxCategory, out string _Message)
        {
            using (KSPLDataContext _DataContext = new KSPLDataContext())
            {
                int? returnStatus = 0;
                int? inwardRecordCount = 0;
                _Message = string.Empty;
                //STP_Inward_GetInwardRecordCountOnCartonNoResult lstInwardRecordDetails = new STP_Inward_GetInwardRecordCountOnCartonNoResult();
                try
                {
                    _DataContext.ObjectTrackingEnabled = false;

                    _DataContext.STP_Inward_GetInwardRecordCountOnCartonNo(CartonNo, AgencyId, WHName,BoxCategory, ref _Message, ref returnStatus, ref inwardRecordCount);
                    if (returnStatus == 1)
                    {
                        return false;
                    }
                    return true;
                }
                catch (Exception ex)
                {
                    _Message = ex.Message.ToString();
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