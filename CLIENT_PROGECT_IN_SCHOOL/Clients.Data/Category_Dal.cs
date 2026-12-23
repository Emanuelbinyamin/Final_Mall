using Clients.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clients.Data
{
    public class Category_Dal
    {
        const string TABLE_NAME = "Table_Category";
        public static async Task<IEnumerable<Category>> GetAll()
        {

            string sql = $"SELECT * FROM {TABLE_NAME}";

            var Categories = await _Dal.QuerySql<Category>(sql);

            return Categories;
        }

        public static async Task Insert(Category curCategory)
        {
            string sql = $"INSERT INTO {TABLE_NAME} (Name) " +
                         "VALUES (@Name)";

            await _Dal.ExecuteSql(sql, new
            {
                curCategory.Name,
            });
        }

        public static async Task Update(int id, Category curCategory)
        {
            string sql = $"UPDATE {TABLE_NAME} SET Name = @Name WHERE Id = @Id";

            await _Dal.ExecuteSql(sql, new
            {
                curCategory.Name,
                id
            });
        }


        public static async Task Delete(int id)
        {
            string sql = $"DELETE FROM {TABLE_NAME} WHERE Id = @Id";
            await _Dal.ExecuteSql(sql, new { Id = id });
        }

    }
}
