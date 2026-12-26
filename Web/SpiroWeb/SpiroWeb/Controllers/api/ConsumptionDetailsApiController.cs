using SpiroWeb.Models;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace SpiroWeb.Controllers
{
    public class ConsumptionDetailsApiController : ApiController
    {
        // GET: api/ConsumptionDetailsApi/Get?userId=xxx&productId=1 (or &productName=xxx for free-text entries)
        [HttpGet]
        public HttpResponseMessage Get(string userId, int? productId = null, string productName = null, string dateStart = "", string dateEnd = "", string type = "")
        {
            if (string.IsNullOrEmpty(userId) || (productId == null && string.IsNullOrEmpty(productName)))
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, "userId and productId (or productName) are required");
            }

            ProductConsumptionDetailApiModel _model = Managers.ConsumptionDetailsManager.GetDetail(userId, productId, productName, dateStart, dateEnd, type);
            if (_model != null)
                return Request.CreateResponse(HttpStatusCode.OK, _model);
            else
                return Request.CreateResponse(HttpStatusCode.NotFound);
        }
    }
}
