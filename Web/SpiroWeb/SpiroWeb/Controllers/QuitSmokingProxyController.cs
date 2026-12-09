using System.Web.Mvc;
using System.Web.SessionState;

namespace SpiroWeb.Controllers
{
    // QuitSmokingProxy/{*path} -> http://localhost:7788/{path}
    [SessionState(SessionStateBehavior.Disabled)]
    public class QuitSmokingProxyController : ProxyControllerBase
    {
        protected override string TargetBaseUrl
        {
            get { return "http://localhost:7788/"; }
        }

        protected override string ProxyPrefix
        {
            get { return "/QuitSmokingProxy/"; }
        }
    }
}
