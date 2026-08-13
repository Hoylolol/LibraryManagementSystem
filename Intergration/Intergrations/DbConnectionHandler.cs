using Modules.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using Modules.Classes;
using Newtonsoft.Json;

namespace Modules.Intergrations
{
    public class DbConnectionHandler : IDbConnectionService
    {
        private readonly IConfiguration _configuration;
        private readonly string? _connString;

        public DbConnectionHandler(IConfiguration configuration)
        {
            _configuration = configuration;
            _connString = _configuration.GetConnectionString("DefaultConnection") ?? "";
        }

        public IDbConnection CreateConnection() => new SqlConnection(_connString);

        public ActionResponse ExecuteQuery(IDbConnection conn, string query, Dictionary<string, object>? param = null)
        {
            var objActionResponse = new ActionResponse();

            try
            {
                if (string.IsNullOrWhiteSpace(query))
                    return new ActionResponse() { IsSuccess = false, Response = "Query cannot be empty or null." };

                string queryType = VerifyQueryType(query);
                if (string.IsNullOrWhiteSpace(queryType))
                    return new ActionResponse() { IsSuccess = false, Response = "Invalid query type." };

                var establishConnResponse = EstablishConnection(conn);
                if (!establishConnResponse.IsSuccess)
                    return establishConnResponse;

                using var sqlCmd = conn.CreateCommand();
                sqlCmd.CommandText = query;

                // Add parameters if present
                if (param != null)
                {
                    foreach (var item in param)
                    {
                        var sqlParam = sqlCmd.CreateParameter();
                        sqlParam.ParameterName = item.Key;
                        sqlParam.Value = item.Value ?? DBNull.Value;

                        sqlCmd.Parameters.Add(sqlParam);
                    }
                }

                switch (queryType.ToLowerInvariant())
                {
                    case "select":
                        var resultList = new List<Dictionary<string, object>>();
                        using (var reader = sqlCmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var row = new Dictionary<string, object>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    row[reader.GetName(i)] = reader.GetValue(i);
                                }
                                resultList.Add(row);
                            }
                        }

                        objActionResponse.IsSuccess = resultList.Count > 0;
                        objActionResponse.Response = resultList.Count > 0
                            ? JsonConvert.SerializeObject(resultList)
                            : "No records found.";
                        break;

                    case "insert":
                    case "update":
                    case "delete":
                        int affectedRows = sqlCmd.ExecuteNonQuery();
                        objActionResponse.IsSuccess = affectedRows > 0;
                        objActionResponse.Response = affectedRows > 0
                            ? $"Successfully {queryType} ({affectedRows}) record(s)."
                            : $"Failed to {queryType} records.";
                        break;

                    default:
                        objActionResponse.IsSuccess = false;
                        objActionResponse.Response = "Unsupported query type.";
                        break;
                }
            }
            catch (Exception ex)
            {
                objActionResponse.IsSuccess = false;
                objActionResponse.Response = $"Exception Error: {ex.Message}";
            }

            return objActionResponse;
        }

        private ActionResponse EstablishConnection(IDbConnection conn)
        {
            ActionResponse objActionResponse = new ActionResponse();

            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                objActionResponse.IsSuccess = conn.State == ConnectionState.Open;
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                objActionResponse.IsSuccess = false;
                objActionResponse.Response = $"Exception Error: {ex}";
            }

            return objActionResponse;
        }

        private string VerifyQueryType(string query)
        {
            var trimmed = query.TrimStart().ToLowerInvariant();

            if (trimmed.StartsWith("select")) return "select";
            if (trimmed.StartsWith("insert")) return "insert";
            if (trimmed.StartsWith("update")) return "update";
            if (trimmed.StartsWith("delete")) return "delete";

            return string.Empty;
        }
    }
}
