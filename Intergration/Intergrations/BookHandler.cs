using Modules.Services;
using Modules.Interfaces;
using Modules.Model;
using System.Data;
using System.Text.Json;
using Modules.Classes;

namespace Modules.Intergrations;

public class BookHandler : IBookService
{
    private readonly string _tableName = "Book";

    private readonly IDbConnection _connection;
    private readonly IDbConnectionService _dbConnectionService;
    private readonly ILocalStorageService _localStorageService;

    public BookHandler(IDbConnection connection, IDbConnectionService dbConnectionService, ILocalStorageService localStorageService)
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
            actionResult = await _localStorageService.SelectAsync<Book>(_tableName);
        else
        {
            string query = $"SELECT * FROM {_tableName}";
            actionResult = _dbConnectionService.ExecuteQuery(_connection, query);
        }

        result.IsSuccess = actionResult.IsSuccess;
        result.Response = actionResult.Response;

        return result;
    }

    public async Task<EndpointResponse> Insert(BookRequest request)
    {
        var result = new EndpointResponse();
        ActionResponse actionResult;

        if (_localStorageService.IsLocal())
        {
            var existing = await _localStorageService.SelectAsync<Book>(_tableName);
            var records = JsonSerializer.Deserialize<List<Book>>(existing.Response) ?? [];
            var newId = records.Count > 0 ? records.Max(r => r.Id) + 1 : 1;

            var book = new Book
            {
                Id = newId,
                ISBN = request.ISBN,
                Title = request.Title,
                AuthorId = request.AuthorId,
                PublishedYear = request.PublishedYear,
                Quantity = request.Quantity,
                AvailableQuantity = request.Quantity
            };

            actionResult = await _localStorageService.InsertAsync(_tableName, book);
        }
        else
        {
            string query = $"INSERT INTO {_tableName} (ISBN, Title, AuthorId, PublishedYear, Quantity, AvailableQuantity) " +
                            "VALUES (@ISBN, @Title, @AuthorId, @PublishedYear, @Quantity, @Quantity)";
            var param = new Dictionary<string, object>
            {
                ["@ISBN"] = request.ISBN,
                ["@Title"] = request.Title,
                ["@AuthorId"] = request.AuthorId,
                ["@PublishedYear"] = request.PublishedYear,
                ["@Quantity"] = request.Quantity
            };
            actionResult = _dbConnectionService.ExecuteQuery(_connection, query, param);
        }

        result.IsSuccess = actionResult.IsSuccess;
        result.Response = actionResult.Response;

        return result;
    }

    public async Task<EndpointResponse> Update(BookRequest request)
    {
        var result = new EndpointResponse();
        ActionResponse actionResult;

        if (_localStorageService.IsLocal())
        {
            var existing = await _localStorageService.SelectAsync<Book>(_tableName);
            var records = JsonSerializer.Deserialize<List<Book>>(existing.Response) ?? [];
            var current = records.FirstOrDefault(r => r.Id == request.Id);

            var book = new Book
            {
                Id = request.Id,
                ISBN = request.ISBN,
                Title = request.Title,
                AuthorId = request.AuthorId,
                PublishedYear = request.PublishedYear,
                Quantity = request.Quantity,
                // Preserve how many are currently out on loan.
                AvailableQuantity = current != null
                    ? Math.Max(0, request.Quantity - (current.Quantity - current.AvailableQuantity))
                    : request.Quantity
            };

            actionResult = await _localStorageService.UpdateAsync(_tableName, book);
        }
        else
        {
            string query = $"UPDATE {_tableName} SET ISBN = @ISBN, Title = @Title, AuthorId = @AuthorId, " +
                            "PublishedYear = @PublishedYear, " +
                            "AvailableQuantity = AvailableQuantity + (@Quantity - Quantity), Quantity = @Quantity " +
                            "WHERE Id = @Id";
            var param = new Dictionary<string, object>
            {
                ["@Id"] = request.Id,
                ["@ISBN"] = request.ISBN,
                ["@Title"] = request.Title,
                ["@AuthorId"] = request.AuthorId,
                ["@PublishedYear"] = request.PublishedYear,
                ["@Quantity"] = request.Quantity
            };
            actionResult = _dbConnectionService.ExecuteQuery(_connection, query, param);
        }

        result.IsSuccess = actionResult.IsSuccess;
        result.Response = actionResult.Response;

        return result;
    }

    public async Task<EndpointResponse> Delete(BookRequest request)
    {
        var result = new EndpointResponse();
        ActionResponse actionResult;

        if (_localStorageService.IsLocal())
            actionResult = await _localStorageService.DeleteAsync<Book>(_tableName, b => b.Id == request.Id);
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