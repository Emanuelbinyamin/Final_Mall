using Clients.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clients.Data
{
    public class _Store_Dal
    {
        const string TABLE_NAME = "Table_Store";


        public static async Task<IEnumerable<Store>> GetAll()
        {
            string sql = $@"
        SELECT {TABLE_NAME}.Id, {TABLE_NAME}.Price, {TABLE_NAME}.Picture, {TABLE_NAME}.FloorNumber, 
               {TABLE_NAME}.StoreIn_AFloor_num, {TABLE_NAME}.SquareMeter, {TABLE_NAME}.Description, {TABLE_NAME}.Status,
               Table_Category1.Id, Table_Category1.Name,
               Table_Category2.Id, Table_Category2.Name,
               Table_Category3.Id, Table_Category3.Name
        FROM {TABLE_NAME}
        LEFT JOIN Table_Category AS Table_Category1 ON {TABLE_NAME}.Category1 = Table_Category1.Id
        LEFT JOIN Table_Category AS Table_Category2 ON {TABLE_NAME}.Category2 = Table_Category2.Id
        LEFT JOIN Table_Category AS Table_Category3 ON {TABLE_NAME}.Category3 = Table_Category3.Id";

            var stores = await _Dal.QuerySql<Store>(
                sql,
                new Type[] { typeof(Store), typeof(Category), typeof(Category), typeof(Category) },
                objects =>
                {
                    var store = (Store)objects[0];
                    store.Category1 = objects[1] as Category;
                    store.Category2 = objects[2] as Category;
                    store.Category3 = objects[3] as Category;
                    return store;
                },
                splitOn: "Id"
            );

            return stores;
        }

        public static async Task Insert(Store curStore)
        {
            string sql = $@"INSERT INTO {TABLE_NAME} 
    (Price, Picture, FloorNumber, StoreIn_AFloor_num, SquareMeter, Description, Status, Category1, Category2, Category3) 
    VALUES 
    (@Price, @Picture, @FloorNumber, @StoreIn_AFloor_num, @SquareMeter, @Description, @Status, @Category1Id, @Category2Id, @Category3Id)";

            await _Dal.ExecuteSql(sql, new
            {
                curStore.Price,
                curStore.Picture,
                curStore.FloorNumber,
                curStore.StoreIn_AFloor_num,
                curStore.SquareMeter,
                curStore.Description,
                curStore.status,
                Category1Id = curStore.Category1?.Id,
                Category2Id = curStore.Category2?.Id,
                Category3Id = curStore.Category3?.Id


            });
        }

        public static async Task InsertStores(Mall curMall)
        {
            // Retrieve all categories from the database once
            var allCategories = (await Category_Dal.GetAll()).ToList();
            if (!allCategories.Any())
            {
                throw new Exception("No categories available in the database.");
            }

            // Create filtered categories excluding gym/fitness
            var gymNames = new[] { "Gym", "Fitness" };
            var filteredCategories = allCategories
                .Where(c => !gymNames.Any(name => name.Equals(c.Name, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            if (!filteredCategories.Any())
            {
                throw new Exception("No non-gym/fitness categories available for regular stores.");
            }

            var storesToCreate = new List<Store>();
            int globalIndex = 0; // Global index to cycle through categories

            for (int floor = 0; floor < curMall.NumberOfFloors; floor++)
            {
                int regular, large, kiosk;
                if (floor == 0)
                {
                    regular = 41;
                    large = 2;
                    kiosk = 18;
                }
                else
                {
                    regular = 45;
                    large = 3;
                    kiosk = 23;
                }

                // Create regular stores
                for (int i = 1; i <= regular; i++)
                {
                    int categoryIndex = globalIndex % filteredCategories.Count;
                    storesToCreate.Add(new Store
                    {
                        FloorNumber = floor,
                        StoreIn_AFloor_num = i,
                        Price = 100,
                        Picture = "regular.png",
                        SquareMeter = 50,
                        Category1 = filteredCategories[categoryIndex],
                        status = Store.Status.Available,
                        Description = "Regular"
                    });
                    globalIndex++;
                }

                // Create large stores
                for (int i = 1; i <= large; i++)
                {
                    int categoryIndex = globalIndex % filteredCategories.Count;
                    storesToCreate.Add(new Store
                    {
                        FloorNumber = floor,
                        StoreIn_AFloor_num = regular + i,
                        Price = 200,
                        Picture = "large.png",
                        SquareMeter = 200,
                        Category1 = filteredCategories[categoryIndex],
                        status = Store.Status.Available,
                        Description = "Large"
                    });
                    globalIndex++;
                }

                // Create kiosks
                for (int i = 1; i <= kiosk; i++)
                {
                    int categoryIndex = globalIndex % filteredCategories.Count;
                    storesToCreate.Add(new Store
                    {
                        FloorNumber = floor,
                        StoreIn_AFloor_num = regular + large + i,
                        Price = 50,
                        Picture = "kiosk.png",
                        SquareMeter = 10,
                        Category1 = filteredCategories[categoryIndex],
                        status = Store.Status.Available,
                        Description = "Kiosk"
                    });
                    globalIndex++;
                }
            }

            // Handle gym store separately
            if (curMall.HasGym)
            {
                var gymCategory = allCategories.FirstOrDefault(c =>
                    gymNames.Any(name => name.Equals(c.Name, StringComparison.OrdinalIgnoreCase)));

                if (gymCategory == null)
                {
                    gymCategory = new Category { Name = "Gym" };
                    await Category_Dal.Insert(gymCategory);
                    allCategories.Add(gymCategory); // Add to main list but not filtered list
                }

                storesToCreate.Add(new Store
                {
                    FloorNumber = curMall.NumberOfFloors,
                    StoreIn_AFloor_num = 1,
                    Price = 10000,
                    Picture = "gym.png",
                    SquareMeter = 300,
                    Category1 = gymCategory,
                    status = Store.Status.Available,
                    Description = "Gym"
                });
            }

            foreach (var store in storesToCreate)
            {
                await Insert(store);
            }
        }

        public static async Task Update(int id, Store curStore)
        {
            string sql = $@"UPDATE {TABLE_NAME} SET 
        Price = @Price, 
        Picture = @Picture, 
        FloorNumber = @FloorNumber, 
        StoreIn_AFloor_num = @StoreIn_AFloor_num, 
        SquareMeter = @SquareMeter, 
        Description = @Description, 
        Status = @Status,
        Category1 = @Category1Id,
        Category2 = @Category2Id,
        Category3 = @Category3Id
    WHERE Id = @Id";

            await _Dal.ExecuteSql(sql, new
            {
                curStore.Price,
                curStore.Picture,
                curStore.FloorNumber,
                curStore.StoreIn_AFloor_num,
                curStore.SquareMeter,
                curStore.Description,
                curStore.status,
                Category1Id = curStore.Category1?.Id,  // Required
                Category2Id = curStore.Category2?.Id,  // Nullable
                Category3Id = curStore.Category3?.Id,  // Nullable
                Id = curStore.Id
            });
        }



        // Delete a store by ID
        public static async Task Delete(int id)
        {
            string sql = $"DELETE FROM {TABLE_NAME} WHERE Id = @Id";
            await _Dal.ExecuteSql(sql, new { Id = id });
        }

        public static async Task DeleteAll()
        {
            string sql = $"DELETE FROM {TABLE_NAME}";
            await _Dal.ExecuteSql(sql, new { });
        }
    }
}
