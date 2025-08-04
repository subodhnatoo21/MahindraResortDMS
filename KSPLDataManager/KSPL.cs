using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Data.Linq.Mapping;
using System.Reflection;

namespace KSPLDataManager
{
    public partial class KSPLDataContext
    {
        [Function(Name = "GetDate", IsComposable = true)]
        public DateTime GetSystemDate()
        {
            MethodInfo mi = MethodBase.GetCurrentMethod() as MethodInfo;

            return (DateTime)this.ExecuteMethodCall(this, mi, new object[] { }).ReturnValue;
        }
        partial void OnCreated()
        {
            this.CommandTimeout = 0;
        }


    }
}