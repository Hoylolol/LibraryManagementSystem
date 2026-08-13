using Microsoft.Extensions.Configuration;
using Modules.Classes;
using Modules.Interfaces;
using System.Text.Json;

namespace Modules.Intergrations;

public class LocalStorageHandler : ILocalStorageService
{
    private readonly IConfiguration _configuration;

    private readonly string _dataPath;
    private readonly bool _isLocal;

    public LocalStorageHandler(IConfiguration configuration)
    {
        _configuration = configuration;

        _dataPath = Path.Combine(AppContext.BaseDirectory, "LocalData");
        _isLocal = _configuration["Environment"] == "local";
    }

    public bool IsLocal() => _isLocal;

    public async Task<ActionResponse> SelectAsync<T>(
        string tableName)
    {
        try
        {
            var filePath = GetFilePath(tableName);

            if (!File.Exists(filePath))
            {
                return new ActionResponse
                {
                    IsSuccess = true,
                    Response = "[]"
                };
            }

            var json =
                await File.ReadAllTextAsync(filePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new ActionResponse
                {
                    IsSuccess = true,
                    Response = "[]"
                };
            }

            // Validate that the JSON is actually
            // deserializable as List<T>.
            JsonSerializer.Deserialize<List<T>>(json);

            return new ActionResponse
            {
                IsSuccess = true,
                Response = json
            };
        }
        catch (Exception ex)
        {
            return new ActionResponse
            {
                IsSuccess = false,
                Response = ex.Message
            };
        }
    }

    public async Task<ActionResponse> InsertAsync<T>(
        string tableName,
        T data)
    {
        try
        {
            var selectResponse =
                await SelectAsync<T>(tableName);

            if (!selectResponse.IsSuccess)
            {
                return selectResponse;
            }

            var records =
                JsonSerializer.Deserialize<List<T>>(
                    selectResponse.Response) ?? [];

            records.Add(data);

            return await SaveAsync(
                tableName,
                records);
        }
        catch (Exception ex)
        {
            return new ActionResponse
            {
                IsSuccess = false,
                Response = ex.Message
            };
        }
    }

    public async Task<ActionResponse> UpdateAsync<T>(
        string tableName,
        T data)
    {
        try
        {
            var selectResponse =
                await SelectAsync<T>(tableName);

            if (!selectResponse.IsSuccess)
            {
                return selectResponse;
            }

            var records =
                JsonSerializer.Deserialize<List<T>>(
                    selectResponse.Response) ?? [];

            // Match on the "Id" property by convention -
            // every model in this project exposes one.
            var idProperty = typeof(T).GetProperty("Id");
            if (idProperty == null)
            {
                return new ActionResponse
                {
                    IsSuccess = false,
                    Response = $"{typeof(T).Name} has no Id property to match on."
                };
            }

            var targetId = idProperty.GetValue(data);
            var index = records.FindIndex(r => Equals(idProperty.GetValue(r), targetId));

            if (index == -1)
            {
                return new ActionResponse
                {
                    IsSuccess = false,
                    Response = "Record not found."
                };
            }

            records[index] = data;

            return await SaveAsync(
                tableName,
                records);
        }
        catch (Exception ex)
        {
            return new ActionResponse
            {
                IsSuccess = false,
                Response = ex.Message
            };
        }
    }

    public async Task<ActionResponse> DeleteAsync<T>(
        string tableName,
        Predicate<T> predicate)
    {
        try
        {
            var selectResponse =
                await SelectAsync<T>(tableName);

            if (!selectResponse.IsSuccess)
            {
                return selectResponse;
            }

            var records =
                JsonSerializer.Deserialize<List<T>>(
                    selectResponse.Response) ?? [];

            var originalCount = records.Count;

            records.RemoveAll(predicate);

            if (records.Count == originalCount)
            {
                return new ActionResponse
                {
                    IsSuccess = false,
                    Response = "Record not found."
                };
            }

            return await SaveAsync(
                tableName,
                records);
        }
        catch (Exception ex)
        {
            return new ActionResponse
            {
                IsSuccess = false,
                Response = ex.Message
            };
        }
    }

    private async Task<ActionResponse> SaveAsync<T>(
        string tableName,
        List<T> records)
    {
        try
        {
            Directory.CreateDirectory(_dataPath);

            var json =
                JsonSerializer.Serialize(
                    records,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });

            await File.WriteAllTextAsync(
                GetFilePath(tableName),
                json);

            return new ActionResponse
            {
                IsSuccess = true,
                Response = json
            };
        }
        catch (Exception ex)
        {
            return new ActionResponse
            {
                IsSuccess = false,
                Response = ex.Message
            };
        }
    }

    private string GetFilePath(string tableName)
    {
        return Path.Combine(
            _dataPath,
            $"{tableName}.json");
    }
}