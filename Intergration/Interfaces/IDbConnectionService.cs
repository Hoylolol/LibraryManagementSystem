using Modules.Classes;
using System.Data;

namespace Modules.Interfaces
{
    public interface IDbConnectionService
    {
        IDbConnection CreateConnection();
        ActionResponse ExecuteQuery(IDbConnection conn, string query, Dictionary<string, object>? param = null);
    }
}
