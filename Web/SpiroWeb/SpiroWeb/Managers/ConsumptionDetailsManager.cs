using ClassLibrary1;
using SpiroWeb.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SpiroWeb.Managers
{
    // JSON counterpart of UserProductsListsController.ConsumptionDetails (MVC view),
    // used by the mobile app. Same computations; insights in Portuguese.
    public static class ConsumptionDetailsManager
    {
        private static readonly string[] _dateFilterFormats = { "dd-MM-yyyy", "d-M-yyyy", "yyyy-MM-dd" };

        private static readonly string[] _weekDaysPt = { "domingo", "segunda-feira", "terça-feira", "quarta-feira", "quinta-feira", "sexta-feira", "sábado" };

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

        private static List<ConsumedHistoryRow> GetConsumedHistoryRows(SpiroStockManagementEntities db, string userId, DateTime? rangeStart, DateTime? rangeEnd, int? productId, string productName, string listName)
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

        public static ProductConsumptionDetailApiModel GetDetail(string userId, int? productId, string productName, string dateStart, string dateEnd, string type)
        {
            using (SpiroStockManagementEntities db = new SpiroStockManagementEntities())
            {
                DateTime? _rangeStart, _rangeEnd;
                ParseDateRange(dateStart, dateEnd, out _rangeStart, out _rangeEnd);

                string _typeFilter = (type == "consumed" || type == "bought") ? type : "";

                var events = GetConsumedHistoryRows(db, userId, _rangeStart, _rangeEnd, productId, productName, _typeFilter == "" ? null : _typeFilter);

                if (events.Count == 0)
                {
                    if (!_rangeStart.HasValue && !_rangeEnd.HasValue && _typeFilter == "")
                    {
                        return null;
                    }

                    // Nothing in the filtered range: empty state so the app can clear the filter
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
                    return new ProductConsumptionDetailApiModel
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
                        History = new List<ConsumptionEventRow>()
                    };
                }

                var productRow = events.FirstOrDefault(c => c.ProductId != null);

                var model = new ProductConsumptionDetailApiModel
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

                // Complete history of this product (consumed + bought, newest first);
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
                model.History = _eventRows.OrderByDescending(r => r.InsertDate).ToList();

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
                    model.BusiestDayOfWeek = _weekDaysPt[(int)consumedEvents.GroupBy(c => c.InsertDate.DayOfWeek).OrderByDescending(g => g.Count()).First().Key];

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
                            model.SpeedTrend = "A acelerar";
                        }
                        else if (model.RecentAvgDaysBetween > model.AvgDaysBetweenConsumptions * 1.2)
                        {
                            model.SpeedTrend = "A abrandar";
                        }
                        else
                        {
                            model.SpeedTrend = "Estável";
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
                        Store = p.StoreId.HasValue ? (_stores.Where(s => s.Id == p.StoreId.Value).Select(s => s.Name).FirstOrDefault() ?? ("Loja " + p.StoreId.Value)) : "Loja desconhecida"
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
                            Store = _stores.Where(s => s.Id == sp.StoreId).Select(s => s.Name).FirstOrDefault() ?? ("Loja " + sp.StoreId),
                            Price = sp.Price,
                            UpdateDate = sp.LastSuccessfulUpdateDate ?? sp.UpdateDate
                        })
                        .OrderBy(sp => sp.Price)
                        .ToList();
                }

                // Insights (Portuguese, mirroring the web view)
                if (model.AvgDaysBetweenConsumptions.HasValue)
                {
                    model.Insights.Add(string.Format("Consomes {0} em média a cada {1:0.#} dias (mediana de {2:0.#} dias).",
                        model.ProductName, model.AvgDaysBetweenConsumptions, model.MedianDaysBetweenConsumptions));
                    model.Insights.Add(string.Format("Repetição mais rápida: {0:0.#} dias; maior pausa: {1:0.#} dias.", model.FastestGapDays, model.SlowestGapDays));
                }
                if (!string.IsNullOrEmpty(model.SpeedTrend) && model.SpeedTrend != "Estável")
                {
                    model.Insights.Add(string.Format("{0}: os últimos consumos aconteceram a cada {1:0.#} dias vs a média geral de {2:0.#} dias.",
                        model.SpeedTrend, model.RecentAvgDaysBetween, model.AvgDaysBetweenConsumptions));
                }
                if (model.NextExpectedConsumption.HasValue)
                {
                    model.Insights.Add(string.Format("Ao ritmo atual, o próximo consumo é esperado por volta de {0:dd-MM-yyyy}.", model.NextExpectedConsumption));
                }
                if (model.TimesConsumed > 0)
                {
                    model.Insights.Add(string.Format("Consumido sobretudo a(o) {0}, com uma média de {1:0.##} unidades por consumo.", model.BusiestDayOfWeek, model.AvgQuantityPerEvent));
                }
                if (model.AvgUnitsPerMonth.HasValue)
                {
                    model.Insights.Add(string.Format("Consumo médio: {0:0.#} unidades por mês.", model.AvgUnitsPerMonth));
                }
                if (model.TimesBought > 0)
                {
                    model.Insights.Add(string.Format("Compraste {0:0.#} unidades em {1} compras (última compra em {2:dd-MM-yyyy}){3}.",
                        model.TotalBoughtQuantity, model.TimesBought, model.LastBoughtDate,
                        model.TotalQuantity > 0 ? string.Format(" — {0:0.#}% das unidades compradas já foram consumidas", model.TotalQuantity * 100.0 / model.TotalBoughtQuantity) : ""));
                }
                if (model.MinPrice.HasValue && model.MaxPrice.HasValue && model.MinPrice.Value > 0 && model.MaxPrice > model.MinPrice)
                {
                    model.Insights.Add(string.Format("O preço variou entre {0:0.00}€ e {1:0.00}€ ({2:0.#}% de variação) ao longo de {3} atualizações de preço.",
                        model.MinPrice, model.MaxPrice, (model.MaxPrice - model.MinPrice) * 100.0 / model.MinPrice, model.PriceUpdatesCount));
                }
                if (model.CurrentPrice.HasValue && model.AvgPrice.HasValue && model.AvgPrice.Value > 0)
                {
                    double _vsAvg = (model.CurrentPrice.Value - model.AvgPrice.Value) * 100.0 / model.AvgPrice.Value;
                    if (Math.Abs(_vsAvg) >= 1)
                    {
                        model.Insights.Add(string.Format("O preço atual ({0:0.00}€) está {1:0.#}% {2} do preço médio observado ({3:0.00}€).",
                            model.CurrentPrice, Math.Abs(_vsAvg), _vsAvg >= 0 ? "acima" : "abaixo", model.AvgPrice));
                    }
                }

                return model;
            }
        }
    }
}
