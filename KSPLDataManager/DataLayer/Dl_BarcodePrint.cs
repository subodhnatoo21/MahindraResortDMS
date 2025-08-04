using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace KSPLDataManager.DataLayer
{
    public class Dl_BarcodePrint
    {
        /// <summary>
        /// Update BarcodeFlag to True
        /// </summary>
        /// <param name="count">No. of FolderNo.</param>
        /// <param name="tblobj">Object of tblReceiptBox</param>


        public List<STP_BarcodePrinting_GetPrintOutDetailsOnCartonAgencyResult> GetRecordsforPrinting(string CartonNo, int? AgencyID, string WHName, string BoxCategory, long? LoginID, int? roleId, out string _strPrintCartons, out string _message)
        {
            using (KSPLDataContext _dataContext = new KSPLDataContext())
            {
                _message = string.Empty;
                _strPrintCartons = string.Empty;
                string strPrintCartons = string.Empty;
                int? retunStatus = null;
                List<STP_BarcodePrinting_GetPrintOutDetailsOnCartonAgencyResult> _data = new List<STP_BarcodePrinting_GetPrintOutDetailsOnCartonAgencyResult>();
                try
                {
                    CartonNo = CartonNo.Replace("\n", "").Replace("\r", "");
                    _data = _dataContext.STP_BarcodePrinting_GetPrintOutDetailsOnCartonAgency(CartonNo, AgencyID, WHName, BoxCategory, LoginID, ref _message, ref retunStatus).ToList();

                    if (roleId != 1)
                    {
                        if (_data.Count > 0)
                        {
                            var lstPrint = _data.Where(a => a.PrintFlag == 1).Select(a => a.CartonNo).Distinct().ToList();
                            var lstAll = _data.Select(a => a.CartonNo).Distinct().ToList();
                            foreach (var str in lstPrint)
                            {
                                strPrintCartons += str + ",";
                            }
                            _strPrintCartons = strPrintCartons;
                            if (lstPrint.Count != lstAll.Count)
                            {
                                _data = _data.Where(a => a.PrintFlag == 0).ToList();
                            }
                        }
                    }


                    if (_data.Count <= 0)
                        _message = "Carton number is not found";

                    return _data;
                }
                catch (Exception ex)
                {
                    _message = ex.Message;
                    return null;
                }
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

        public bool UpdatePrintingFlag(string CartonNo, int? AgencyID, string WHName, string BoxCategory, long? LoginID, out string _message)
        {
            using (KSPLDataContext _dataContext = new KSPLDataContext())
            {
                _message = string.Empty;
                int? retunStatus = null;

                try
                {
                    CartonNo = CartonNo.Replace("\n", "").Replace("\r", "");
                    _dataContext.STP_BarcodePrinting_UpdatePrintingFlag(CartonNo, AgencyID, WHName, BoxCategory, LoginID, ref _message, ref retunStatus);

                    return true;
                }
                catch (Exception ex)
                {
                    _message = ex.Message;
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