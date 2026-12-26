using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace SpiroWeb.Controllers
{
    public class UserStoresFilterController : ApiController
    {
        //returns the comma separated list of EXCLUDED store ids ("" = no filter)
        [HttpGet]
        public HttpResponseMessage Get(string userId)
        {
            Managers.InteractionsManager.Add(userId, "/UserStoresFilter/Get", string.Empty);

            var _result = Managers.UserStoresFilterManager.GetUserStoresFilter(userId);
            return Request.CreateResponse(HttpStatusCode.OK, _result);
        }

        //storeIds: comma separated list of EXCLUDED store ids, empty to clear the filter
        [HttpGet]
        public HttpResponseMessage Set(string userId, string storeIds = "")
        {
            Managers.InteractionsManager.Add(userId, "/UserStoresFilter/Set", storeIds);

            storeIds = storeIds ?? string.Empty;
            //validate: only digits and commas
            if (storeIds.Length > 0 && !storeIds.Split(',').All(s => int.TryParse(s.Trim(), out _)))
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, "storeIds has to be a comma separated list of ints");
            }

            var _result = Managers.UserStoresFilterManager.SetUserStoresFilter(userId, storeIds.Replace(" ", string.Empty));
            return Request.CreateResponse(HttpStatusCode.OK, _result);
        }
    }
}
