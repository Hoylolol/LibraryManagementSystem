using Modules.Classes;
using Modules.Services;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Modules.Models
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
    }
}
