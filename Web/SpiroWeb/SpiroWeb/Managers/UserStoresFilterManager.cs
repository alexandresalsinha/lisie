using ClassLibrary1;
using SpiroWeb.Helpers;
using System;
using System.Data.SqlClient;
using System.Linq;

namespace SpiroWeb.Managers
{
    public static class UserStoresFilterManager
    {
        //returns the comma separated list of EXCLUDED store ids (empty string = no filter, all stores visible)
        static public string GetUserStoresFilter(string userId)
        {
            using (SpiroStockManagementEntities db = new SpiroStockManagementEntities())
            {
                var _storeIds = db.Database.SqlQuery<string>(
                    "SELECT StoreIds FROM dbo.UserStoresFilter WHERE UserId = @userId",
                    new SqlParameter("@userId", userId)).FirstOrDefault();

                return _storeIds ?? string.Empty;
            }
        }

        static public int SetUserStoresFilter(string userId, string storeIds)
        {
            using (SpiroStockManagementEntities db = new SpiroStockManagementEntities())
            {
                try
                {
                    var _rows = db.Database.ExecuteSqlCommand(
                        "UPDATE dbo.UserStoresFilter SET StoreIds = @storeIds, UpdateDate = GETDATE() WHERE UserId = @userId",
                        new SqlParameter("@storeIds", storeIds),
                        new SqlParameter("@userId", userId));

                    if (_rows == 0)
                    {
                        db.Database.ExecuteSqlCommand(
                            "INSERT INTO dbo.UserStoresFilter (UserId, StoreIds, CreateDate) VALUES (@userId, @storeIds, GETDATE())",
                            new SqlParameter("@userId", userId),
                            new SqlParameter("@storeIds", storeIds));
                    }

                    return 1;
                }
                catch (Exception ex)
                {
                    Logger.Debug(ex.Message);
                    return -1;
                }
            }
        }
    }
}
