using System.Data.SqlClient;
using Dapper;


public class _Dal
{
    //משנים לפי שם הקובץ שלכם
    private const string DB_NAME = "Db_Clients";
    //משנים לפי שם הפרויקט שלכם שבו נמצא קובץ מסד הנתונים
    private const string DATA_PROJECT_NAME = "Clients.Data";

    private static string GetConnectionString()
    {
        string dbName = DB_NAME;
        if (!dbName.Contains(".mdf")) dbName += ".mdf";

        //בניית מחרוזת הקישור
        string curAttachDbFilename = $@"{Directory.GetParent(Environment.CurrentDirectory)}\{DATA_PROJECT_NAME}\{dbName}";

        string cString = $@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename={curAttachDbFilename};Integrated Security=True";

        return cString;
    }



    public static async Task<IEnumerable<T>> QuerySql<T>(string sql, object parameters = null)//שליפת מידע
    {
        string _connectionString = GetConnectionString();
        var connection = new SqlConnection(_connectionString);// from the sqlClient. the connection to the database.

        try
        {
            await connection.OpenAsync();
            var result = await connection.QueryAsync<T>(sql, parameters);// using dapper: receives sql. returns a list of T.
            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return null;
        }
        finally
        {
            await connection.CloseAsync();
        }
    }




    public static async Task<IEnumerable<T>> QuerySql<T>(string sql, Type[] types, Func<object[], T> map, object parameters = null, string splitOn = null)//שליפת מידע
    {
        string _connectionString = GetConnectionString();
        await using var connection = new SqlConnection(_connectionString);

        try
        {
            await connection.OpenAsync();

            // Use Dapper to query with dynamic mapping for arbitrary types
            var result = await connection.QueryAsync(
                sql,
                types,
                map,
                parameters,
                splitOn: splitOn);

            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return null;
        }
    }




    public static async Task ExecuteSql(string sql, object parameters)//Create, Update, Delete
    {
        string _connectionString = GetConnectionString();
        var connection = new SqlConnection(_connectionString);

        try
        {
            await connection.OpenAsync();
            // ממירה את תוכן התכונות המתאימות מהפרמטר לדוגמה:  "לקוח" לתוך הערך התואם. כמו שם לקוח...זהו.
            await connection.ExecuteAsync(sql, parameters);// using dapper: the execute makes the command to the database.
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            await connection.CloseAsync();
        }
    }
}