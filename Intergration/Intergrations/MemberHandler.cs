using Modules.Services;
using Modules.Interfaces;
using Modules.Model;
using System.Data;
using System.Text.Json;
using Modules.Classes;

namespace Modules.Intergrations;

public class MemberHandler : IMemberService
{
    private readonly string _tableName = "Member";

    private readonly IDbConnection _connection;
    private readonly IDbConnectionService _dbConnectionService;
    private readonly ILocalStorageService _localStorageService;

    public MemberHandler(IDbConnection connection, IDbConnectionService dbConnectionService, ILocalStorageService localStorageService)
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
            actionResult = await _localStorageService.SelectAsync<Member>(_tableName);
        else
        {
            string query = $"SELECT * FROM {_tableName}";
            actionResult = _dbConnectionService.ExecuteQuery(_connection, query);
        }

        result.IsSuccess = actionResult.IsSuccess;
        result.Response = actionResult.Response;

        return result;
    }

    public async Task<EndpointResponse> Insert(MemberRequest request)
    {
        var result = new EndpointResponse();
        ActionResponse actionResult;

        if (_localStorageService.IsLocal())
        {
            var existing = await _localStorageService.SelectAsync<Member>(_tableName);
            var records = JsonSerializer.Deserialize<List<Member>>(existing.Response) ?? [];
            var newId = records.Count > 0 ? records.Max(r => r.Id) + 1 : 1;

            var member = new Member
            {
                Id = newId,
                MemberNumber = request.MemberNumber,
                Name = request.Name,
                Email = request.Email,
                Phone = request.Phone,
                RegisteredAt = DateTime.UtcNow,
                IsActive = true
            };

            actionResult = await _localStorageService.InsertAsync(_tableName, member);
        }
        else
        {
            string query = $"INSERT INTO {_tableName} (MemberNumber, Name, Email, Phone, RegisteredAt, IsActive) " +
                            "VALUES (@MemberNumber, @Name, @Email, @Phone, @RegisteredAt, @IsActive)";
            var param = new Dictionary<string, object>
            {
                ["@MemberNumber"] = request.MemberNumber,
                ["@Name"] = request.Name,
                ["@Email"] = request.Email,
                ["@Phone"] = (object?)request.Phone ?? DBNull.Value,
                ["@RegisteredAt"] = DateTime.UtcNow,
                ["@IsActive"] = true
            };
            actionResult = _dbConnectionService.ExecuteQuery(_connection, query, param);
        }

        result.IsSuccess = actionResult.IsSuccess;
        result.Response = actionResult.Response;

        return result;
    }

    public async Task<EndpointResponse> Update(MemberRequest request)
    {
        var result = new EndpointResponse();
        ActionResponse actionResult;

        if (_localStorageService.IsLocal())
        {
            var existing = await _localStorageService.SelectAsync<Member>(_tableName);
            var records = JsonSerializer.Deserialize<List<Member>>(existing.Response) ?? [];
            var current = records.FirstOrDefault(r => r.Id == request.Id);

            var member = new Member
            {
                Id = request.Id,
                MemberNumber = request.MemberNumber,
                Name = request.Name,
                Email = request.Email,
                Phone = request.Phone,
                RegisteredAt = current?.RegisteredAt ?? DateTime.UtcNow,
                IsActive = current?.IsActive ?? true
            };

            actionResult = await _localStorageService.UpdateAsync(_tableName, member);
        }
        else
        {
            string query = $"UPDATE {_tableName} SET MemberNumber = @MemberNumber, Name = @Name, " +
                            "Email = @Email, Phone = @Phone WHERE Id = @Id";
            var param = new Dictionary<string, object>
            {
                ["@Id"] = request.Id,
                ["@MemberNumber"] = request.MemberNumber,
                ["@Name"] = request.Name,
                ["@Email"] = request.Email,
                ["@Phone"] = (object?)request.Phone ?? DBNull.Value
            };
            actionResult = _dbConnectionService.ExecuteQuery(_connection, query, param);
        }

        result.IsSuccess = actionResult.IsSuccess;
        result.Response = actionResult.Response;

        return result;
    }

    public async Task<EndpointResponse> Delete(MemberRequest request)
    {
        var result = new EndpointResponse();
        ActionResponse actionResult;

        if (_localStorageService.IsLocal())
            actionResult = await _localStorageService.DeleteAsync<Member>(_tableName, m => m.Id == request.Id);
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