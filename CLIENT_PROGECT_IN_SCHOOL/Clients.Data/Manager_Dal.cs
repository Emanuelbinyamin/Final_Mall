using Clients.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clients.Data
{
    public class Manager_Dal
    {
        const string TABLE_NAME = "Table_Manager";

        public static async Task<IEnumerable<Manager>> GetAll()
        {
            string sql = $@"
               SELECT {TABLE_NAME}.[Id], {TABLE_NAME}.[Name], {TABLE_NAME}.[Email], {TABLE_NAME}.[Password]
               FROM {TABLE_NAME}";

            var managers = await _Dal.QuerySql<Manager>(
                    sql,
                    new Type[] { typeof(Manager) },
                      objects =>
                      {
                          var manager = (Manager)objects[0];
                          return manager;
                      },
                    splitOn: "Id"
            );
            return managers;
        }
        public static async Task<Manager> GetByEmail(string email)
        {
            string sql = $@"
        SELECT {TABLE_NAME}.[Id], {TABLE_NAME}.[Name], {TABLE_NAME}.[Email], {TABLE_NAME}.[Password]
        FROM {TABLE_NAME}
        WHERE {TABLE_NAME}.[Email] = @Email"; 

            var managers = await _Dal.QuerySql<Manager>(
                sql,
                new Type[] { typeof(Manager) },
                objects =>
                {
                    var manager = (Manager)objects[0];
                    return manager;
                },
                new { Email = email }, // Pass parameter here
                splitOn: "Id"
            );

            return managers.FirstOrDefault();
        }
        public static async Task<Manager> GetByPassword(string password)
        {
            string sql = $@"
        SELECT {TABLE_NAME}.[Id], {TABLE_NAME}.[Name], {TABLE_NAME}.[Email], {TABLE_NAME}.[Password]
        FROM {TABLE_NAME}
        WHERE {TABLE_NAME}.[Password] = @Password"; 

            var managers = await _Dal.QuerySql<Manager>(
                sql,
                new Type[] { typeof(Manager) },
                objects =>
                {
                    var manager = (Manager)objects[0];
                    return manager;
                },
                new { Password = password }, // Pass parameter here
                splitOn: "Id"
            );

            return managers.FirstOrDefault();
        }


        public static async Task Insert(Manager curManager)
        {
            string sql = $@"INSERT INTO {TABLE_NAME} (Name, Email, Password) 
                            VALUES (@Name, @Email, @Password)";

            await _Dal.ExecuteSql(sql, new
            {
                curManager.Name,
                curManager.Email,
                curManager.Password
            });
        }

        public static async Task Update(int id, Manager curManager)
        {
            string sql = $@"UPDATE {TABLE_NAME} SET 
                            Name = @Name, 
                            Email = @Email, 
                            Password = @Password
                            WHERE Id = @Id";

            await _Dal.ExecuteSql(sql, new
            {
                curManager.Name,
                curManager.Email,
                curManager.Password,
                Id = id
            });
        }
    }
}

