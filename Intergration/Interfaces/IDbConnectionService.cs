using System.Data;

namespace Modules.Services
{
    public interface IDbConnectionService
    {
        IDbConnection CreateConnection();
    }
}
