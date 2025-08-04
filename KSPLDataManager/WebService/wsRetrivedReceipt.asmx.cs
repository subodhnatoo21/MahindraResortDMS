using KSPLDataManager.DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace KSPLDataManager.WebService
{
    /// <summary>
    /// Summary description for wsRetrivedReceipt
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class wsRetrivedReceipt : System.Web.Services.WebService
    {
        DL_RetrivedReceipt dl = new DL_RetrivedReceipt();

        [WebMethod]
        public STP_Get_RetrivedMobileCAF_DetailsResult Get_RetrivedMobileCAF_Details(long? MobileNo, string CAFBarcode, byte? _Conditon, out string Message)
        {
            return dl.Get_RetrivedMobileCAF_Details(MobileNo, CAFBarcode, _Conditon, out Message);
        }

        [WebMethod]
        public List<V_RetrivedBox> GetAllopenBox()
        {
            return dl.GetAllopenBox();
        }
        [WebMethod]
        public bool CheckFolderIsOpen(long CartonNo, long FolderNo)
        {
            return dl.CheckFolderIsOpen(CartonNo, FolderNo);
        }
        [WebMethod]
        public bool UpdateFolderNORecord(tblRetrivedBox obj)
        {
            return dl.UpdateFolderNORecord(obj);
        }
        [WebMethod]
        public long GetMaxFormNoAgainstFolderNo(long folderno, long cartonno)
        {
            return dl.GetMaxFormNoAgainstFolderNo(folderno, cartonno);
        }

        [WebMethod]
        public bool UpdateReceodsInRetrivedAndReceipt(STP_Get_RetrivedMobileCAF_DetailsResult objSTP, out string Message)
        {
            return dl.UpdateReceodsInRetrivedAndReceipt(objSTP, out Message);
        }

        [WebMethod]
        public DateTime GetServerDate()
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            return _DataContext.GetSystemDate();
        }


        //[WebMethod]
        //public List<tblRegionMaster> GetAllRegion()
        //{
        //    return dl.GetAllRegion();
        //}

        //[WebMethod]
        //public List<V_WarehouseRetrival> GetMobileDetailsFromReceiptWithNotRetrivedbyFolderNo(long _MobileNo, long _FolderNo, long _regionid, out string Message)
        //{
        //    return dl.GetMobileDetailsFromReceiptWithNotRetrivedbyFolderNo(_MobileNo, _FolderNo, _regionid, out Message);
        //}

        [WebMethod]
        public List<STP_WarehouseRetrivalByMobileResult> GetMobileDetailsFromReceiptWithNotRetrived(long _MobileNo, out string Message)
        {
            return dl.GetMobileDetailsFromReceiptWithNotRetrived(_MobileNo, out Message);
        }

        [WebMethod]
        public List<STP_WarehouseRetrivalByCAFBarcodeResult> GetCAFBarcodeDetailsFromReceiptWithNotRetrived(string _CAFBarcode, out string Message)
        {
            return dl.GetCAFBarcodeDetailsFromReceiptWithNotRetrived(_CAFBarcode, out Message);
        }

        ////Added By Rahul On 02-Nov-2015
        //[WebMethod]
        //public List<V_WarehouseRetrival> GetMobileDetailsFromReceiptWithNotRetrivedByWarehouseBarcode(string _CartonNo, long _FolderNo, long _FormNo, out string Message)
        //{
        //    return dl.GetMobileDetailsFromReceiptWithNotRetrivedByWarehouseBarcode(_CartonNo, _FolderNo, _FormNo,out Message);
        //}

        [WebMethod]
        public int InsertRetrieval(List<tblRetrived> listDataBo, long userid, out string message)
        {
            return dl.InsertRetrieval(listDataBo, userid, out message);
        }

        [WebMethod]
        public long GetMAxCartonNo()
        {
            return dl.GetMAxCartonNo();
        }

        [WebMethod]
        public bool CheckCartonAlreadyExist(long _CartonNo)
        {
            return dl.CheckCartonAlreadyExist(_CartonNo);
        }

        [WebMethod]
        public bool InsertBoxNORecord(List<tblRetrivedBox> obj)
        {
            return dl.InsertBoxNORecord(obj);
        }

        [WebMethod]
        public List<tblRetrivedBox> GetAllCartonsDetails()
        {
            return dl.GetAllCartonsDetails();
        }

        [WebMethod]
        public tblRetrivedCartonMaster GetFolderNo()
        {
            return dl.GetFolderNo();
        }

        //[WebMethod]
        //public List<V_WarehouseRetrievalReport> GetRetreivalReceivedReportAgainstReceivedDate(DateTime _ReceiptDateFrom, DateTime _ReceiptDateTo)
        //{
        //    return dl.GetRetreivalReceivedReportAgainstReceivedDate(_ReceiptDateFrom, _ReceiptDateTo);

        //}

        [WebMethod]
        public List<tblRetrivedBox> GetAllLockFolder()
        {
            return dl.GetAllLockFolder();

        }

        [WebMethod]
        public bool UpdateLockFolder(long WhRetrivedBoxID)
        {
            return dl.UpdateLockFolder(WhRetrivedBoxID);
        }
        [WebMethod]
        public List<V_WarehouseRetrivalBulkUpload> bulkExcelupload(List<tblRetrived> listDataBo, long userid, out string message)
        {
            return dl.bulkExcelupload(listDataBo, userid, out message);
        }
    }
}
