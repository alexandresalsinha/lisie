using System.Web.Mvc;
using System.Web.SessionState;

namespace SpiroWeb.Controllers
{
    // Proxy/{*path} -> http://localhost:7777/{path}
    [SessionState(SessionStateBehavior.Disabled)]
    public class ProxyController : ProxyControllerBase
    {
        protected override string TargetBaseUrl
        {
            get { return "http://localhost:7777/"; }
        }

        protected override string ProxyPrefix
        {
            get { return "/Proxy/"; }
        }
    }
}
