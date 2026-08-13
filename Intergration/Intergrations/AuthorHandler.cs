using Modules.Services;
using Modules.Interfaces;
using Modules.Model;
using System.Data;
using System.Text.Json;
using Modules.Classes;

namespace Modules.Intergrations;

public class AuthorHandler : IAuthorService
{
    private readonly string _tableName = "Author";

    private readonly IDbConnection _connection;
    private readonly IDbConnectionService _dbConnectionService;
    private readonly ILocalStorageService _localStorageService;

    public AuthorHandler(IDbConnection connection, IDbConnectionService dbConnectionService, ILocalStorageService localStorageService)
    {
        _connection = connection;
        _dbConnectionService = dbConnectionService;
        _localStorageService = localStorageService;
    }

    public async Task<EndpointResponse> InquiryAll()
    {
        var result = new EndpointResponse();
        ActionResponse actionResult;

        if (_localStorageService.IsLocal())
            actionResult = await _localStorageService.SelectAsync<Author>(_tableName);
        else
        {
            string query = $"SELECT * FROM {_tableName}";
            actionResult = _dbConnectionService.ExecuteQuery(_connection, query);
        }

        result.IsSuccess = actionResult.IsSuccess;
        result.Response = actionResult.Response;

        return result;
    }

    public async Task<EndpointResponse> Insert(AuthorRequest request)
    {
        var result = new EndpointResponse();
        ActionResponse actionResult;

        if (_localStorageService.IsLocal())
        {
            var existing = await _localStorageService.SelectAsync<Author>(_tableName);
            var records = JsonSerializer.Deserialize<List<Author>>(existing.Response) ?? [];
            var newId = records.Count > 0 ? records.Max(r => r.Id) + 1 : 1;

            var author = new Author
            {
                Id = newId,
                Name = request.Name,
                Biography = request.Biography
            };

            actionResult = await _localStorageService.InsertAsync(_tableName, author);
        }
        else
        {
            string query = $"INSERT INTO {_tableName} (Name, Biography) VALUES (@Name, @Biography)";
            var param = new Dictionary<string, object>
            {
                ["@Name"] = request.Name,
                ["@Biography"] = (object?)request.Biography ?? DBNull.Value
            };
            actionResult = _dbConnectionService.ExecuteQuery(_connection, query, param);
        }

        result.IsSuccess = actionResult.IsSuccess;
        result.Response = actionResult.Response;

        return result;
    }

    public async Task<EndpointResponse> Update(AuthorRequest request)
    {
        var result = new EndpointResponse();
        ActionResponse actionResult;

        if (_localStorageService.IsLocal())
        {
            var author = new Author
            {
                Id = request.Id,
                Name = request.Name,
                Biography = request.Biography
            };

            actionResult = await _localStorageService.UpdateAsync(_tableName, author);
        }
        else
        {
            string query = $"UPDATE {_tableName} SET Name = @Name, Biography = @Biography WHERE Id = @Id";
            var param = new Dictionary<string, object>
            {
                ["@Id"] = request.Id,
                ["@Name"] = request.Name,
                ["@Biography"] = (object?)request.Biography ?? DBNull.Value
            };
            actionResult = _dbConnectionService.ExecuteQuery(_connection, query, param);
        }

        result.IsSuccess = actionResult.IsSuccess;
        result.Response = actionResult.Response;

        return result;
    }

    public async Task<EndpointResponse> Delete(AuthorRequest request)
    {
        var result = new EndpointResponse();
        ActionResponse actionResult;

        if (_localStorageService.IsLocal())
            actionResult = await _localStorageService.DeleteAsync<Author>(_tableName, a => a.Id == request.Id);
        else
        {
            string query = $"DELETE FROM {_tableName} WHERE Id = @Id";
            var param = new Dictionary<string, object> { ["@Id"] = request.Id };
            actionResult = _dbConnectionService.ExecuteQuery(_connection, query, param);
        }

        result.IsSuccess = actionResult.IsSuccess;
        result.Response = actionResult.Response;

        return result;
    }
}