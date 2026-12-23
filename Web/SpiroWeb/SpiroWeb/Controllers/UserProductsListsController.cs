﻿using ClassLibrary1;
using Microsoft.AspNet.Identity;
using PagedList;
using SpiroWeb.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace SpiroWeb.Controllers
{
    public class UserProductsListsController : Controller
    {
        private SpiroStockManagementEntities db = new SpiroStockManagementEntities();

        public UserProductsListsController()
        {
            // Remote/production SQL is slower than localhost; the default command timeout is 30s
            db.Database.CommandTimeout = 120;
        }

        // GET: UserProductsLists
        [Authorize]
        public ActionResult Index()
        {
            string userId = User.Identity.GetUserId();
            var userProductsList = db.UserProductsList.Include(u => u.Products).Include(u => u.AspNetUsers).Where(u => u.UserId.Equals(userId));
            return View(userProductsList.ToList());
        }

        public ActionResult All(string orderBy, string searchQuery, int page = 1)
        {
            var userProductsList = db.UserProductsList.OrderByDescending(c => c.Id);
            //_distinctProductId[0].
            //var _oldestUnUpdatedStoreProducts =
            //                from prod in db.Products
            //                join storeProduct in _distinctProductId on prod.Id equals storeProduct.ProductId
            //                where storeProduct.UpdateDate != null
            //                orderby storeProduct.UpdateDate
            //                select new
            //                {
            //                    ProductId = prod.Id
            //                };

            //IQueryable<ClassLibrary1.UserProductsList> userProductsList = db.UserProductsList.Include(u => u.Products).DistinctBy(c=>c.ProductId).OrderByDescending(c=>c.Id);

            var pageNumber = page;

            if (Session["storeProductsIndexCurrentPage"] != null && Session["goToSavedStoreProductsIndexPage"] != null)
            {
                pageNumber = Convert.ToInt32(Session["storeProductsIndexCurrentPage"]);
                Session["goToSavedStoreProductsIndexPage"] = null;
            }

            try
            {
                var onePageOfProducts = userProductsList.ToPagedList(pageNumber, 25);
                Session["storeProductsIndexCurrentPage"] = pageNumber;
                ViewBag.OnePageOfProducts = onePageOfProducts;
            }
            catch (Exception ex)
            {
                string stop = "";
            }

            ViewBag.searchQuery = searchQuery;

            return View();
        }

        // GET: UserProductsLists/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            UserProductsList userProductsList = db.UserProductsList.Find(id);
            if (userProductsList == null)
            {
                return HttpNotFound();
            }
            return View(userProductsList);
        }

        // GET: UserProductsLists/Create
        public ActionResult Create()
        {
            ViewBag.ProductId = new SelectList(db.Products, "Id", "Name");
            ViewBag.UserId = new SelectList(db.Users, "Id", "Name");
            return View();
        }

        // POST: UserProductsLists/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,ProductId,UserId,ListName,Quantity,QuantityWeight")] UserProductsList userProductsList)
        {
            if (ModelState.IsValid)
            {
                db.UserProductsList.Add(userProductsList);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.ProductId = new SelectList(db.Products, "Id", "Name", userProductsList.ProductId);
            ViewBag.UserId = new SelectList(db.Users, "Id", "Name", userProductsList.UserId);
            return View(userProductsList);
        }

        // GET: UserProductsLists/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            UserProductsList userProductsList = db.UserProductsList.Find(id);
            if (userProductsList == null)
            {
                return HttpNotFound();
            }
            ViewBag.ProductId = new SelectList(db.Products, "Id", "Name", userProductsList.ProductId);
            ViewBag.UserId = new SelectList(db.Users, "Id", "Name", userProductsList.UserId);
            return View(userProductsList);
        }

        // POST: UserProductsLists/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,ProductId,UserId,ListName,Quantity,QuantityWeight")] UserProductsList userProductsList)
        {
            if (ModelState.IsValid)
            {
                db.Entry(userProductsList).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.ProductId = new SelectList(db.Products, "Id", "Name", userProductsList.ProductId);
            ViewBag.UserId = new SelectList(db.Users, "Id", "Name", userProductsList.UserId);
            return View(userProductsList);
        }

        // GET: UserProductsLists/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            UserProductsList userProductsList = db.UserProductsList.Find(id);
            if (userProductsList == null)
            {
                return HttpNotFound();
            }
            return View(userProductsList);
        }

        // POST: UserProductsLists/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            UserProductsList userProductsList = db.UserProductsList.Find(id);
            db.UserProductsList.Remove(userProductsList);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private static readonly string[] _dateFilterFormats = { "dd-MM-yyyy", "d-M-yyyy", "yyyy-MM-dd" };

        // Parses dd-MM-yyyy (ISO yyyy-MM-dd also accepted) range values; end date is made inclusive (23:59:59)
        private static void ParseDateRange(string dateStart, string dateEnd, out DateTime? rangeStart, out DateTime? rangeEnd)
        {
            rangeStart = null;
            rangeEnd = null;
            DateTime _parsed;
            if (!string.IsNullOrEmpty(dateStart) && DateTime.TryParseExact(dateStart, _dateFilterFormats, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out _parsed))
            {
                rangeStart = _parsed.Date;
            }
            if (!string.IsNullOrEmpty(dateEnd) && DateTime.TryParseExact(dateEnd, _dateFilterFormats, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out _parsed))
            {
                rangeEnd = _parsed.Date.AddDays(1).AddSeconds(-1);
            }
        }

        // "Consumed" and "bought" history rows of a user within an optional date range (and optionally of a single product),
        // projected without the Products.Picture blob so remote databases don't time out
        private List<ConsumedHistoryRow> GetConsumedHistoryRows(string userId, DateTime? rangeStart, DateTime? rangeEnd, int? productId = null, string productName = null, string listName = null)
        {
            var query = db.UserProductsListHistory
                .Where(c => c.UserId == userId && (c.ListName == "consumed" || c.ListName == "bought"));
            if (!string.IsNullOrEmpty(listName))
            {
                query = query.Where(c => c.ListName == listName);
            }
            if (productId != null)
            {
                query = query.Where(c => c.ProductId == productId);
            }
            else if (!string.IsNullOrEmpty(productName))
            {
                query = query.Where(c => c.ProductId == null && c.ProductName == productName);
            }
            if (rangeStart.HasValue)
            {
                DateTime _s = rangeStart.Value;
                query = query.Where(c => c.InsertDate >= _s);
            }
            if (rangeEnd.HasValue)
            {
                DateTime _e = rangeEnd.Value;
                query = query.Where(c => c.InsertDate <= _e);
            }
            return query
                .OrderBy(c => c.InsertDate)
                .Select(c => new ConsumedHistoryRow
                {
                    ListName = c.ListName,
                    ProductId = c.ProductId,
                    ProductName = c.Products != null ? c.Products.Name : c.ProductName,
                    Brand = c.Products != null ? c.Products.Brand : null,
                    Category = c.Products != null ? c.Products.CategoryString : null,
                    Weight = c.Products != null ? c.Products.Weight : null,
                    Barcode = c.Products != null ? c.Products.Barcode : null,
                    ProductCreatedDate = c.Products != null ? c.Products.InsertDate : null,
                    Price = c.Products != null ? c.Products.Price : null,
                    Quantity = c.Quantity,
                    QuantityWeight = c.QuantityWeight,
                    InsertDate = c.InsertDate
                })
                .ToList();
        }

        // Groups consumption history rows per product (free-text entries without a ProductId are grouped by name), most consumed first.
        // "bought" rows contribute to the bought columns; products that were only bought sort after consumed ones (by bought quantity).
        private static List<ConsumedProductSummary> BuildConsumedProductSummaries(List<ConsumedHistoryRow> history)
        {
            return history
                .GroupBy(c => c.ProductId.HasValue ? "id:" + c.ProductId.Value : "name:" + (c.ProductName ?? string.Empty).ToLower())
                .Select(g =>
                {
                    var consumed = g.Where(c => c.ListName == "consumed").ToList();
                    var bought = g.Where(c => c.ListName == "bought").ToList();
                    var first = g.First();
                    double totalQty = consumed.Sum(c => (double)(c.Quantity ?? 1));
                    // Bought-only products fall back to purchase dates so the group still has activity dates
                    var dateSource = consumed.Count > 0 ? consumed : bought;
                    return new ConsumedProductSummary
                    {
                        ProductId = first.ProductId,
                        ProductName = first.ProductName,
                        Brand = first.Brand,
                        Category = first.Category,
                        TotalQuantity = totalQty,
                        TimesConsumed = consumed.Count,
                        TimesBought = bought.Count,
                        TotalBoughtQuantity = bought.Sum(c => (double)(c.Quantity ?? 1)),
                        FirstConsumedDate = dateSource.Min(c => c.InsertDate),
                        LastConsumedDate = dateSource.Max(c => c.InsertDate),
                        CurrentPrice = first.Price,
                        EstimatedSpend = (first.Price.HasValue && consumed.Count > 0) ? (double?)Math.Round(first.Price.Value * totalQty, 2) : null
                    };
                })
                .OrderByDescending(p => p.TotalQuantity)
                .ThenByDescending(p => p.TotalBoughtQuantity)
                .ThenByDescending(p => p.TimesConsumed)
                .ToList();
        }

        // GET: UserProductsLists/ConsumptionDashboard?userId=xxx&page=1&dateStart=2026-01-01&dateEnd=2026-12-31
        [Authorize]
        public ActionResult ConsumptionDashboard(string userId, string dateStart = "", string dateEnd = "", string orderBy = "", string type = "", int page = 1, int pageSize = 20)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "userId is required");
            }

            DateTime? _rangeStart, _rangeEnd;
            ParseDateRange(dateStart, dateEnd, out _rangeStart, out _rangeEnd);

            string _typeFilter = (type == "consumed" || type == "bought") ? type : "";

            var history = GetConsumedHistoryRows(userId, _rangeStart, _rangeEnd, listName: _typeFilter == "" ? null : _typeFilter);

            var model = new ConsumptionDashboardViewModel
            {
                UserId = userId,
                DateStart = _rangeStart.HasValue ? _rangeStart.Value.ToString("dd-MM-yyyy") : "",
                DateEnd = _rangeEnd.HasValue ? _rangeEnd.Value.ToString("dd-MM-yyyy") : "",
                OrderBy = orderBy,
                TypeFilter = _typeFilter,
                Insights = new List<string>(),
                ConsumptionPerMonth = new List<ConsumptionDateChartPoint>(),
                BoughtPerMonth = new List<ConsumptionDateChartPoint>(),
                ConsumptionByDayOfWeek = new List<ConsumptionChartPoint>(),
                TopProductsChart = new List<ConsumptionChartPoint>(),
                MostConsumedProducts = new List<ConsumedProductSummary>().ToPagedList(1, pageSize)
            };

            if (history.Count == 0)
            {
                return View(model);
            }

            var consumedRows = history.Where(c => c.ListName == "consumed").ToList();
            var boughtRows = history.Where(c => c.ListName == "bought").ToList();

            // Grouped per product (free-text entries without a ProductId are grouped by name)
            var grouped = BuildConsumedProductSummaries(history);

            // Bought metrics and chart
            model.TotalBoughtEvents = boughtRows.Count;
            model.TotalBoughtQuantity = boughtRows.Sum(c => (double)(c.Quantity ?? 1));
            if (boughtRows.Count > 0)
            {
                double _boughtSpanDays = (boughtRows.Last().InsertDate - boughtRows.First().InsertDate).TotalDays;
                model.AvgBoughtPerMonth = Math.Round(model.TotalBoughtQuantity / Math.Max(1.0, _boughtSpanDays / 30.44), 1);
            }
            model.BoughtPerMonth = boughtRows
                .GroupBy(c => new DateTime(c.InsertDate.Year, c.InsertDate.Month, 1))
                .OrderBy(g => g.Key)
                .Select(g => new ConsumptionDateChartPoint
                {
                    Date = g.Key.ToString("yyyy-MM-dd"),
                    Value = g.Sum(c => (double)(c.Quantity ?? 1))
                }).ToList();

            if (consumedRows.Count > 0)
            {
            // Metrics
            model.TotalEvents = consumedRows.Count;
            model.TotalQuantity = consumedRows.Sum(c => (double)(c.Quantity ?? 1));
            model.DistinctProducts = grouped.Count;
            model.FirstConsumedDate = consumedRows.First().InsertDate;
            model.LastConsumedDate = consumedRows.Last().InsertDate;
            model.EstimatedTotalSpend = grouped.Any(p => p.EstimatedSpend.HasValue) ? (double?)Math.Round(grouped.Where(p => p.EstimatedSpend.HasValue).Sum(p => p.EstimatedSpend.Value), 2) : null;

            double _spanDays = (model.LastConsumedDate.Value - model.FirstConsumedDate.Value).TotalDays;
            if (_spanDays >= 1)
            {
                model.AvgItemsPerWeek = Math.Round(model.TotalQuantity / (_spanDays / 7.0), 1);
            }
            model.AvgUnitsPerMonth = Math.Round(model.TotalQuantity / Math.Max(1.0, _spanDays / 30.44), 1);

            var _byDayOfWeek = consumedRows.GroupBy(c => c.InsertDate.DayOfWeek).OrderByDescending(g => g.Count()).ToList();
            model.BusiestDayOfWeek = _byDayOfWeek.First().Key.ToString();

            var _byCategory = grouped.Where(p => !string.IsNullOrEmpty(p.Category))
                .GroupBy(p => p.Category)
                .OrderByDescending(g => g.Sum(p => p.TotalQuantity))
                .FirstOrDefault();
            model.TopCategory = _byCategory != null ? _byCategory.Key : null;

            // Chart: consumption per month
            model.ConsumptionPerMonth = consumedRows
                .GroupBy(c => new DateTime(c.InsertDate.Year, c.InsertDate.Month, 1))
                .OrderBy(g => g.Key)
                .Select(g => new ConsumptionDateChartPoint
                {
                    Date = g.Key.ToString("yyyy-MM-dd"),
                    Value = g.Sum(c => (double)(c.Quantity ?? 1))
                }).ToList();

            // Chart: consumption by day of week (Sunday..Saturday order)
            model.ConsumptionByDayOfWeek = Enum.GetValues(typeof(DayOfWeek)).Cast<DayOfWeek>()
                .Select(d => new ConsumptionChartPoint
                {
                    Label = d.ToString(),
                    Value = consumedRows.Where(c => c.InsertDate.DayOfWeek == d).Sum(c => (double)(c.Quantity ?? 1))
                }).ToList();

            // Chart: top 10 most consumed products
            model.TopProductsChart = grouped.Take(10)
                .Select(p => new ConsumptionChartPoint { Label = p.ProductName ?? "(unknown)", Value = p.TotalQuantity })
                .ToList();

            // Insights
            var _top = grouped.First();
            model.Insights.Add(string.Format("Top product: {0} — {1:0.#} units consumed ({2:0.#}% of everything).",
                _top.ProductName, _top.TotalQuantity, model.TotalQuantity > 0 ? _top.TotalQuantity * 100.0 / model.TotalQuantity : 0));
            model.Insights.Add(string.Format("Most consumption happens on {0} ({1} registered consumptions).", model.BusiestDayOfWeek, _byDayOfWeek.First().Count()));
            if (model.AvgItemsPerWeek.HasValue)
            {
                model.Insights.Add(string.Format("Average consumption pace: {0:0.#} units per week ({1:0.#} per month) since {2:dd-MM-yyyy}.", model.AvgItemsPerWeek, model.AvgUnitsPerMonth, model.FirstConsumedDate));
            }
            if (!string.IsNullOrEmpty(model.TopCategory))
            {
                model.Insights.Add(string.Format("Most consumed category: {0}.", model.TopCategory));
            }
            if (model.ConsumptionPerMonth.Count >= 2)
            {
                var _lastMonth = model.ConsumptionPerMonth[model.ConsumptionPerMonth.Count - 1];
                var _prevMonth = model.ConsumptionPerMonth[model.ConsumptionPerMonth.Count - 2];
                if (_prevMonth.Value > 0)
                {
                    double _delta = (_lastMonth.Value - _prevMonth.Value) * 100.0 / _prevMonth.Value;
                    model.Insights.Add(string.Format("Consumption is {0} {1:0.#}% compared to the previous month.", _delta >= 0 ? "up" : "down", Math.Abs(_delta)));
                }
            }
            if (model.EstimatedTotalSpend.HasValue)
            {
                model.Insights.Add(string.Format("Estimated total spend at current prices: {0:0.00}€.", model.EstimatedTotalSpend));
            }
            }

            if (boughtRows.Count > 0)
            {
                model.Insights.Add(string.Format("Bought {0:0.#} units across {1} purchases{2}.",
                    model.TotalBoughtQuantity, model.TotalBoughtEvents,
                    model.TotalQuantity > 0 ? string.Format(" — consumption covers {0:0.#}% of what was bought", model.TotalQuantity * 100.0 / model.TotalBoughtQuantity) : ""));
            }

            // Default order is most consumed (set in BuildConsumedProductSummaries); "recent" lists by latest consumption first
            if (string.Equals(orderBy, "recent", StringComparison.OrdinalIgnoreCase))
            {
                grouped = grouped
                    .OrderByDescending(p => p.LastConsumedDate)
                    .ThenByDescending(p => p.TotalQuantity)
                    .ToList();
            }

            model.MostConsumedProducts = grouped.ToPagedList(page, pageSize);

            return View(model);
        }

        // GET: UserProductsLists/ConsumptionDetails?userId=xxx&productId=1 (or &productName=xxx for free-text entries)
        [Authorize]
        public ActionResult ConsumptionDetails(string userId, int? productId, string productName = null, string dateStart = "", string dateEnd = "", string type = "", int page = 1, int pageSize = 20)
        {
            if (string.IsNullOrEmpty(userId) || (productId == null && string.IsNullOrEmpty(productName)))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "userId and productId (or productName) are required");
            }

            DateTime? _rangeStart, _rangeEnd;
            ParseDateRange(dateStart, dateEnd, out _rangeStart, out _rangeEnd);

            string _typeFilter = (type == "consumed" || type == "bought") ? type : "";

            // Consumption/purchase events of this product only
            var events = GetConsumedHistoryRows(userId, _rangeStart, _rangeEnd, productId, productName, _typeFilter == "" ? null : _typeFilter);

            if (events.Count == 0)
            {
                if (!_rangeStart.HasValue && !_rangeEnd.HasValue && _typeFilter == "")
                {
                    return HttpNotFound();
                }

                // Nothing in the filtered range: render an empty state so the filter can be cleared
                var _filteredOutProduct = productId.HasValue
                    ? db.Products.Where(p => p.Id == productId.Value)
                        .Select(p => new ConsumedHistoryRow
                        {
                            ProductId = p.Id,
                            ProductName = p.Name,
                            Brand = p.Brand,
                            Category = p.CategoryString,
                            Weight = p.Weight,
                            Barcode = p.Barcode,
                            ProductCreatedDate = p.InsertDate,
                            Price = p.Price
                        }).FirstOrDefault()
                    : null;
                return View(new ProductConsumptionDetailViewModel
                {
                    UserId = userId,
                    DateStart = _rangeStart.HasValue ? _rangeStart.Value.ToString("dd-MM-yyyy") : "",
                    DateEnd = _rangeEnd.HasValue ? _rangeEnd.Value.ToString("dd-MM-yyyy") : "",
                    TypeFilter = _typeFilter,
                    ProductId = productId,
                    ProductName = _filteredOutProduct != null ? _filteredOutProduct.ProductName : productName,
                    Brand = _filteredOutProduct != null ? _filteredOutProduct.Brand : null,
                    Category = _filteredOutProduct != null ? _filteredOutProduct.Category : null,
                    Weight = _filteredOutProduct != null ? _filteredOutProduct.Weight : null,
                    Barcode = _filteredOutProduct != null ? _filteredOutProduct.Barcode : null,
                    ProductCreatedDate = _filteredOutProduct != null ? _filteredOutProduct.ProductCreatedDate : null,
                    CurrentPrice = _filteredOutProduct != null ? _filteredOutProduct.Price : null,
                    Insights = new List<string>(),
                    ConsumptionEvents = new List<ConsumptionDateChartPoint>(),
                    BoughtEvents = new List<ConsumptionDateChartPoint>(),
                    IntervalSeries = new List<ConsumptionDateChartPoint>(),
                    PriceHistory = new List<ProductPricePoint>(),
                    StorePrices = new List<StoreCurrentPrice>(),
                    ConsumptionHistory = new List<ConsumptionEventRow>().ToPagedList(1, pageSize)
                });
            }

            var productRow = events.FirstOrDefault(c => c.ProductId != null);

            var model = new ProductConsumptionDetailViewModel
            {
                UserId = userId,
                DateStart = _rangeStart.HasValue ? _rangeStart.Value.ToString("dd-MM-yyyy") : "",
                DateEnd = _rangeEnd.HasValue ? _rangeEnd.Value.ToString("dd-MM-yyyy") : "",
                TypeFilter = _typeFilter,
                ProductId = productId,
                ProductName = productRow != null ? productRow.ProductName : (events.First().ProductName ?? productName),
                Brand = productRow != null ? productRow.Brand : null,
                Category = productRow != null ? productRow.Category : null,
                Weight = productRow != null ? productRow.Weight : null,
                Barcode = productRow != null ? productRow.Barcode : null,
                ProductCreatedDate = productRow != null ? productRow.ProductCreatedDate : null,
                CurrentPrice = productRow != null ? productRow.Price : null,
                Insights = new List<string>(),
                ConsumptionEvents = new List<ConsumptionDateChartPoint>(),
                BoughtEvents = new List<ConsumptionDateChartPoint>(),
                IntervalSeries = new List<ConsumptionDateChartPoint>(),
                PriceHistory = new List<ProductPricePoint>(),
                StorePrices = new List<StoreCurrentPrice>()
            };

            var consumedEvents = events.Where(c => c.ListName == "consumed").ToList();
            var boughtEvents = events.Where(c => c.ListName == "bought").ToList();

            // History list of this product (consumed + bought, paginated, newest first);
            // "days since previous" is measured against the previous event of the same type
            var _eventRows = new List<ConsumptionEventRow>();
            var _lastSeenPerType = new Dictionary<string, DateTime>();
            for (int i = 0; i < events.Count; i++)
            {
                DateTime _previous;
                bool _hasPrevious = _lastSeenPerType.TryGetValue(events[i].ListName, out _previous);
                _eventRows.Add(new ConsumptionEventRow
                {
                    ListName = events[i].ListName,
                    InsertDate = events[i].InsertDate,
                    Quantity = events[i].Quantity,
                    QuantityWeight = events[i].QuantityWeight,
                    DaysSincePrevious = _hasPrevious ? (double?)Math.Round((events[i].InsertDate - _previous).TotalDays, 1) : null
                });
                _lastSeenPerType[events[i].ListName] = events[i].InsertDate;
            }
            model.ConsumptionHistory = _eventRows.OrderByDescending(r => r.InsertDate).ToPagedList(page, pageSize);

            // Buying behaviour
            model.TimesBought = boughtEvents.Count;
            model.TotalBoughtQuantity = boughtEvents.Sum(c => (double)(c.Quantity ?? 1));
            model.LastBoughtDate = boughtEvents.Count > 0 ? (DateTime?)boughtEvents.Last().InsertDate : null;
            if (boughtEvents.Count > 0)
            {
                double _boughtSpanDays = (boughtEvents.Last().InsertDate - boughtEvents.First().InsertDate).TotalDays;
                model.AvgBoughtPerMonth = Math.Round(model.TotalBoughtQuantity / Math.Max(1.0, _boughtSpanDays / 30.44), 1);
            }
            model.BoughtEvents = boughtEvents
                .GroupBy(c => c.InsertDate.Date)
                .OrderBy(g => g.Key)
                .Select(g => new ConsumptionDateChartPoint
                {
                    Date = g.Key.ToString("yyyy-MM-dd"),
                    Value = g.Sum(c => (double)(c.Quantity ?? 1))
                }).ToList();

            // Consumption behaviour
            model.TimesConsumed = consumedEvents.Count;
            model.TotalQuantity = consumedEvents.Sum(c => (double)(c.Quantity ?? 1));
            if (consumedEvents.Count > 0)
            {
                model.AvgQuantityPerEvent = Math.Round(model.TotalQuantity / consumedEvents.Count, 2);
                model.FirstConsumedDate = consumedEvents.First().InsertDate;
                model.LastConsumedDate = consumedEvents.Last().InsertDate;
                double _consumedSpanDays = (model.LastConsumedDate.Value - model.FirstConsumedDate.Value).TotalDays;
                model.AvgUnitsPerMonth = Math.Round(model.TotalQuantity / Math.Max(1.0, _consumedSpanDays / 30.44), 1);
                model.BusiestDayOfWeek = consumedEvents.GroupBy(c => c.InsertDate.DayOfWeek).OrderByDescending(g => g.Count()).First().Key.ToString();

                model.ConsumptionEvents = consumedEvents
                    .GroupBy(c => c.InsertDate.Date)
                    .OrderBy(g => g.Key)
                    .Select(g => new ConsumptionDateChartPoint
                    {
                        Date = g.Key.ToString("yyyy-MM-dd"),
                        Value = g.Sum(c => (double)(c.Quantity ?? 1))
                    }).ToList();
            }

            // Consumption speed: gaps between consecutive consumptions
            var _gaps = new List<double>();
            for (int i = 1; i < consumedEvents.Count; i++)
            {
                double _gapDays = (consumedEvents[i].InsertDate - consumedEvents[i - 1].InsertDate).TotalDays;
                _gaps.Add(_gapDays);
                model.IntervalSeries.Add(new ConsumptionDateChartPoint
                {
                    Date = consumedEvents[i].InsertDate.ToString("yyyy-MM-dd HH:mm:ss"),
                    Value = Math.Round(_gapDays, 2)
                });
            }

            if (_gaps.Count > 0)
            {
                model.AvgDaysBetweenConsumptions = Math.Round(_gaps.Average(), 1);
                var _sortedGaps = _gaps.OrderBy(g => g).ToList();
                model.MedianDaysBetweenConsumptions = Math.Round(_sortedGaps[_sortedGaps.Count / 2], 1);
                model.FastestGapDays = Math.Round(_sortedGaps.First(), 1);
                model.SlowestGapDays = Math.Round(_sortedGaps.Last(), 1);

                var _recentGaps = _gaps.Skip(Math.Max(0, _gaps.Count - 5)).ToList();
                model.RecentAvgDaysBetween = Math.Round(_recentGaps.Average(), 1);

                if (_gaps.Count >= 3)
                {
                    if (model.RecentAvgDaysBetween < model.AvgDaysBetweenConsumptions * 0.8)
                    {
                        model.SpeedTrend = "Speeding up";
                    }
                    else if (model.RecentAvgDaysBetween > model.AvgDaysBetweenConsumptions * 1.2)
                    {
                        model.SpeedTrend = "Slowing down";
                    }
                    else
                    {
                        model.SpeedTrend = "Stable";
                    }
                }

                double _spanDays = (model.LastConsumedDate.Value - model.FirstConsumedDate.Value).TotalDays;
                if (_spanDays >= 1)
                {
                    model.UnitsPerWeek = Math.Round(model.TotalQuantity / (_spanDays / 7.0), 2);
                }

                double _paceDays = model.RecentAvgDaysBetween ?? model.AvgDaysBetweenConsumptions.Value;
                model.NextExpectedConsumption = model.LastConsumedDate.Value.AddDays(_paceDays);
            }

            // Price fluctuations
            if (productId.HasValue)
            {
                var _stores = db.Stores.ToList();

                var _priceUpdatesQuery = db.ProductPricesUpdates.Where(p => p.ProductId == productId.Value);
                if (_rangeStart.HasValue)
                {
                    DateTime _s = _rangeStart.Value;
                    _priceUpdatesQuery = _priceUpdatesQuery.Where(p => p.CreateDate >= _s);
                }
                if (_rangeEnd.HasValue)
                {
                    DateTime _e = _rangeEnd.Value;
                    _priceUpdatesQuery = _priceUpdatesQuery.Where(p => p.CreateDate <= _e);
                }
                var _priceUpdates = _priceUpdatesQuery.OrderBy(p => p.CreateDate).ToList();
                model.PriceUpdatesCount = _priceUpdates.Count;
                model.PriceHistory = _priceUpdates.Select(p => new ProductPricePoint
                {
                    Date = p.CreateDate.ToString("yyyy-MM-dd HH:mm:ss"),
                    Price = p.NewPrice,
                    Store = p.StoreId.HasValue ? (_stores.Where(s => s.Id == p.StoreId.Value).Select(s => s.Name).FirstOrDefault() ?? ("Store " + p.StoreId.Value)) : "Unknown store"
                }).ToList();

                var _allPrices = _priceUpdates.Select(p => p.NewPrice).Concat(_priceUpdates.Select(p => p.OldPrice)).ToList();
                if (productRow != null && productRow.Price.HasValue)
                {
                    _allPrices.Add(productRow.Price.Value);
                }
                if (_allPrices.Count > 0)
                {
                    model.MinPrice = Math.Round(_allPrices.Min(), 2);
                    model.MaxPrice = Math.Round(_allPrices.Max(), 2);
                    model.AvgPrice = Math.Round(_allPrices.Average(), 2);
                }

                model.StorePrices = db.StoreProducts.Where(sp => sp.ProductId == productId.Value && sp.Price != null)
                    .Select(sp => new { sp.StoreId, sp.Price, sp.LastSuccessfulUpdateDate, sp.UpdateDate })
                    .ToList()
                    .Select(sp => new StoreCurrentPrice
                    {
                        Store = _stores.Where(s => s.Id == sp.StoreId).Select(s => s.Name).FirstOrDefault() ?? ("Store " + sp.StoreId),
                        Price = sp.Price,
                        UpdateDate = sp.LastSuccessfulUpdateDate ?? sp.UpdateDate
                    })
                    .OrderBy(sp => sp.Price)
                    .ToList();
            }

            // Insights
            if (model.AvgDaysBetweenConsumptions.HasValue)
            {
                model.Insights.Add(string.Format("You consume {0} on average every {1:0.#} days (median {2:0.#} days).",
                    model.ProductName, model.AvgDaysBetweenConsumptions, model.MedianDaysBetweenConsumptions));
                model.Insights.Add(string.Format("Fastest repeat consumption: {0:0.#} days; longest pause: {1:0.#} days.", model.FastestGapDays, model.SlowestGapDays));
            }
            if (!string.IsNullOrEmpty(model.SpeedTrend) && model.SpeedTrend != "Stable")
            {
                model.Insights.Add(string.Format("{0}: the last consumptions happened every {1:0.#} days vs the overall average of {2:0.#} days.",
                    model.SpeedTrend, model.RecentAvgDaysBetween, model.AvgDaysBetweenConsumptions));
            }
            if (model.NextExpectedConsumption.HasValue)
            {
                model.Insights.Add(string.Format("At the current pace the next consumption is expected around {0:dd-MM-yyyy}.", model.NextExpectedConsumption));
            }
            if (model.TimesConsumed > 0)
            {
                model.Insights.Add(string.Format("Consumed mostly on {0}, with an average of {1:0.##} units per consumption.", model.BusiestDayOfWeek, model.AvgQuantityPerEvent));
            }
            if (model.AvgUnitsPerMonth.HasValue)
            {
                model.Insights.Add(string.Format("Average consumption: {0:0.#} units per month.", model.AvgUnitsPerMonth));
            }
            if (model.TimesBought > 0)
            {
                model.Insights.Add(string.Format("Bought {0:0.#} units across {1} purchases (last purchase on {2:dd-MM-yyyy}){3}.",
                    model.TotalBoughtQuantity, model.TimesBought, model.LastBoughtDate,
                    model.TotalQuantity > 0 ? string.Format(" — {0:0.#}% of the bought units are already consumed", model.TotalQuantity * 100.0 / model.TotalBoughtQuantity) : ""));
            }
            if (model.MinPrice.HasValue && model.MaxPrice.HasValue && model.MinPrice.Value > 0 && model.MaxPrice > model.MinPrice)
            {
                model.Insights.Add(string.Format("Price fluctuated between {0:0.00}€ and {1:0.00}€ ({2:0.#}% swing) across {3} price updates.",
                    model.MinPrice, model.MaxPrice, (model.MaxPrice - model.MinPrice) * 100.0 / model.MinPrice, model.PriceUpdatesCount));
            }
            if (model.CurrentPrice.HasValue && model.AvgPrice.HasValue && model.AvgPrice.Value > 0)
            {
                double _vsAvg = (model.CurrentPrice.Value - model.AvgPrice.Value) * 100.0 / model.AvgPrice.Value;
                if (Math.Abs(_vsAvg) >= 1)
                {
                    model.Insights.Add(string.Format("Current price ({0:0.00}€) is {1:0.#}% {2} the average observed price ({3:0.00}€).",
                        model.CurrentPrice, Math.Abs(_vsAvg), _vsAvg >= 0 ? "above" : "below", model.AvgPrice));
                }
            }

            return View(model);
        }

        [Authorize]
        public ActionResult TotalSavings(string userId = "", int pageSize = 40, int page = 1)
        {
            using (SpiroStockManagementEntities db = new SpiroStockManagementEntities())
            {
                if (!string.IsNullOrEmpty(userId))
                {
                    return View(db.UserTotalSavings.Where(c => c.UserId == userId).OrderByDescending(c => c.CreateDate).Skip((page - 1) * pageSize).Take(pageSize).ToList());
                }
                else
                {
                    return View(db.UserTotalSavings.OrderByDescending(c => c.CreateDate).Skip((page - 1) * pageSize).Take(pageSize).ToList());
                }
            }
        }


        [Authorize]
        public ActionResult TotalSavingsReports(string userId, string dateStart = "", string dateEnd = "")
        {
            DateTime _startDate = (dateStart != string.Empty) ? DateTime.Parse(dateStart) : DateTime.MinValue;
            DateTime _endDate = (dateEnd != string.Empty) ? DateTime.Parse(dateEnd) : DateTime.MinValue;
            using (SpiroStockManagementEntities db = new SpiroStockManagementEntities())
            {
                if (_startDate == DateTime.MinValue)
                {
                    return View(db.UserTotalSavings.Where(c => c.UserId == userId).OrderByDescending(c => c.CreateDate).ToList());
                }
                else
                {
                    DateTime _startDateParsed = new DateTime(_startDate.Year, _startDate.Month, _startDate.Day, 0, 0, 0);
                    DateTime _endDateParsed = new DateTime(_endDate.Year, _endDate.Month, _endDate.Day, 23, 59, 59);

                    //var _list = db.UserTotalSavings.Where(c => c.UserId == userId).OrderByDescending(c => c.CreateDate).ToList();
                    //var _newList = new List<UserTotalSavings>();
                    //for (int i = 0; i < _list.Count; i++)
                    //{
                    //    var _item = _list[i];
                    //    var _nextItem = _list[i + 1];

                    //    TimeSpan _ts = _item. 
                    //}
                    var _data = db.UserTotalSavings.Where(c => c.UserId == userId && c.CreateDate >= _startDateParsed && c.CreateDate <= _endDateParsed).OrderByDescending(c => c.CreateDate).ToList();
                    return View(_data);

                }


            }
        }
    }
}
