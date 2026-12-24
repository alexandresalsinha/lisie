using System;
using System.Collections.Generic;

namespace SpiroWeb.Models
{
    public class ProductPriceHistoryPointModel
    {
        public DateTime Date { get; set; }
        public double Price { get; set; }
    }

    public class ProductStorePriceHistoryModel
    {
        public int StoreId { get; set; }
        public string StoreName { get; set; }
        public List<ProductPriceHistoryPointModel> Points { get; set; }
    }
}
