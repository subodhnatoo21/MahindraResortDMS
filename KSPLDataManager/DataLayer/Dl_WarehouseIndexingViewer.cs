using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace KSPLDataManager.DataLayer
{
    public class Dl_WarehouseIndexingViewer
    {

        public List<V_WarehouseIndexingViewer> GetDataForViewer(long MobileNo, string OldBarcode, string NewBarcode, byte flag)
        {
            KSPLDataContext _DataContext = new KSPLDataContext();
            List<V_WarehouseIndexingViewer> ReturnList = new List<V_WarehouseIndexingViewer>();
            try
            {
               
                if (flag == 1)
                {
                    ReturnList = (from a in _DataContext.V_WarehouseIndexingViewers
                                  where a.MobileNo == MobileNo 
                                  orderby a.Old_Barcode ascending
                                  select a).ToList();
                }
                else if (flag == 2)
                {
                    ReturnList = (from a in _DataContext.V_WarehouseIndexingViewers
                                  where a.Old_Barcode == OldBarcode
                                  orderby a.Old_Barcode ascending
                                  select a).ToList();
                }
                else if (flag == 3)
                {
                    ReturnList = (from a in _DataContext.V_WarehouseIndexingViewers
                                  where Convert.ToString(a.New_Barcode).Trim() == Convert.ToString(NewBarcode).Trim()
                                  orderby a.Old_Barcode ascending
                                  select a).ToList();
                }
                //else
                //{
                //    ReturnList = null;
                //}

                return ReturnList;
            }
            catch (Exception)
            {
                return ReturnList;
            }
            finally
            {
                _DataContext = null;
            }
        }

    }
}