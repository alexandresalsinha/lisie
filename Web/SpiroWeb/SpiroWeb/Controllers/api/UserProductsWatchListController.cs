using ClassLibrary1;
using SpiroWeb.Models;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace SpiroWeb.Controllers
{
    public class UserProductsWatchListController : ApiController
    {
        // GET: api/UserProductsWatchList/Get?userId=
        public HttpResponseMessage Get(string userId)
        {
            Managers.InteractionsManager.Add(userId, "api/UserProductsWatchListController/Get", userId);

            if (userId != string.Empty)
            {
                List<Models.UserProductListCompleteModel2> _userProductsWatchList = Managers.UserProductsWatchListManager.GetAll(userId);
                if (_userProductsWatchList != null)
                    return Request.CreateResponse(HttpStatusCode.OK, _userProductsWatchList);
                return Request.CreateResponse(HttpStatusCode.NotFound);

            }
            else
                return Request.CreateResponse(HttpStatusCode.BadRequest);
        }

        // POST: api/UserProductsWatchList/Post
        [HttpGet]
        [HttpPost]
        public HttpResponseMessage Post([FromBody] ProductWatcherPostModel model)
        {

            if (model != null && !string.IsNullOrEmpty(model.UserId))
            {
                Managers.InteractionsManager.Add(model.UserId, "api/UserProductsWatchListController/Post", "");

                UserProductsWatchList _userProductsWatchList = Managers.UserProductsWatchListManager.Create(model.UserId, model.ProductId);
                if (_userProductsWatchList != null)
                    return Request.CreateResponse(HttpStatusCode.OK, new
                    {
                        _userProductsWatchList.Id,
                        _userProductsWatchList.ProductId,
                        _userProductsWatchList.UserId
                    });
                return Request.CreateResponse(HttpStatusCode.NotFound);

            }
            else
                return Request.CreateResponse(HttpStatusCode.BadRequest);
        }

        // GET: api/UserProductsWatchList/Delete?userId=&productId=
        [HttpGet]
        public HttpResponseMessage Delete(string userId, int productId)
        {
            Managers.InteractionsManager.Add(userId, "api/UserProductsWatchListController/Delete", userId);

            if (userId != string.Empty)
            {
                bool _sucess = Managers.UserProductsWatchListManager.Delete(userId, productId);
                return Request.CreateResponse(HttpStatusCode.OK, _sucess);

            }
            else
                return Request.CreateResponse(HttpStatusCode.BadRequest);
        }
    }
}
