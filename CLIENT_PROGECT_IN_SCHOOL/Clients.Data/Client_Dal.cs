using Clients.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clients.Data
{
    public class Client_Dal
    {
        const string TABLE_NAME = "Table_Client";

        public static async Task<IEnumerable<Client>> GetAll()
        {
            string sql = $@"
        SELECT 
            {TABLE_NAME}.Id, 
            {TABLE_NAME}.Email, 
            {TABLE_NAME}.Password, 
            {TABLE_NAME}.Name,
            {TABLE_NAME}.Url,
            Table_Category.Id, 
            Table_Category.Name
        FROM {TABLE_NAME}
        INNER JOIN Table_Category ON {TABLE_NAME}.Category = Table_Category.Id";

            var clients = await _Dal.QuerySql<Client>(
            sql,
            new Type[] { typeof(Client), typeof(Category) },
            objects =>
            {
                var client = (Client)objects[0];
                var category = (Category)objects[1];
                client.Category = category;
                return client;
            },
            splitOn: "Id"
            );
            return clients;
        }
        public static async Task<Client?> GetByName(string name)
        {
            string sql = $@"
        SELECT 
            {TABLE_NAME}.Id, 
            {TABLE_NAME}.Email, 
            {TABLE_NAME}.Password, 
            {TABLE_NAME}.Name,
            {TABLE_NAME}.Url,
            Table_Category.Id, 
            Table_Category.Name
        FROM {TABLE_NAME}
            INNER JOIN Table_Category ON {TABLE_NAME}.Category = Table_Category.Id
        WHERE {TABLE_NAME}.[Name] = @Name"; 


            var clients = await _Dal.QuerySql<Client>(
            sql,
            new Type[] { typeof(Client), typeof(Category) },
            objects =>
            {
                var client = (Client)objects[0];
                var category = (Category)objects[1];
                client.Category = category;
                return client;
            },
            new { Name = name }, // Pass parameter here
            splitOn: "Id"
            );

            return clients.FirstOrDefault();
        }

        public static async Task<Client?> GetByEmail(string email)
        {
            string sql = $@"
        SELECT 
            {TABLE_NAME}.Id, 
            {TABLE_NAME}.Email, 
            {TABLE_NAME}.Password, 
            {TABLE_NAME}.Name,
            {TABLE_NAME}.Url,
            Table_Category.Id, 
            Table_Category.Name
        FROM {TABLE_NAME}
            INNER JOIN Table_Category ON {TABLE_NAME}.Category = Table_Category.Id
        WHERE {TABLE_NAME}.[Email] = @Email";


            var clients = await _Dal.QuerySql<Client>(
            sql,
            new Type[] { typeof(Client), typeof(Category) },
            objects =>
            {
                var client = (Client)objects[0];
                var category = (Category)objects[1];
                client.Category = category;
                return client;
            },
            new { Email = email }, // Pass parameter here
            splitOn: "Id"
            );

            return clients.FirstOrDefault();
        }
        public static async Task<Client?> GetByPassword(string password)
        {
            string sql = $@"
        SELECT 
            {TABLE_NAME}.Id, 
            {TABLE_NAME}.Email, 
            {TABLE_NAME}.Password, 
            {TABLE_NAME}.Name,
            {TABLE_NAME}.Url,
            Table_Category.Id, 
            Table_Category.Name
        FROM {TABLE_NAME}
            INNER JOIN Table_Category ON {TABLE_NAME}.Category = Table_Category.Id
        WHERE {TABLE_NAME}.[Password] = @Password"; 


            var clients = await _Dal.QuerySql<Client>(
            sql,
            new Type[] { typeof(Client), typeof(Category) },
            objects =>
            {
                var client = (Client)objects[0];
                var category = (Category)objects[1];
                client.Category = category;
                return client;
            },
            new { Password = password }, // Pass parameter here
            splitOn: "Id"
            );

            return clients.FirstOrDefault();
        }

        // Add a new client
        public static async Task Insert(Client curClient)
        {
            string sql = $@" INSERT INTO {TABLE_NAME} 
    (Email, Password, Name, Url, Category) 
    VALUES 
    (@Email, @Password, @Name, @Url, @Category)";


            int Category = curClient.Category.Id;
            await _Dal.ExecuteSql(sql, new
            {
                curClient.Email,
                curClient.Password,
                curClient.Name,
                curClient.Url,
                Category
            });
        }

        public static async Task Update(int id, Client curClient)
        {
            string sql = $@"UPDATE {TABLE_NAME} SET 
            Email = @Email, 
            Password = @Password, 
            Name = @Name, 
            Url = @Url,
            Category = @Category
        WHERE Id = @Id";

            int Category = curClient.Category.Id;
            int Id = curClient.Id;
            await _Dal.ExecuteSql(sql, new
            {
                curClient.Email,
                curClient.Password,
                curClient.Name,
                curClient.Url,
                Category, 
                Id // Identify which client to update
            });
        }

        public static async Task DeleteAll()
        {
            string sql = $@"DELETE FROM {TABLE_NAME}";
            await _Dal.ExecuteSql(sql, new { });
        }
    }
}
