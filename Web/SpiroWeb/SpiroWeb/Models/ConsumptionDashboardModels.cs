using PagedList;
using System;
using System.Collections.Generic;

namespace SpiroWeb.Models
{
    public class ConsumptionChartPoint
    {
        public string Label { get; set; }
        public double Value { get; set; }
    }

    public class ConsumptionDateChartPoint
    {
        public string Date { get; set; }
        public double Value { get; set; }
    }

    // Lightweight projection of a UserProductsListHistory row + product info.
    // Used instead of loading full entities so the Products.Picture blob is never transferred.
    public class ConsumedHistoryRow
    {
        public string ListName { get; set; }
        public int? ProductId { get; set; }
        public string ProductName { get; set; }
        public string Brand { get; set; }
        public string Category { get; set; }
        public string Weight { get; set; }
        public string Barcode { get; set; }
        public DateTime? ProductCreatedDate { get; set; }
        public double? Price { get; set; }
        public int? Quantity { get; set; }
        public decimal? QuantityWeight { get; set; }
        public DateTime InsertDate { get; set; }
    }

    public class ConsumedProductSummary
    {
        public int? ProductId { get; set; }
        public string ProductName { get; set; }
        public string Brand { get; set; }
        public string Category { get; set; }
        public double TotalQuantity { get; set; }
        public int TimesConsumed { get; set; }
        public int TimesBought { get; set; }
        public double TotalBoughtQuantity { get; set; }
        public DateTime FirstConsumedDate { get; set; }
        public DateTime LastConsumedDate { get; set; }
        public double? CurrentPrice { get; set; }
        public double? EstimatedSpend { get; set; }
    }

    public class ConsumptionDashboardViewModel
    {
        public string UserId { get; set; }
        public string DateStart { get; set; }
        public string DateEnd { get; set; }
        public string OrderBy { get; set; }
        public string TypeFilter { get; set; }

        // Metrics
        public int TotalEvents { get; set; }
        public double TotalQuantity { get; set; }
        public int DistinctProducts { get; set; }
        public DateTime? FirstConsumedDate { get; set; }
        public DateTime? LastConsumedDate { get; set; }
        public double? AvgItemsPerWeek { get; set; }
        public double? AvgUnitsPerMonth { get; set; }
        public double? AvgBoughtPerMonth { get; set; }
        public string BusiestDayOfWeek { get; set; }
        public string TopCategory { get; set; }
        public double? EstimatedTotalSpend { get; set; }

        public List<string> Insights { get; set; }

        // Bought ("bought" list) metrics
        public int TotalBoughtEvents { get; set; }
        public double TotalBoughtQuantity { get; set; }

        // Chart data
        public List<ConsumptionDateChartPoint> ConsumptionPerMonth { get; set; }
        public List<ConsumptionDateChartPoint> BoughtPerMonth { get; set; }
        public List<ConsumptionChartPoint> ConsumptionByDayOfWeek { get; set; }
        public List<ConsumptionChartPoint> TopProductsChart { get; set; }

        public IPagedList<ConsumedProductSummary> MostConsumedProducts { get; set; }
    }

    public class ProductPricePoint
    {
        public string Date { get; set; }
        public double Price { get; set; }
        public string Store { get; set; }
    }

    public class StoreCurrentPrice
    {
        public string Store { get; set; }
        public double? Price { get; set; }
        public DateTime? UpdateDate { get; set; }
    }

    public class ConsumptionEventRow
    {
        public string ListName { get; set; }
        public DateTime InsertDate { get; set; }
        public int? Quantity { get; set; }
        public decimal? QuantityWeight { get; set; }
        public double? DaysSincePrevious { get; set; }
    }

    public class ProductConsumptionDetailViewModel
    {
        public string UserId { get; set; }
        public string DateStart { get; set; }
        public string DateEnd { get; set; }
        public string TypeFilter { get; set; }
        public int? ProductId { get; set; }
        public string ProductName { get; set; }
        public string Brand { get; set; }
        public string Category { get; set; }
        public string Weight { get; set; }
        public string Barcode { get; set; }
        public DateTime? ProductCreatedDate { get; set; }

        // Consumption behaviour
        public int TimesConsumed { get; set; }
        public double TotalQuantity { get; set; }
        public double AvgQuantityPerEvent { get; set; }
        public DateTime? FirstConsumedDate { get; set; }
        public DateTime? LastConsumedDate { get; set; }
        public string BusiestDayOfWeek { get; set; }

        // Buying behaviour ("bought" list)
        public int TimesBought { get; set; }
        public double TotalBoughtQuantity { get; set; }
        public DateTime? LastBoughtDate { get; set; }

        // Consumption speed
        public double? AvgDaysBetweenConsumptions { get; set; }
        public double? MedianDaysBetweenConsumptions { get; set; }
        public double? FastestGapDays { get; set; }
        public double? SlowestGapDays { get; set; }
        public double? RecentAvgDaysBetween { get; set; }
        public string SpeedTrend { get; set; }
        public double? UnitsPerWeek { get; set; }
        public double? AvgUnitsPerMonth { get; set; }
        public double? AvgBoughtPerMonth { get; set; }
        public DateTime? NextExpectedConsumption { get; set; }

        // Price fluctuations
        public double? CurrentPrice { get; set; }
        public double? MinPrice { get; set; }
        public double? MaxPrice { get; set; }
        public double? AvgPrice { get; set; }
        public int PriceUpdatesCount { get; set; }

        public List<string> Insights { get; set; }

        // Chart data
        public List<ConsumptionDateChartPoint> ConsumptionEvents { get; set; }
        public List<ConsumptionDateChartPoint> BoughtEvents { get; set; }
        public List<ConsumptionDateChartPoint> IntervalSeries { get; set; }
        public List<ProductPricePoint> PriceHistory { get; set; }
        public List<StoreCurrentPrice> StorePrices { get; set; }

        // All products consumed by the user (paginated)
        // Consumption events of this product for this user (paginated, newest first)
        public IPagedList<ConsumptionEventRow> ConsumptionHistory { get; set; }
    }

    // JSON shape of ConsumptionDetails for the mobile app: same data as the MVC view,
    // but the history comes complete (newest first) instead of paginated
    public class ProductConsumptionDetailApiModel : ProductConsumptionDetailViewModel
    {
        public List<ConsumptionEventRow> History { get; set; }
    }
}
