using Clients.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clients.Data
{
    public class Report_Dal
    {
        private const string TABLE_NAME = "Table_Report";


        public static async Task Insert(Report report)
        {
            string sql = $@"
            INSERT INTO {TABLE_NAME} 
            ([Order], [Description], [DateReport], [ReportCategory], [ReportStatus], [Picture], [PriorityLevel], [ResolutionNote] ) 
            VALUES (@OrderId, @Description, @DateReport, @ReportCategory, @ReportStatus, @Picture, @PriorityLevel, @ResolutionNote)";

            await _Dal.ExecuteSql(sql, new
            {
                OrderId = report.Order.Id,
                report.Description,
                report.DateReport,
                ReportCategory = (int)report.Category,
                ReportStatus = report.Status.HasValue ? (int?)report.Status : null,
                report.Picture,
                PriorityLevel = report.Priority.HasValue ? (int?)report.Priority : null,
                report.ResolutionNote
            });
        }

        public static async Task<IEnumerable<Report>> GetAll()
        {
            string sql = @"
            SELECT 
                Table_Report.[Id], 
                Table_Report.[Description], 
                Table_Report.[DateReport], 
                Table_Report.[ReportCategory] AS Category, 
                Table_Report.[ReportStatus] AS Status, 
                Table_Report.[PriorityLevel] AS Priority,
                Table_Report.[Picture],
                Table_Report.[ResolutionNote],
                Table_Order.[Id], Table_Order.[Date], Table_Order.[Note], Table_Order.[Price], Table_Order.[RentalStartDate], Table_Order.[RentalEndDate], Table_Order.[Confirmed],
                Table_Client.[Id], Table_Client.[Email], Table_Client.[Password], Table_Client.[Name], Table_Client.[Url],
                Table_Category.[Id], Table_Category.[Name],
                Table_Store.[Id], Table_Store.[Price], Table_Store.[Picture], Table_Store.[FloorNumber], Table_Store.[StoreIn_AFloor_num],
                Table_Store.[SquareMeter], Table_Store.[Description], Table_Store.[Status],
                Store_Category1.[Id], Store_Category1.[Name],
                Store_Category2.[Id], Store_Category2.[Name],
                Store_Category3.[Id], Store_Category3.[Name]
            FROM Table_Report
            INNER JOIN Table_Order ON Table_Report.[Order] = Table_Order.[Id]
            INNER JOIN Table_Client ON Table_Order.[Client] = Table_Client.[Id]
            INNER JOIN Table_Category ON Table_Client.[Category] = Table_Category.[Id]
            INNER JOIN Table_Store ON Table_Order.[Store] = Table_Store.[Id]
            LEFT JOIN Table_Category AS Store_Category1 ON Table_Store.[Category1] = Store_Category1.[Id]
            LEFT JOIN Table_Category AS Store_Category2 ON Table_Store.[Category2] = Store_Category2.[Id]
            LEFT JOIN Table_Category AS Store_Category3 ON Table_Store.[Category3] = Store_Category3.[Id]";

            var reports = await _Dal.QuerySql<Report>(
                sql,
                new Type[] {
                    typeof(Report),
                    typeof(Order),
                    typeof(Client),
                    typeof(Category),
                    typeof(Store),
                    typeof(Category),
                    typeof(Category),
                    typeof(Category)
                },
                objects =>
                {
                    var report = (Report)objects[0];
                    var order = (Order)objects[1];
                    var client = (Client)objects[2];
                    var clientCategory = (Category)objects[3];
                    var store = (Store)objects[4];
                    var storeCat1 = objects[5] as Category;
                    var storeCat2 = objects[6] as Category;
                    var storeCat3 = objects[7] as Category;

                    client.Category = clientCategory;
                    order.Client = client;
                    store.Category1 = storeCat1;
                    store.Category2 = storeCat2;
                    store.Category3 = storeCat3;
                    order.Store = store;
                    report.Order = order;
                    return report;
                },
                splitOn: "Id"
            );

            return reports;
        }

        public static async Task Update(int id, Report report)
        {
            string sql = $@"
             UPDATE {TABLE_NAME} 
             SET 
                 [ReportStatus] = @ReportStatus, 
                 [ResolutionNote] = @ResolutionNote
             WHERE Id = @Id";

            await _Dal.ExecuteSql(sql, new
            {
                ReportStatus = report.Status.HasValue ? (int?)report.Status : null,
                report.ResolutionNote,
                Id = id
            });
        }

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
