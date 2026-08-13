using Modules.Classes;
using System.Data;

namespace Modules.Interfaces
{
    public interface ILocalStorageService
    {
        bool IsLocal();
        Task<ActionResponse> SelectAsync<T>(string tableName);
        Task<ActionResponse> InsertAsync<T>(string tableName, T data);
        Task<ActionResponse> UpdateAsync<T>(string tableName, T data);
        Task<ActionResponse> DeleteAsync<T>(string tableName, Predicate<T> predicate);
    }
}
