using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;


namespace KSPLDataManager.DataLayer
{
    /// <summary>
    /// Class DL_RetrivedReceipt.
    /// </summary>
    public class DL_RetrivedReceipt
    {
        /// <summary>
        /// Gets the retrived mobile caf details.
        /// </summary>
        /// <param name="MobileNo">The mobile no.</param>
        /// <param name="CAFNo">The caf no.</param>
        /// <param name="_CartonNo">The carton no.</param>
        /// <param name="_FolderNo">The folder no.</param>
        /// <param name="_FormNo">The form no.</param>
        /// <param name="_Conditon">The conditon.</param>
        /// <param name="Message">The message.</param>
        /// <returns>STP_Get_RetrivedMobileCAF_DetailsResult.</returns>
        public STP_Get_RetrivedMobileCAF_DetailsResult Get_RetrivedMobileCAF_Details(long? MobileNo, string CAFBarcode, byte? _Conditon, out string Message)
        {
            using (KSPLDataContext _DataContext = new KSPLDataContext())
            {
                try
                {
                    STP_Get_RetrivedMobileCAF_DetailsResult STP_obj = _DataContext.STP_Get_RetrivedMobileCAF_Details(MobileNo, CAFBarcode, _Conditon).FirstOrDefault();
                    if (STP_obj == null)
                    {
                        Message = "Retrieval is pending.";
                        return null;
                    }
                    else
                    {
                        if (STP_obj.Received == 0)
                        {
                            Message = "";
                            return STP_obj;
                        }
                        else
                        {
                            Message = "This number is already Received";
                            return null;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Message = ex.ToString();
                    return null;
                }
            }
        }

        ////public STP_Get_RetrivedMobileCAF_DetailsByWareHouseBarcodeResult Get_RetrivedMobileCAF_DetailsByWareHouseBarcode(string _CartonNo, long _FolderNo, long _FormNo, out string Message)
        ////{
        ////    KSPLDataContext _DataContext = new KSPLDataContext();
        ////    try
        ////    {
        ////        STP_Get_RetrivedMobileCAF_DetailsByWareHouseBarcodeResult STP_obj = _DataContext.STP_Get_RetrivedMobileCAF_DetailsByWareHouseBarcode(_CartonNo, _FolderNo, _FormNo).FirstOrDefault();
        ////        if (STP_obj == null)
        ////        {
        ////            Message = "No record found against Mobile CAF No.";
        ////            return null;
        ////        }
        ////        else
        ////        {
        ////            if (STP_obj.RetrivedFlag == 1)
        ////            {
        ////                Message = "";
        ////                return STP_obj;
        ////            }
        ////            else
        ////            {
        ////                Message = "This Mobile CAF No. is already received";
        ////                return null;
        ////            }
        ////        }
        ////    }
        ////    catch (Exception ex)
        ////    {
        ////        Message = ex.ToString();
        ////        return null;
        ////    }
        ////    finally
        ////    {
        ////        _DataContext = null;
        ////    }
        ////}

        ///// <summary>
        ///// Gets the allopen box.
        ///// </summary>
        ///// <returns>List&lt;V_RetrivedBox&gt;.</returns>
        public List<V_RetrivedBox> GetAllopenBox()
        {
            using (KSPLDataContext _DataContext = new KSPLDataContext())
            {
                try
                {
                    var query = (from a in _DataContext.V_RetrivedBoxes
                                 where (a.Active == 1) && (a.Status == "Retrived" || a.Status == null)
                                 orderby a.CartonNo, a.FolderNo
                                 select a).ToList();
                    return query;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        ///// <summary>
        ///// Checks the folder is open.
        ///// </summary>
        ///// <param name="CartonNo">The carton no.</param>
        ///// <param name="FolderNo">The folder no.</param>
        ///// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public bool CheckFolderIsOpen(long CartonNo, long FolderNo)
        {
            using (KSPLDataContext _DataContext = new KSPLDataContext())
            {
                try
                {
                    int Count = (from a in _DataContext.tblRetrivedBoxes
                                 where a.FolderNo == FolderNo && a.CartonNo == CartonNo && a.Active == 0
                                 select a
                                   ).Count();
                    if (Count > 0)
                    { return true; }
                    else
                        return false;
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
        }

        ///// <summary>
        ///// Updates the folder no record.
        ///// </summary>
        ///// <param name="obj">The object.</param>
        ///// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public bool UpdateFolderNORecord(tblRetrivedBox obj)
        {
            using (KSPLDataContext _DataContext = new KSPLDataContext())
            {
                try
                {
                    tblRetrivedBox rbox = (from a in _DataContext.tblRetrivedBoxes
                                           where a.CartonNo == obj.CartonNo
                                           && a.FolderNo == obj.FolderNo
                                           select a).SingleOrDefault();
                    rbox.Active = obj.Active;
                    if (obj.Active == 0)
                        rbox.Status = obj.Status;
                    else
                        rbox.Status = null;
                    if (obj.FormNo != null)
                        rbox.FormNo = obj.FormNo;
                    //rbox.FormNo = obj.FormNo == null ? 0 : obj.FormNo;
                    _DataContext.SubmitChanges();
                    return true;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        ///// <summary>
        ///// Gets the maximum form no against folder no.
        ///// </summary>
        ///// <param name="folderno">The folderno.</param>
        ///// <param name="cartonno">The cartonno.</param>
        ///// <returns>System.Int64.</returns>
        public long GetMaxFormNoAgainstFolderNo(long folderno, long cartonno)
        {
            using (KSPLDataContext _DataContext = new KSPLDataContext())
            {
                try
                {
                    var IDtoReturn = ((from a in _DataContext.tblRetrivedBoxes
                                       where a.FolderNo == folderno && a.CartonNo == cartonno
                                       select a)).FirstOrDefault();

                    return Convert.ToInt64(IDtoReturn.FormNo);
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
        }

        ///// <summary>
        ///// Updates the receods in retrived and receipt.
        ///// </summary>
        ///// <param name="objSTP">The object STP.</param>
        ///// <param name="Message">The message.</param>
        ///// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public bool UpdateReceodsInRetrivedAndReceipt(STP_Get_RetrivedMobileCAF_DetailsResult objSTP, out string Message)
        {
            using (KSPLDataContext _DataContext = new KSPLDataContext())
            {
                byte? Duplicateflag = null;
                try
                {
                    _DataContext.STP_CheckDuplicateCartonFolderFrom_whileRetivalReceipt(objSTP.ReceivedCartonNo, objSTP.ReceivedFolderNo, objSTP.ReceivedFormNo, ref Duplicateflag);
                    if (Duplicateflag == 1)
                    {
                        Message = "Retrieval Receipt is already done for this Carton, Folder, From No.";
                        return false;
                    }
                    else
                    {
                        _DataContext.STP_UpdateRetrievalReceipt(objSTP.RetrivedID, objSTP.WarehouseID, objSTP.ReceivedCartonNo, objSTP.ReceivedFolderNo, objSTP.ReceivedFormNo, objSTP.ReceivedBy);
                        Message = "Records saved successfully";
                        return true;
                    }
                }
                catch (Exception ex)
                {
                    Message = "Unable to saved the records";
                    return false;
                }
            }
        }

        ///// <summary>
        ///// Gets all region.
        ///// </summary>
        ///// <returns>List&lt;tblRegionMaster&gt;.</returns>
        //public List<tblRegionMaster> GetAllRegion()
        //{
        //    using (KSPLDataContext _DataContext = new KSPLDataContext())
        //    {
        //    try
        //    {
        //        var regionObject = (from region in _DataContext.tblRegionMasters
        //                            where region.Active == true
        //                            orderby region.RegionName ascending
        //                            select region
        //                          ).ToList();

        //        return regionObject;
        //    }
        //    catch (Exception ex)
        //    {
        //        // Insert Error Log
        //        _DataContext.STP_InsertErrorLogs(Global.DL.DL_RetrivedReceipt.ToString(), "GetAllRegion", Global.DBObject.LINQ.ToString(), null, ex.Message.ToString());
        //        return null;
        //    }
        //    }
        //}


        ///// <summary>
        ///// Gets the mobile details from receipt with not retrivedby folder no.
        ///// </summary>
        ///// <param name="_MobileNo">The _ mobile no.</param>
        ///// <param name="_FolderNo">The _ folder no.</param>
        ///// <param name="_regionid">The _regionid.</param>
        ///// <param name="Message">The message.</param>
        ///// <returns>List&lt;V_WarehouseRetrival&gt;.</returns>
        //public List<V_WarehouseRetrival> GetMobileDetailsFromReceiptWithNotRetrivedbyFolderNo(long _MobileNo, long _FolderNo, long _regionid, out string Message)
        //{
        //    using (KSPLDataContext _DataContext = new KSPLDataContext())
        //    {
        //    Message = string.Empty;
        //    try
        //    {
        //        List<V_WarehouseRetrival> ListToReturn = (from a in _DataContext.V_WarehouseRetrivals
        //                                                  where a.MobileNo == _MobileNo // && a.RegionID == _regionid
        //                                                  && a.FolderNo == _FolderNo
        //                                                  select a).ToList();

        //        if (ListToReturn.Count == 0)
        //        {
        //            tblWareHouseReceipt obj = new tblWareHouseReceipt();
        //            obj = (from a in _DataContext.tblWareHouseReceipts
        //                   where a.MobileNo == _MobileNo
        //                   && a.FolderNo == _FolderNo
        //                   && a.Active == true
        //                   select a).FirstOrDefault();



        //            if (obj != null)
        //            {
        //                if (obj.IsRetrived == 1)
        //                {
        //                    Message = "This number is already Retrived";
        //                }
        //            }
        //            else
        //            {
        //                Message = "No record found";
        //            }
        //        }
        //        else
        //        {
        //            Message = string.Empty;
        //        }
        //        return ListToReturn;
        //    }
        //    catch (Exception ex)
        //    {
        //        // Insert Error Log
        //        _DataContext.STP_InsertErrorLogs(Global.DL.DL_RetrivedReceipt.ToString(), "GetMobileDetailsFromReceiptWithNotRetrivedbyFolderNo", Global.DBObject.LINQ.ToString(), null, ex.Message.ToString());
        //        Message = ex.Message;
        //        return null;
        //    }
        //    }
        //}

        ///// <summary>
        ///// Gets the mobile details from receipt with not retrived.
        ///// </summary>
        ///// <param name="_MobileNo">The mobile no.</param>
        ///// <param name="_regionid">The regionid.</param>
        ///// <param name="Message">The message.</param>
        ///// <returns>List&lt;V_WarehouseRetrival&gt;.</returns>
        public List<STP_WarehouseRetrivalByMobileResult> GetMobileDetailsFromReceiptWithNotRetrived(long _MobileNo, out string Message)
        {
            using (KSPLDataContext _DataContext = new KSPLDataContext())
            {
                Message = string.Empty;
                try
                {
                    List<STP_WarehouseRetrivalByMobileResult> ListToReturn = null;
                    ListToReturn = _DataContext.STP_WarehouseRetrivalByMobile(Convert.ToInt64(_MobileNo)).ToList();

                    if (ListToReturn.Count == 1)
                    {
                        if (ListToReturn[0].IsRetrieved == 1)
                        {
                            Message = "This number is already Retrieved";
                            ListToReturn = new List<STP_WarehouseRetrivalByMobileResult>();
                        }
                        //else if (ListToReturn[0].CAFStatusID != 1)
                        //{
                        //    Message = "Form Status is not Active but its Status: " + ListToReturn[0].CAFStatus;
                        //    ListToReturn = new List<STP_WarehouseRetrivalByMobileResult>();
                        //}
                        //else if (ListToReturn[0].CAFStatusID == 1)
                        //{
                        //    Message = string.Empty;
                        //}
                    }
                    else if (ListToReturn.Count > 1)
                    {
                        //ListToReturn = ListToReturn.Where(a => a.CAFStatusID == 1 && a.IsRetrieved == 0).ToList();
                        //if (ListToReturn.Count == 0)
                        //    Message = "Warehouse Receipt is Pending";
                        //else
                        //    Message = string.Empty;

                        Message = string.Empty;
                    }
                    else
                    {
                        Message = "Warehouse Receipt is Pending";
                    }
                    return ListToReturn;
                }
                catch (Exception ex)
                {
                    Message = ex.Message;
                    return null;
                }
            }
        }


        public List<STP_WarehouseRetrivalByCAFBarcodeResult> GetCAFBarcodeDetailsFromReceiptWithNotRetrived(string _CAFBarcode, out string Message)
        {
            using (KSPLDataContext _DataContext = new KSPLDataContext())
            {
                Message = string.Empty;
                try
                {
                    List<STP_WarehouseRetrivalByCAFBarcodeResult> ListToReturn = null;
                    ListToReturn = _DataContext.STP_WarehouseRetrivalByCAFBarcode(Convert.ToString(_CAFBarcode)).ToList();

                    if (ListToReturn.Count > 0)
                    {
                        if (ListToReturn[0].IsRetrieved == 1)
                        {
                            Message = "This number is already Retrieved";
                            ListToReturn = new List<STP_WarehouseRetrivalByCAFBarcodeResult>();
                        }
                        //else if (ListToReturn[0].CAFStatusID != 1)
                        //{
                        //    Message = "Form is not active but its status: " + ListToReturn[0].CAFStatus;
                        //    ListToReturn = new List<STP_WarehouseRetrivalByCAFBarcodeResult>();
                        //}
                        //else if (ListToReturn[0].CAFStatusID == 1)
                        //{
                        //    Message = string.Empty;
                        //}
                    }
                    else
                    {
                        Message = "Warehouse Receipt is Pending";
                    }
                    return ListToReturn;
                }
                catch (Exception ex)
                {
                    Message = ex.Message;
                    return null;
                }
            }
        }


        ///// <summary>
        ///// Gets the mobile details from receipt with not retrived by warehouse barcode.
        ///// </summary>
        ///// <param name="_CartonNo">The carton no.</param>
        ///// <param name="_FolderNo">The folder no.</param>
        ///// <param name="_FormNo">The form no.</param>
        ///// <param name="Message">The message.</param>
        ///// <returns>List&lt;V_WarehouseRetrival&gt;.</returns>
        //public List<V_WarehouseRetrival> GetMobileDetailsFromReceiptWithNotRetrivedByWarehouseBarcode(string _CartonNo, long _FolderNo, long _FormNo, out string Message)
        //{
        //    using (KSPLDataContext _DataContext = new KSPLDataContext())
        //    {
        //    Message = string.Empty;
        //    try
        //    {
        //        List<V_WarehouseRetrival> ListToReturn = null;
        //        ListToReturn = (from a in _DataContext.V_WarehouseRetrivals
        //                        where a.CartonNo == _CartonNo && a.FolderNo==_FolderNo && a.FormNo==_FormNo 
        //                        select a).ToList();


        //        if (ListToReturn.Count == 0)
        //        {
        //            tblWareHouseReceipt obj = new tblWareHouseReceipt();
        //            obj = (from a in _DataContext.tblWareHouseReceipts
        //                   where a.CartonNo == _CartonNo && a.FolderNo == _FolderNo && a.FormNo == _FormNo
        //                   && a.Active == true
        //                   select a).FirstOrDefault();

        //            if (obj != null)
        //            {
        //                if (obj.IsRetrived == 1)
        //                {
        //                    Message = "This number is already Retrived";
        //                }
        //            }
        //            else
        //            {
        //                Message = "No record found";
        //            }
        //        }
        //        else
        //        {
        //            Message = string.Empty;
        //        }
        //        return ListToReturn;
        //    }
        //    catch (Exception ex)
        //    {
        //        // Insert Error Log
        //        _DataContext.STP_InsertErrorLogs(Global.DL.DL_RetrivedReceipt.ToString(), "GetMobileDetailsFromReceiptWithNotRetrivedByWarehouseBarcode", Global.DBObject.LINQ.ToString(), null, ex.Message.ToString());
        //        Message = ex.Message;
        //        return null;
        //    }
        //    }
        //}

        ///// <summary>
        ///// Bulktbls the retrivalupload.
        ///// </summary>
        ///// <param name="listDataBo">The list data bo.</param>
        ///// <param name="userid">The userid.</param>
        ///// <param name="message">The message.</param>
        ///// <returns>System.Int32.</returns>

        public int InsertRetrieval(List<tblRetrived> listDataBo, long userid, out string message)
        {

            using (KSPLDataContext _DataContext = new KSPLDataContext())
            {
                message = string.Empty;
                DateTime SystemDate = _DataContext.GetSystemDate();
                try
                {
                    foreach (tblRetrived objData in listDataBo)
                    {
                        //objUploadData.Received = 0;
                        //objUploadData.GivenDate = SystemDate;
                        //objUploadData.CreatedBy = userid;
                        //objUploadData.CreatedOn = SystemDate;
                        //_DataContext.tblRetriveds.InsertOnSubmit(objUploadData);

                        //tblWarehouseReceipt objreceipt = (from a in _DataContext.tblWarehouseReceipts
                        //                                  where a.WarehouseID == Convert.ToInt64(objUploadData.WarehouseID)
                        //                                  select a).FirstOrDefault();
                        //if (objreceipt != null)
                        //{
                        //    objreceipt.IsRetrieved = 1;
                        //    objreceipt.RetrievedBy = userid;
                        //    objreceipt.RetrievedDate = SystemDate;
                        //    _DataContext.SubmitChanges();
                        //}

                        _DataContext.STP_InsertRetrieval(Convert.ToInt64(objData.WarehouseID), Convert.ToString(objData.CAFBarcode), Convert.ToInt64(objData.CartonNo), Convert.ToInt64(objData.FolderNo), Convert.ToInt64(objData.FormNo), Convert.ToInt64(objData.MobileNo), Convert.ToString(objData.CustomerName), Convert.ToString(objData.GivenTo), Convert.ToString(objData.ReasonForRetrival), Convert.ToInt64(objData.CreatedBy));

                    }
                    message = "Records Saved Successfully";
                    return 1;
                }
                catch (Exception ex)
                {
                    return 0;
                    throw;
                }
            }
        }


        ///// <summary>
        ///// Gets the M ax carton no.
        ///// </summary>
        ///// <returns>System.Int64.</returns>
        public long GetMAxCartonNo()
        {

            using (KSPLDataContext _DataContext = new KSPLDataContext())
            {
                try
                {
                    var CartonNo = (from a in _DataContext.tblRetrivedBoxes.OrderByDescending(w => w.RetriviedBoxID)
                                    select a.CartonNo
                                 ).FirstOrDefault();

                    // long carton = string.IsNullOrEmpty(query)? 0:Convert.ToInt64(Convert.ToString(query).Remove(0, 1));
                    long carton = Convert.ToInt64(CartonNo) == 0 ? 0 : Convert.ToInt64(CartonNo);

                    if (Convert.ToInt64(carton) == 0)
                        return 400000;
                    else

                        return Convert.ToInt64(carton);

                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        ///// <summary>
        ///// Checks the carton already exist.
        ///// </summary>
        ///// <param name="_CartonNo">The _ carton no.</param>
        ///// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public bool CheckCartonAlreadyExist(long _CartonNo)
        {

            using (KSPLDataContext _DataContext = new KSPLDataContext())
            {
                try
                {
                    var query = (from a in _DataContext.tblRetrivedBoxes
                                 where a.CartonNo == _CartonNo
                                 select a).ToList();
                    if (query.Count > 0)
                        return true;
                    else
                        return false;
                }
                catch (Exception ex)
                {
                    return true;
                }
            }
        }

        ///// <summary>
        ///// Inserts the box NO record.
        ///// </summary>
        ///// <param name="obj">The obj.</param>
        ///// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public bool InsertBoxNORecord(List<tblRetrivedBox> obj)
        {
            using (KSPLDataContext _DataContext = new KSPLDataContext())
            {
                try
                {
                    _DataContext.tblRetrivedBoxes.InsertAllOnSubmit(obj);
                    _DataContext.SubmitChanges();
                    return true;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
        }
        ///// <summary>
        ///// Gets all cartons details.
        ///// </summary>
        ///// <returns>List&lt;tblWhRetrivedBox&gt;.</returns>
        public List<tblRetrivedBox> GetAllCartonsDetails()
        {
            using (KSPLDataContext _DataContext = new KSPLDataContext())
            {
                try
                {
                    var ListToreturn = (from a in _DataContext.tblRetrivedBoxes
                                        where a.FormNo < 100
                                        select a).ToList();
                    return ListToreturn;
                }
                catch (Exception ex)
                {
                    return null;
                }
            }
        }
        ///// <summary>
        ///// Gets the folder no.
        ///// </summary>
        ///// <returns>tblWarehouseCartonMaster.</returns>
        public tblRetrivedCartonMaster GetFolderNo()
        {

            using (KSPLDataContext _DataContext = new KSPLDataContext())
            {
                try
                {
                    tblRetrivedCartonMaster query = (from a in _DataContext.tblRetrivedCartonMasters
                                                     select a).FirstOrDefault();
                    return query;

                }
                catch (Exception ex)
                {
                    return null;
                }
            }
        }
        ///// <summary>
        ///// Gets the retreival received report against received date.
        ///// </summary>
        ///// <param name="_ReceiptDateFrom">The receipt date from.</param>
        ///// <param name="_ReceiptDateTo">The receipt date to.</param>
        ///// <returns>List&lt;V_WarehouseRetrievalReport&gt;.</returns>
        //public List<V_WarehouseRetrievalReport> GetRetreivalReceivedReportAgainstReceivedDate(DateTime _ReceiptDateFrom, DateTime _ReceiptDateTo)
        //{

        //    using (KSPLDataContext _DataContext = new KSPLDataContext())
        //    {
        //    try
        //    {

        //        List<V_WarehouseRetrievalReport> ListToReturn = new List<V_WarehouseRetrievalReport>();


        //        ListToReturn = (from a in _DataContext.V_WarehouseRetrievalReports
        //                        where a.ReceivedDate.Value.Date >= _ReceiptDateFrom.Date
        //                        && a.ReceivedDate.Value.Date <= _ReceiptDateTo.Date

        //                        orderby a.ReceivedDate ascending
        //                        select a).ToList();

        //        return ListToReturn;
        //    }
        //    catch (Exception ex)
        //    {
        //        // Insert Error Log
        //        _DataContext.STP_InsertErrorLogs(Global.DL.DL_RetrivedReceipt.ToString(), "GetRetreivalReceivedReportAgainstReceivedDate", Global.DBObject.LINQ.ToString(), null, ex.Message.ToString());
        //        return null;
        //    }
        //    }
        //}

        ///// <summary>
        ///// Gets all lock folder.
        ///// </summary>
        ///// <returns>List&lt;tblWhRetrivedBox&gt;.</returns>

        public List<tblRetrivedBox> GetAllLockFolder()
        {
            using (KSPLDataContext _DataContext = new KSPLDataContext())
            {
                try
                {
                    var ListToReturn = (from a in _DataContext.tblRetrivedBoxes
                                        where a.Active == 0 && a.FormNo < 100
                                        select a).ToList();

                    return ListToReturn;
                }
                catch (Exception ex)
                {
                    ex.ToString();
                    return null;
                }
            }
        }

        ///// <summary>
        ///// Updates the lock folder.
        ///// </summary>
        ///// <param name="WhRetrivedBoxID">The wh retrived box identifier.</param>
        ///// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>

        public bool UpdateLockFolder(long RetriviedBoxID)
        {
            using (KSPLDataContext _DataContext = new KSPLDataContext())
            {
                try
                {

                    tblRetrivedBox objtbl = (from a in _DataContext.tblRetrivedBoxes
                                             where a.RetriviedBoxID == RetriviedBoxID
                                             select a).FirstOrDefault();
                    if (objtbl != null)
                    {
                        objtbl.Active = 1;
                        _DataContext.SubmitChanges();
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    ex.ToString();
                    return false;
                }
            }
        }

        //// Added By Rahul On 30-Nov-2015 For BulkUpload Utility 
        ///// <summary>
        ///// Bulks the excelupload.
        ///// </summary>
        ///// <param name="listDataBo">The list data bo.</param>
        ///// <param name="userid">The userid.</param>
        ///// <param name="message">The message.</param>
        ///// <returns>List&lt;V_WarehouseRetrivalBulkUpload&gt;.</returns>
        public List<V_WarehouseRetrivalBulkUpload> bulkExcelupload(List<tblRetrived> listDataBo, long userid, out string message)
        {
            using (KSPLDataContext _DataContext = new KSPLDataContext())
            {
                try
                {
                    List<tblRetrived> UploadList = new List<tblRetrived>();
                    List<V_WarehouseRetrivalBulkUpload> ErrorList = new List<V_WarehouseRetrivalBulkUpload>();
                    V_WarehouseRetrivalBulkUpload errorListItem;
                    StringBuilder CompulsaryField = new StringBuilder();
                    int UploadCount = 0;
                    message = string.Empty;
                    int i = 0;
                    DateTime SystemDate = _DataContext.GetSystemDate();

                    foreach (tblRetrived objUploadData in listDataBo)
                    {
                        errorListItem = new V_WarehouseRetrivalBulkUpload();
                        tblWarehouseReceipt objWareHouseReceipt = new tblWarehouseReceipt();
                        if (String.IsNullOrEmpty(objUploadData.CAFBarcode.Trim()) || (String.IsNullOrEmpty(Convert.ToString(objUploadData.MobileNo)) || Convert.ToString(objUploadData.MobileNo).Length != 10))
                        {
                            CompulsaryField = new StringBuilder();
                            if (String.IsNullOrEmpty(objUploadData.CAFBarcode.Trim()))
                            {
                                CompulsaryField.Append("CAF Barcode can not be empty.");
                            }
                            if (String.IsNullOrEmpty(Convert.ToString(objUploadData.MobileNo)))
                            {
                                CompulsaryField.Append("MobileNo can not be empty.");
                            }
                            else if (Convert.ToString(objUploadData.MobileNo).Length != 10)
                            {
                                CompulsaryField.Append("MobileNo Must Be 10 Digits");
                            }

                            errorListItem.CAFBarcode = objUploadData.CAFBarcode;
                            errorListItem.MobileNo = Convert.ToInt64(objUploadData.MobileNo);
                            errorListItem.Remark = Convert.ToString(CompulsaryField);
                            ErrorList.Insert(i, errorListItem);
                            i++;
                        }
                        else
                        {
                            List<STP_WarehouseRetrivalByCAFBarcodeMobileNoResult> ListToReturn = null;
                            ListToReturn = _DataContext.STP_WarehouseRetrivalByCAFBarcodeMobileNo(Convert.ToString(objUploadData.CAFBarcode), Convert.ToInt64(objUploadData.MobileNo)).ToList();

                            if (ListToReturn.Count > 0)
                            {
                                if (ListToReturn[0].IsRetrieved == 1)
                                {
                                    errorListItem.CAFBarcode = objUploadData.CAFBarcode;
                                    errorListItem.MobileNo = Convert.ToInt64(objUploadData.MobileNo);
                                    errorListItem.Remark = "This number is already Retrieved";
                                    ErrorList.Insert(i, errorListItem);
                                    i++;
                                }
                                else
                                {
                                    //else if (ListToReturn[0].CAFStatusID != 1)
                                    //{
                                    //    errorListItem.CAFBarcode = objUploadData.CAFBarcode;
                                    //    errorListItem.MobileNo = Convert.ToInt64(objUploadData.MobileNo);
                                    //    errorListItem.Remark = "Form is not active";
                                    //    ErrorList.Insert(i, errorListItem);
                                    //    i++;
                                    //}
                                    //else if (ListToReturn[0].CAFStatusID == 1)
                                    //{
                                    _DataContext.STP_InsertRetrieval(Convert.ToInt64(ListToReturn[0].WarehouseID), Convert.ToString(ListToReturn[0].CAFBarcode), Convert.ToInt64(ListToReturn[0].WHCartonNo), Convert.ToInt64(ListToReturn[0].WHFolderNo), Convert.ToInt64(ListToReturn[0].WHFormNo), Convert.ToInt64(ListToReturn[0].MobileNo), Convert.ToString(ListToReturn[0].CustomerName), Convert.ToString(objUploadData.GivenTo), Convert.ToString(objUploadData.ReasonForRetrival), Convert.ToInt64(userid));

                                    UploadCount++;
                                    //}
                                }
                            }
                            else
                            {
                                errorListItem.CAFBarcode = objUploadData.CAFBarcode;
                                errorListItem.MobileNo = Convert.ToInt64(objUploadData.MobileNo);
                                errorListItem.Remark = "Warehouse Receipt is Pending";
                                ErrorList.Insert(i, errorListItem);
                                i++;
                            }
                        }
                    }
                    if (UploadCount > 0)
                    {
                        message = Convert.ToString(UploadCount) + " Records are Retrieved out of " + Convert.ToString(listDataBo.Count) + "";
                    }
                    else
                    {
                        message = Convert.ToString(UploadCount) + " Records are Retrieved out of " + Convert.ToString(listDataBo.Count);
                    }
                    i = 0;
                    return ErrorList;
                }
                catch (Exception ex)
                {
                    message = ex.Message;
                    return null;
                }
            }
        }
    }
}