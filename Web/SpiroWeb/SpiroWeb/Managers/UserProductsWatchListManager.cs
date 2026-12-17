using ClassLibrary1;
using SpiroWeb.Helpers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace SpiroWeb.Managers
{
    public static class UserProductsWatchListManager
    {
        static public List<Models.UserProductListCompleteModel2> GetAll(string userId)
        {
            try
            {
                using (SpiroStockManagementEntities db = new SpiroStockManagementEntities())
                {
                    if (userId != string.Empty)
                    {
                        db.Configuration.AutoDetectChangesEnabled = true;
                        db.Set<StoreProducts>().AsNoTracking();

                        List<Models.UserProductListCompleteModel2> combinedLists = new List<Models.UserProductListCompleteModel2>();

                        var _userProductsWatchList = db.UserProductsWatchList.Where(c => c.UserId == userId);

                        var _userProductsWatchListInnerJoin =
                            from userWatchListProduct in _userProductsWatchList
                            join prod in db.Products on userWatchListProduct.ProductId equals prod.Id
                            orderby userWatchListProduct.Id descending
                            select new Models.UserProductListCompleteModel2
                            {
                                Id = userWatchListProduct.Id,
                                ProductId = prod.Id,
                                Brand = prod.Brand,
                                ItemType = "watchList",
                                Name = prod.Name,
                                Weight = prod.Weight,
                                Category = prod.CategoryString,
                                Price = 0
                            };

                        if (_userProductsWatchListInnerJoin.Count() > 0)
                        {
                            combinedLists.AddRange(_userProductsWatchListInnerJoin);
                        }

                        //VERY IMPORTANT - CLEAR StorePRoductsCache
                        db.StoreProducts.Local.ToList().ForEach(c =>
                        {
                            db.Entry(c).State = EntityState.Detached;
                        });

                        foreach (var productCombined in combinedLists)
                        {
                            var _userProductStores = from m in db.StoreProducts where m.ProductId == productCombined.ProductId select m;
                            db.Set<StoreProducts>().AsNoTracking();
                            if (_userProductStores.Count() > 0)
                            {
                                foreach (var storeProduct in _userProductStores.ToList())
                                {
                                    if (productCombined.PriceList == null) productCombined.PriceList = new List<Models.StoreProduct>();

                                    //Get last price fluctuation
                                    var _lastProductPriceUpdate = db.ProductPricesUpdates.Where(c => c.ProductId == productCombined.ProductId && c.StoreId == storeProduct.StoreId).OrderByDescending(c => c.CreateDate).FirstOrDefault();
                                    string _lastPriceChange = "";
                                    if (_lastProductPriceUpdate != null)
                                    {
                                        if (_lastProductPriceUpdate.NewPrice > _lastProductPriceUpdate.OldPrice) _lastPriceChange = "up";
                                        if (_lastProductPriceUpdate.NewPrice < _lastProductPriceUpdate.OldPrice) _lastPriceChange = "down";
                                        if (_lastProductPriceUpdate.NewPrice == _lastProductPriceUpdate.OldPrice) _lastPriceChange = "same";
                                    }

                                    productCombined.PriceList.Add(new Models.StoreProduct
                                    {
                                        Id = storeProduct.Id,
                                        Price = Math.Round(storeProduct.Price.Value, 2),
                                        StoreId = storeProduct.StoreId,
                                        Url = storeProduct.Url,
                                        CreatedByUserId = storeProduct.UserId,
                                        NeedsUpdate = ((storeProduct.NeedsUpdate.HasValue) ? storeProduct.NeedsUpdate.Value : false),
                                        LastPriceChange = _lastPriceChange,
                                        OnlineProductId = storeProduct.OnlineProductId,
                                        UpdateDate = (storeProduct.UpdateDate.HasValue) ? storeProduct.UpdateDate.Value : DateTime.MinValue
                                    });
                                }
                            }
                        }
                        return combinedLists;
                    }
                    return new List<Models.UserProductListCompleteModel2>();
                }
            }
            catch (Exception ex)
            {
                Logger.Debug(ex.Message);
                return new List<Models.UserProductListCompleteModel2>();
            }
        }

        static public List<UserProductsWatchList> GetProductIdsOfUser(string userId)
        {
            try
            {
                using (SpiroStockManagementEntities db = new SpiroStockManagementEntities())
                {
                    if (userId != string.Empty)
                    {
                        var _userProductsWatchList = db.UserProductsWatchList.Where(c => c.UserId == userId);
                        return _userProductsWatchList.ToList();
                    }
                    return new List<UserProductsWatchList>();
                }
            }
            catch (Exception ex)
            {
                Logger.Debug(ex.Message);
                return new List<UserProductsWatchList>();
            }
        }

        static public UserProductsWatchList Create(string userId, int productId)
        {
            try
            {
                using (SpiroStockManagementEntities db = new SpiroStockManagementEntities())
                {
                    var _existsUserProductsWatchList = db.UserProductsWatchList.Where(c => c.UserId.Equals(userId) && c.ProductId.Equals(productId)).FirstOrDefault();
                    if (_existsUserProductsWatchList == null)
                    {
                        UserProductsWatchList _newUserProductsWatchList = new UserProductsWatchList();
                        _newUserProductsWatchList.UserId = userId;
                        _newUserProductsWatchList.ProductId = productId;
                        _newUserProductsWatchList.CreateDate = DateTime.Now;
                        db.UserProductsWatchList.Add(_newUserProductsWatchList);
                        db.SaveChanges();
                        return _newUserProductsWatchList;
                    }
                    else
                    {
                        return _existsUserProductsWatchList;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Debug(ex.Message);
                return null;
            }
        }

        static public bool Delete(string userId, int productId)
        {
            try
            {
                using (SpiroStockManagementEntities db = new SpiroStockManagementEntities())
                {
                    var _existsUserProductsWatchList = db.UserProductsWatchList.Where(c => c.UserId.Equals(userId) && c.ProductId == productId).FirstOrDefault();
                    if (_existsUserProductsWatchList != null)
                    {
                        db.UserProductsWatchList.Remove(_existsUserProductsWatchList);
                        db.SaveChanges();
                        return true;
                    }
                    return false;
                }
            }
            catch (Exception ex)
            {
                Logger.Debug(ex.Message);
                return false;
            }
        }
    }
}
