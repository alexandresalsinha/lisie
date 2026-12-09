using System.Web.Mvc;
using System.Web.SessionState;

namespace SpiroWeb.Controllers
{
    // Receipts/{*path} -> http://localhost:7777/{path}
    [SessionState(SessionStateBehavior.Disabled)]
    public class ReceiptsController : ProxyControllerBase
    {
        protected override string TargetBaseUrl
        {
            get { return "http://localhost:7777/"; }
        }

        protected override string ProxyPrefix
        {
            get { return "/Receipts/"; }
        }
    }
}
