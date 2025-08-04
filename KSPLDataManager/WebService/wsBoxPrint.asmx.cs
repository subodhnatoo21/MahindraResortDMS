using KSPLDataManager.DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace KSPLDataManager.WebService
{
    /// <summary>
    /// Summary description for wsBoxPrint
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class wsBoxPrint : System.Web.Services.WebService
    {
        Dl_BoxPrint dl = new Dl_BoxPrint();
        [WebMethod]
        public List<STP_BoxPrint_GetAllFoldersOfCartonResult> GetAllFoldersOfCarton(long CartonNo, out string _message)
        {
            return dl.GetAllFoldersOfCarton(CartonNo, out _message);
        }

        [WebMethod]
        public List<STP_BoxPrint_GetWarehouseDetailsOnCartonNoFolderNosResult> GenerateBoxPrint(long CartonNo, string FolderNoList)
        {
            return dl.GenerateBoxPrint(CartonNo, FolderNoList);
        }
    }
}
