using ClassLibrary1;
using Microsoft.AspNet.Identity;
using SpiroWeb.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http.Results;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using System.Xml.Linq;

namespace SpiroWeb.Controllers
{
    public class RssSmartAIController : Controller
    {
        private SpiroStockManagementEntities db = new SpiroStockManagementEntities();

        // GET: RssSmartAI
        public ActionResult Index()
        {
            return View();
        }

        // POST: Interactions/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        public async Task<ActionResult> GenerateSummaries(string date, string indices)
        {
            if (string.IsNullOrEmpty(date) || string.IsNullOrEmpty(indices))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            try
            {
                var requestBody = new
                {
                    date,
                    indices
                };

                var json = new JavaScriptSerializer().Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                using (var httpClient = new HttpClient())
                {
                    httpClient.Timeout = TimeSpan.FromMinutes(15); // Set a long timeout to prevent request timeout

                    var response = await httpClient.PostAsync("http://localhost:6666/generate-summaries", content);
                    var responseContent = await response.Content.ReadAsStringAsync();
                    return new HttpStatusCodeResult(HttpStatusCode.OK, responseContent);

                }
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
