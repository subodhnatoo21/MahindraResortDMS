using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace KSPLDataManager.DataLayer
{
    public class DL_Viewer
    {
        public List<STP_GetWarehouseDetailsResult> GetWarehouseReceiptDetails(string CAFBarcode, long MobileNo)
        {
            using (KSPLDataContext _DataContext = new KSPLDataContext())
            {
                List<STP_GetWarehouseDetailsResult> lstWarehouseReceiptDetails = new List<STP_GetWarehouseDetailsResult>();
                try
                {
                    lstWarehouseReceiptDetails = _DataContext.STP_GetWarehouseDetails(CAFBarcode, MobileNo).ToList();
                    return lstWarehouseReceiptDetails;
                }
                catch (Exception ex)
                {
                    return lstWarehouseReceiptDetails;
                }
            }
        }

        public List<STP_GetManualWarehouseDetailsResult> GetManualWarehouseReceiptDetails(string CAFBarcode, long MobileNo)
        {
            using(KSPLDataContext _DataContext = new KSPLDataContext())
            {
                List<STP_GetManualWarehouseDetailsResult> lstWarehouseReceiptDetails = new List<STP_GetManualWarehouseDetailsResult>();
                try
                {
                    lstWarehouseReceiptDetails = _DataContext.STP_GetManualWarehouseDetails(CAFBarcode, MobileNo).ToList();
                    return lstWarehouseReceiptDetails;
                }
                catch(Exception ex)
                {
                    return lstWarehouseReceiptDetails;
                }
            }
        }

        public List<STP_GetChurnDumpDetailsResult> GetChurnDumpDetails(string CAFBarcode, long MobileNo)
        {
            using (KSPLDataContext _DataContext = new KSPLDataContext())
            {
                List<STP_GetChurnDumpDetailsResult> lstChurnDumpDetails = new List<STP_GetChurnDumpDetailsResult>();
                try
                {
                    lstChurnDumpDetails = _DataContext.STP_GetChurnDumpDetails(CAFBarcode, MobileNo).ToList();
                    return lstChurnDumpDetails;
                }
                catch (Exception ex)
                {
                    return lstChurnDumpDetails;
                }
            }
        }

        //Get Inward Details Form Warehouse Receipt Viewer
        public List<STP_Viewer_GetInwardDetailsResult> GetInwardDetails(string CAFBarcode, long MobileNo)
        {
            using (KSPLDataContext _DataContext = new KSPLDataContext())
            {
                List<STP_Viewer_GetInwardDetailsResult> lstInwardDetails = new List<STP_Viewer_GetInwardDetailsResult>();
                try
                {
                    lstInwardDetails = _DataContext.STP_Viewer_GetInwardDetails(CAFBarcode, MobileNo).ToList();
                    return lstInwardDetails;
                }
                catch (Exception ex)
                {
                    return lstInwardDetails;
                }
            }
        }
    }
}