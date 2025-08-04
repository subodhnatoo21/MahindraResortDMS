// ***********************************************************************
// Assembly         : KSPLDataManager
// Author           : Ganesh
// Created          : 08-10-2016
//
// Last Modified By : Ganesh
// Last Modified On : 09-07-2016
// ***********************************************************************
// <copyright file="DL_Reports.cs" company="">
//     Copyright ©  2015
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace KSPLDataManager.DataLayer
{
    /// <summary>
    /// Class DL_Reports.
    /// </summary>
    public class DL_Reports
    {


        /// <summary>
        /// Added by : Ganesh
        /// Added on : 07-Jul-2018
        /// Gets inward report.
        /// </summary>
        /// <param name="fromDate">From date.</param>
        /// <param name="toDate">To date.</param>
        /// <param name="_message">The message.</param>
        /// <returns>List&lt;STP_Reports_InwardReportResult&gt;.</returns>
        public List<STP_Reports_InwardReportResult> GetInwardReport(DateTime fromDate, DateTime toDate, out string _message)
        {
            using (KSPLDataContext _dataContext = new KSPLDataContext())
            {
                List<STP_Reports_InwardReportResult> _data = new List<STP_Reports_InwardReportResult>();
                _message = string.Empty;
                try
                {
                    _data = _dataContext.STP_Reports_InwardReport(fromDate, toDate).ToList();
                    if (_data.Count <= 0)
                        _message = "No Records Found";

                    return _data;
                }
                catch (Exception ex)
                {
                    _message = ex.Message;
                    return null;
                }
            }
        }

        /// <summary>
        /// Added by : Subodh
        /// Added on : 07-Jul-2018
        /// Gets Segregation report.
        /// </summary>
        /// <param name="fromDate">From date.</param>
        /// <param name="toDate">To date.</param>
        /// <param name="_message">The message.</param>
        /// <returns>List&lt;STP_Reports_SegregationReport&gt;.</returns>
        public List<STP_Reports_SegregationReportResult> GetSegregationReport(DateTime fromDate, DateTime toDate, out string _message)
        {
            using (KSPLDataContext _dataContext = new KSPLDataContext())
            {
                List<STP_Reports_SegregationReportResult> _data = new List<STP_Reports_SegregationReportResult>();
                _message = string.Empty;
                try
                {
                    _data = _dataContext.STP_Reports_SegregationReport(fromDate, toDate).ToList();
                    if (_data.Count <= 0)
                        _message = "No Records Found";

                    return _data;
                }
                catch (Exception ex)
                {
                    _message = ex.Message;
                    return null;
                }
            }
        }

        /// <summary>
        /// Added by : Subodh
        /// Added on : 07-Jul-2018
        /// Gets Missing report.
        /// </summary>
        /// <param name="fromDate">From date.</param>
        /// <param name="toDate">To date.</param>
        /// <param name="_message">The message.</param>
        /// <returns>List&lt;STP_Reports_MissingReport&gt;.</returns>
        public List<STP_Reports_MissingReportResult> GetMissingReport(DateTime fromDate, DateTime toDate, out string _message)
        {
            using (KSPLDataContext _dataContext = new KSPLDataContext())
            {
                List<STP_Reports_MissingReportResult> _data = new List<STP_Reports_MissingReportResult>();
                _message = string.Empty;
                try
                {
                    _data = _dataContext.STP_Reports_MissingReport(fromDate, toDate).ToList();
                    if (_data.Count <= 0)
                        _message = "No Records Found";

                    return _data;
                }
                catch (Exception ex)
                {
                    _message = ex.Message;
                    return null;
                }
            }
        }

        /// <summary>
        /// Added by : Subodh
        /// Added on : 19-Jul-2018
        /// Gets Warehouse Receipt report.
        /// </summary>
        /// <param name="fromDate">From date.</param>
        /// <param name="toDate">To date.</param>
        /// <param name="_message">The message.</param>
        /// <returns>List&lt;STP_Reports_MissingReport&gt;.</returns>
        public List<STP_Reports_WarehouseReportResult> GetWarehouseReceiptReport(DateTime fromDate, DateTime toDate, int CAFStatusID, out string _message)
        {
            using (KSPLDataContext _dataContext = new KSPLDataContext())
            {
                List<STP_Reports_WarehouseReportResult> _data = new List<STP_Reports_WarehouseReportResult>();
                _message = string.Empty;
                try
                {
                    _data = _dataContext.STP_Reports_WarehouseReport(fromDate, toDate, CAFStatusID).ToList();
                    if (_data.Count <= 0)
                        _message = "No Records Found";

                    return _data;
                }
                catch (Exception ex)
                {
                    _message = ex.Message;
                    return null;
                }
            }
        }

        public List<STP_Reports_WarehouseManualReportResult> GetWarehouseManualReceiptReport(DateTime fromDate, DateTime toDate, int CAFStatusID, out string _message)
        {
            using(KSPLDataContext _dataContext = new KSPLDataContext())
            {
                List<STP_Reports_WarehouseManualReportResult> _data = new List<STP_Reports_WarehouseManualReportResult>();
                _message = string.Empty;
                try
                {
                    _data = _dataContext.STP_Reports_WarehouseManualReport(fromDate, toDate, CAFStatusID).ToList();
                    if(_data.Count <= 0)
                        _message = "No Records Found";

                    return _data;
                }
                catch(Exception ex)
                {
                    _message = ex.Message;
                    return null;
                }
            }
        }

        /// <summary>
        /// Added by : Ganesh
        /// Added on : 23-Jul-2018
        /// Gets Incomplete Carton report.
        /// </summary>
        /// <param name="fromDate">From date.</param>
        /// <param name="toDate">To date.</param>
        /// <param name="_message">The message.</param>
        /// <returns>List&lt;STP_Reports_IncompleteCartonReport&gt;.</returns>
        public List<STP_Reports_IncompleteCartonReportResult> GetIncompleteCartonReport( out string _message)
        {
            using (KSPLDataContext _dataContext = new KSPLDataContext())
            {
                List<STP_Reports_IncompleteCartonReportResult> _data = new List<STP_Reports_IncompleteCartonReportResult>();
                _message = string.Empty;
                try
                {
                    _data = _dataContext.STP_Reports_IncompleteCartonReport().ToList();
                    if (_data.Count <= 0)
                        _message = "No Records Found";

                    return _data;
                }
                catch (Exception ex)
                {
                    _message = ex.Message;
                    return null;
                }
            }
        }



        /// <summary>
        /// Added by : Ganesh
        /// Added on : 23-Jul-2018
        /// Gets Complete Carton report.
        /// </summary>
        /// <param name="fromDate">From date.</param>
        /// <param name="toDate">To date.</param>
        /// <param name="_message">The message.</param>
        /// <returns>List&lt;STP_Reports_CompleteCartonReport&gt;.</returns>
        public List<STP_Reports_CompleteCartonReportResult> GetCompleteCartonReport(DateTime fromDate, DateTime toDate, out string _message)
        {
            using (KSPLDataContext _dataContext = new KSPLDataContext())
            {
                List<STP_Reports_CompleteCartonReportResult> _data = new List<STP_Reports_CompleteCartonReportResult>();
                _message = string.Empty;
                try
                {
                    _data = _dataContext.STP_Reports_CompleteCartonReport(fromDate, toDate).ToList();
                    if (_data.Count <= 0)
                        _message = "No Records Found";

                    return _data;
                }
                catch (Exception ex)
                {
                    _message = ex.Message;
                    return null;
                }
            }
        }


        /// <summary>
        /// Added by : Ganesh
        /// Added on : 23-Jul-2018
        /// Get Hourly Productivity Receipt Report
        /// </summary>
        /// <param name="fromDate">Selected date.</param>
        /// <param name="_message">The message.</param>
        /// <returns>List&lt;STP_Reports_GetHourlyProductivityReceiptReport&gt;.</returns>
        public List<STP_Reports_GetHourlyProductivityReceiptReportResult> GetHourlyProductivityReceiptReport(DateTime selectedDate, out string _message)
        {
            using (KSPLDataContext _dataContext = new KSPLDataContext())
            {
                List<STP_Reports_GetHourlyProductivityReceiptReportResult> _data = new List<STP_Reports_GetHourlyProductivityReceiptReportResult>();
                _message = string.Empty;
                try
                {
                    _data = _dataContext.STP_Reports_GetHourlyProductivityReceiptReport(selectedDate).ToList();
                    if (_data.Count <= 0)
                        _message = "No Records Found";

                    return _data;
                }
                catch (Exception ex)
                {
                    _message = ex.Message;
                    return null;
                }
            }
        }

        public List<tblCAFStatus> GetAllCAFStatus()
        {
            List<tblCAFStatus> lstCAFStatusMaster = new List<tblCAFStatus>();
            try
            {
                using (KSPLDataContext _DataContext = new KSPLDataContext())
                {

                    lstCAFStatusMaster = (from a in _DataContext.tblCAFStatus
                                       where a.Active == true
                                       orderby a.CAFStatusID ascending
                                       select a).ToList();

                    return lstCAFStatusMaster;
                }
            }
            catch (Exception ex)
            {
                return lstCAFStatusMaster;
            }
        }


        /// <summary>
        /// Added by : Subodh
        /// Added on : 18-Aug-2018
        /// Gets Retrieval report.
        /// </summary>
        /// <param name="fromDate">From date.</param>
        /// <param name="toDate">To date.</param>
        /// <param name="_message">The message.</param>
        /// <returns>List&lt;STP_Reports_RetrievalReport&gt;.</returns>
        public List<STP_Reports_RetrievalReportResult> GetRetrievalReport(DateTime fromDate, DateTime toDate, out string _message)
        {
            using (KSPLDataContext _dataContext = new KSPLDataContext())
            {
                List<STP_Reports_RetrievalReportResult> _data = new List<STP_Reports_RetrievalReportResult>();
                _message = string.Empty;
                try
                {
                    _data = _dataContext.STP_Reports_RetrievalReport(fromDate, toDate).ToList();
                    if (_data.Count <= 0)
                        _message = "No Records Found";

                    return _data;
                }
                catch (Exception ex)
                {
                    _message = ex.Message;
                    return null;
                }
            }
        }

        /// <summary>
        /// Added by : Subodh
        /// Added on : 20-Aug-2018
        /// Gets Retrieval Receipt Pending report.
        /// </summary>
        /// <param name="fromDate">From date.</param>
        /// <param name="toDate">To date.</param>
        /// <param name="_message">The message.</param>
        /// <returns>List&lt;STP_Reports_RetrievalReport&gt;.</returns>
        public List<STP_Reports_RetrievalReceiptPendingReportResult> GetRetrievalReceiptPendingReport(DateTime fromDate, DateTime toDate, out string _message)
        {
            using (KSPLDataContext _dataContext = new KSPLDataContext())
            {
                List<STP_Reports_RetrievalReceiptPendingReportResult> _data = new List<STP_Reports_RetrievalReceiptPendingReportResult>();
                _message = string.Empty;
                try
                {
                    _data = _dataContext.STP_Reports_RetrievalReceiptPendingReport(fromDate, toDate).ToList();
                    if (_data.Count <= 0)
                        _message = "No Records Found";

                    return _data;
                }
                catch (Exception ex)
                {
                    _message = ex.Message;
                    return null;
                }
            }
        }
    }
}