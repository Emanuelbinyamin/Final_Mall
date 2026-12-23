using Clients.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clients.Data
{
    public class Mall_Dal
    {
        const string TABLE_NAME = "Table_Mall";

        public static async Task<IEnumerable<Mall>> GetAll()
        {
            string sql = $@"
       SELECT {TABLE_NAME}.[Id], 
              {TABLE_NAME}.[NumberOfFloors], 
              {TABLE_NAME}.[NumberOfParkingFloors], 
              {TABLE_NAME}.[MallName],
              {TABLE_NAME}.[HasGym],
              {TABLE_NAME}.[MallLocation],
              Table_Manager.[Id], Table_Manager.[Name], Table_Manager.[Email], Table_Manager.[Password]
       FROM {TABLE_NAME}
           INNER JOIN Table_Manager ON {TABLE_NAME}.[Manager] = Table_Manager.[Id]";

            var malls = await _Dal.QuerySql<Mall>(
                sql,
                new Type[] { typeof(Mall), typeof(Manager) },
                objects =>
                {
                    var mall = (Mall)objects[0];
                    var manager = (Manager)objects[1];
                    mall.Manager = manager;

                    return mall;
                },
                splitOn: "Id"
            );
            return malls;
        }

        public static async Task Insert(Mall curMall)
        {
            // Delete all malls first
            await DeleteAllMalls_Stores_OrderStores();


            string sql = $@"INSERT INTO {TABLE_NAME} (NumberOfFloors, NumberOfParkingFloors, MallName, HasGym, MallLocation, Manager) 
                    VALUES (@NumberOfFloors, @NumberOfParkingFloors, @MallName, @HasGym, @MallLocation, @ManagerId)";

            await _Dal.ExecuteSql(sql, new
            {
                curMall.NumberOfFloors,
                curMall.NumberOfParkingFloors,
                curMall.MallName,
                curMall.HasGym,
                curMall.MallLocation,
                ManagerId = curMall.Manager.Id
            });
            await _Store_Dal.InsertStores(curMall);
        }

        // the delete is only for me - the programmer, not for the user

        public static async Task Delete(int id)
        {
            string sql = $"DELETE FROM {TABLE_NAME} WHERE Id = @Id";
            await _Dal.ExecuteSql(sql, new { Id = id });
            await DeleteAllMalls_Stores_OrderStores();
        }
        public static async Task DeleteAll()
        {
            string sql = $"DELETE FROM {TABLE_NAME}";
            await _Dal.ExecuteSql(sql, new { });
        }

        public static async Task DeleteAllMalls_Stores_OrderStores()
        {
            await Report_Dal.DeleteAll(); // first delete all reports, becase they have orders...

            await _Order_Dal.DeleteAll();// than delete all order to remove the stores...

            await _Store_Dal.DeleteAll();


            // Finally, delete mall records if needed
            await DeleteAll();

        }

    }
}

