using Clients.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clients.Data
{
    public class _Order_Dal
    {
        const string TABLE_NAME = "Table_Order";

        public static async Task<IEnumerable<Order>> GetAll()
        {
            string sql = $@"
        SELECT {TABLE_NAME}.[Id], {TABLE_NAME}.[Date], {TABLE_NAME}.[Note], {TABLE_NAME}.[Price], {TABLE_NAME}.[RentalStartDate], {TABLE_NAME}.[RentalEndDate], {TABLE_NAME}.[Confirmed],
            Table_Client.[Id], Table_Client.[Email], Table_Client.[Password], Table_Client.[Name], Table_Client.[Url],
            Table_Category.[Id], Table_Category.[Name],
              Table_Store.[Id], Table_Store.[Price], Table_Store.[Picture], Table_Store.[FloorNumber], Table_Store.[StoreIn_AFloor_num],
              Table_Store.[SquareMeter], Table_Store.[Description], Table_Store.[Status],
              Store_Category1.[Id], Store_Category1.[Name],
              Store_Category2.[Id], Store_Category2.[Name],
              Store_Category3.[Id], Store_Category3.[Name]
        FROM {TABLE_NAME}
              INNER JOIN Table_Client ON {TABLE_NAME}.[Client] = Table_Client.[Id]
              INNER JOIN Table_Category ON Table_Client.[Category] = Table_Category.[Id]
              INNER JOIN Table_Store ON {TABLE_NAME}.[Store] = Table_Store.[Id]
              LEFT JOIN Table_Category AS Store_Category1 ON Table_Store.[Category1] = Store_Category1.[Id]
              LEFT JOIN Table_Category AS Store_Category2 ON Table_Store.[Category2] = Store_Category2.[Id]
              LEFT JOIN Table_Category AS Store_Category3 ON Table_Store.[Category3] = Store_Category3.[Id]";

            // Execute the query with explicit splitOn using the correct aliases
            var orders = await _Dal.QuerySql<Order>(
                  sql,
                  new Type[] { 
                      typeof(Order), 
                      typeof(Client), 
                      typeof(Category),        
                      typeof(Store),       // Store details
                      typeof(Category),    // Store Category1 (can't be null)
                      typeof(Category),    // Store Category2 (may be null)
                      typeof(Category)     // Store Category3 (may be null)
                               },
                  objects =>
                  {
                      var order = (Order)objects[0];
                      var client = (Client)objects[1];
                      var category = (Category)objects[2];
                      var store = (Store)objects[3];
                      var storeCat1 = objects[4] as Category;
                      var storeCat2 = objects[5] as Category;
                      var storeCat3 = objects[6] as Category;
                      client.Category = category;
                      order.Client = client;
                      // Map the store object with its categories (if any)
                      store.Category1 = storeCat1;
                      store.Category2 = storeCat2;
                      store.Category3 = storeCat3;
                      order.Store = store;
                      return order;
                  },
                  splitOn: "Id"
              );

            return orders;
        }


        public static async Task Insert(Order curOrder)
        {
            string sql = "INSERT INTO Table_Order ([Date], [Client], [Note], [Store], [Price],[RentalStartDate] ,[RentalEndDate], [Confirmed]) VALUES(@Date, @ClientId, @Note, @StoreId, @Price, @RentalStartDate, @RentalEndDate, @Confirmed)";

            await _Dal.ExecuteSql(sql, new { curOrder.Date, ClientId = curOrder.Client.Id, curOrder.Note, StoreId = curOrder.Store.Id, curOrder.Price, curOrder.RentalStartDate, curOrder.RentalEndDate, curOrder.Confirmed });
        }

        public static async Task Update(int id, Order curOrder)
        {
            string sql = $@"
        UPDATE {TABLE_NAME} 
        SET 
            [Date] = @Date, 
            [Client] = @ClientId, 
            [Note] = @Note,
            [Store] = @StoreId,
            [Price] = @Price,
            [RentalStartDate] = @RentalStartDate,
            [RentalEndDate] = @RentalEndDate,
            [Confirmed] = @Confirmed
        WHERE Id = @Id";

            int ClientId = curOrder.Client.Id;
            await _Dal.ExecuteSql(sql, new
            {
                curOrder.Date,
                curOrder.Note,
                ClientId,
                StoreId = curOrder.Store.Id,
                Price = curOrder.Price,
                RentalStartDate = curOrder.RentalStartDate,
                RentalEndDate = curOrder.RentalEndDate,
                Confirmed = curOrder.Confirmed,
                curOrder.Id
            });
        }

        public static async Task Delete(int id)
        {
            string sql = "DELETE FROM Table_Order WHERE Id = @Id";
            await _Dal.ExecuteSql(sql, new { Id = id });
        }
        public static async Task DeleteAll()
        {
            string sql = $"DELETE FROM {TABLE_NAME}";
            await _Dal.ExecuteSql(sql, new { });
        }

    }
}
