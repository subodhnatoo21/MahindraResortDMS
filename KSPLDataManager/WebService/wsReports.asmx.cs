// ***********************************************************************
// Assembly         : KSPLDataManager
// Author           : Ganesh
// Created          : 08-10-2016
//
// Last Modified By : Ganesh
// Last Modified On : 09-07-2016
// ***********************************************************************
// <copyright file="wsReports.asmx.cs" company="">
//     Copyright ©  2015
// </copyright>
// <summary></summary>
// ***********************************************************************
using KSPLDataManager.DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace KSPLDataManager.WebService
{
    /// <summary>
    /// Summary description for wsReports
    /// </summary>
    /// <seealso cref="System.Web.Services.WebService" />
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class wsReports : System.Web.Services.WebService
    {
        /// <summary>
        /// The dl
        /// </summary>
        DL_Reports dl = new DL_Reports();

        /// <summary>
        /// Gets the server date.
        /// </summary>
        /// <returns>DateTime.</returns>
        [WebMethod]
        public DateTime GetServerDate()
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            return _DataContext.GetSystemDate();
        }

        /// <summary>
        /// Gets Inward Report
        /// </summary>
        /// <param name="fromDate">From date.</param>
        /// <param name="toDate">To date.</param>
        /// <param name="_message">The message.</param>
        [WebMethod]
        public List<STP_Reports_InwardReportResult> GetInwardReport(DateTime fromDate, DateTime toDate, out string _message)
        {
            return dl.GetInwardReport(fromDate, toDate, out _message);
        }


        /// <summary>
        /// Gets Segregation Report
        /// </summary>
        /// <param name="fromDate">From date.</param>
        /// <param name="toDate">To date.</param>
        /// <param name="_message">The message.</param>
        [WebMethod]
        public List<STP_Reports_SegregationReportResult> GetSegregationReport(DateTime fromDate, DateTime toDate, out string _message)
        {
            return dl.GetSegregationReport(fromDate, toDate, out _message);
        }

        /// <summary>
        /// Gets Missing Report
        /// </summary>
        /// <param name="fromDate">From date.</param>
        /// <param name="toDate">To date.</param>
        /// <param name="_message">The message.</param>
        [WebMethod]
        public List<STP_Reports_MissingReportResult> GetMissingReport(DateTime fromDate, DateTime toDate, out string _message)
        {
            return dl.GetMissingReport(fromDate, toDate, out _message);
        }

        /// <summary>
        /// Gets Warehouse Receipt Report
        /// </summary>
        /// <param name="fromDate">From date.</param>
        /// <param name="toDate">To date.</param>
        ///  <param name="CAFStatusID">CAFStatusID.</param>
        /// <param name="_message">The message.</param>
        [WebMethod]
        public List<STP_Reports_WarehouseReportResult> GetWarehouseReceiptReport(DateTime fromDate, DateTime toDate, int CAFStatusID, out string _message)
        {
            return dl.GetWarehouseReceiptReport(fromDate, toDate, CAFStatusID, out _message);
        }

        [WebMethod]
        public List<STP_Reports_WarehouseManualReportResult> GetWarehouseManualReceiptReport(DateTime fromDate, DateTime toDate, int CAFStatusID, out string _message)
        {
            return dl.GetWarehouseManualReceiptReport(fromDate, toDate, CAFStatusID, out _message);
        }
        [WebMethod]
        public List<STP_Reports_IncompleteCartonReportResult> GetIncompleteCartonReport(out string _message)
        {
            return dl.GetIncompleteCartonReport(out _message);
        }

        [WebMethod]
        public List<STP_Reports_CompleteCartonReportResult> GetCompleteCartonReport(DateTime fromDate, DateTime toDate, out string _message)
        {
            return dl.GetCompleteCartonReport(fromDate, toDate, out _message);
        }

        [WebMethod]
        public List<STP_Reports_GetHourlyProductivityReceiptReportResult> GetHourlyProductivityReceiptReport(DateTime selectedDate, out string _message)
        {
            return dl.GetHourlyProductivityReceiptReport(selectedDate, out _message);
        }

        [WebMethod]
        public List<tblCAFStatus> GetAllCAFStatus()
        {
            return dl.GetAllCAFStatus();
        }

        [WebMethod]
        public List<STP_Reports_RetrievalReportResult> GetRetrievalReport(DateTime fromDate, DateTime toDate, out string _message)
        {
            return dl.GetRetrievalReport(fromDate, toDate, out _message);
        }

        [WebMethod]
        public List<STP_Reports_RetrievalReceiptPendingReportResult> GetRetrievalReceiptPendingReport(DateTime fromDate, DateTime toDate, out string _message)
        {
            return dl.GetRetrievalReceiptPendingReport(fromDate, toDate, out _message);
        }
    }
}
