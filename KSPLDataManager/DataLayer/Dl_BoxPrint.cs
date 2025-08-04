using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace KSPLDataManager.DataLayer
{
    public class Dl_BoxPrint
    {
        KSPLDataContext _DataContext = new KSPLDataContext();

        public List<STP_BoxPrint_GetAllFoldersOfCartonResult> GetAllFoldersOfCarton(long CartonNo, out string _message)
        {
            using (KSPLDataContext _dataContext = new KSPLDataContext())
            {
                _message = string.Empty;
                List<STP_BoxPrint_GetAllFoldersOfCartonResult> _data = new List<STP_BoxPrint_GetAllFoldersOfCartonResult>();
                try
                {
                    _data = _dataContext.STP_BoxPrint_GetAllFoldersOfCarton(CartonNo).ToList();
                    if (_data.Count <= 0)
                        _message = "Warehouse receipt is pending";

                    return _data;
                }
                catch (Exception ex)
                {
                    _message = ex.Message;
                    return null;
                }
            }
        }

        public List<STP_BoxPrint_GetWarehouseDetailsOnCartonNoFolderNosResult> GenerateBoxPrint(long CartonNo, string FolderNoList)
        {
            using (KSPLDataContext _dataContext = new KSPLDataContext())
            {

                List<STP_BoxPrint_GetWarehouseDetailsOnCartonNoFolderNosResult> _data = new List<STP_BoxPrint_GetWarehouseDetailsOnCartonNoFolderNosResult>();
                try
                {
                    _data = _dataContext.STP_BoxPrint_GetWarehouseDetailsOnCartonNoFolderNos(CartonNo, FolderNoList).ToList();
                    //if (_data.Count <= 0)
                    //    _message = "Warehouse receipt is pending";

                    return _data;
                }
                catch (Exception ex)
                {

                    return null;
                }
            }
        }
    }
}