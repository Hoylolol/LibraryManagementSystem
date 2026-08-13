using Modules.Services;
using Modules.Interfaces;
using Modules.Model;
using System.Data;
using System.Text.Json;
using Modules.Classes;

namespace Modules.Intergrations;

public class LoanHandler : ILoanService
{
    private readonly string _tableName = "Loan";
    private readonly string _bookTableName = "Book";

    private readonly IDbConnection _connection;
    private readonly IDbConnectionService _dbConnectionService;
    private readonly ILocalStorageService _localStorageService;

    public LoanHandler(IDbConnection connection, IDbConnectionService dbConnectionService, ILocalStorageService localStorageService)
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
            actionResult = await _localStorageService.SelectAsync<Loan>(_tableName);
        else
        {
            string query = $"SELECT * FROM {_tableName}";
            actionResult = _dbConnectionService.ExecuteQuery(_connection, query);
        }

        result.IsSuccess = actionResult.IsSuccess;
        result.Response = actionResult.Response;

        return result;
    }

    // Borrowing: creates the loan row and takes one copy out of Book.AvailableQuantity.
    public async Task<EndpointResponse> Insert(LoanRequest request)
    {
        var result = new EndpointResponse();
        ActionResponse actionResult;

        if (_localStorageService.IsLocal())
        {
            var books = await _localStorageService.SelectAsync<Book>(_bookTableName);
            var bookRecords = JsonSerializer.Deserialize<List<Book>>(books.Response) ?? [];
            var book = bookRecords.FirstOrDefault(b => b.Id == request.BookId);

            if (book == null)
            {
                result.IsSuccess = false;
                result.Response = "Book not found.";
                return result;
            }

            if (book.AvailableQuantity <= 0)
            {
                result.IsSuccess = false;
                result.Response = "No available copies to borrow.";
                return result;
            }

            book.AvailableQuantity -= 1;
            var bookUpdateResult = await _localStorageService.UpdateAsync(_bookTableName, book);
            if (!bookUpdateResult.IsSuccess)
            {
                result.IsSuccess = false;
                result.Response = bookUpdateResult.Response;
                return result;
            }

            var loans = await _localStorageService.SelectAsync<Loan>(_tableName);
            var loanRecords = JsonSerializer.Deserialize<List<Loan>>(loans.Response) ?? [];
            var newId = loanRecords.Count > 0 ? loanRecords.Max(l => l.Id) + 1 : 1;

            var loan = new Loan
            {
                Id = newId,
                BookId = request.BookId,
                MemberId = request.MemberId,
                BorrowedAt = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(request.LoanPeriodDays),
                ReturnedAt = null
            };

            actionResult = await _localStorageService.InsertAsync(_tableName, loan);
        }
        else
        {
            string decrementQuery = $"UPDATE {_bookTableName} SET AvailableQuantity = AvailableQuantity - 1 " +
                                     "WHERE Id = @BookId AND AvailableQuantity > 0";
            var decrementParam = new Dictionary<string, object> { ["@BookId"] = request.BookId };
            var decrementResult = _dbConnectionService.ExecuteQuery(_connection, decrementQuery, decrementParam);

            if (!decrementResult.IsSuccess)
            {
                result.IsSuccess = false;
                result.Response = "No available copies to borrow.";
                return result;
            }

            string insertQuery = $"INSERT INTO {_tableName} (BookId, MemberId, BorrowedAt, DueDate) " +
                                  "VALUES (@BookId, @MemberId, @BorrowedAt, @DueDate)";
            var insertParam = new Dictionary<string, object>
            {
                ["@BookId"] = request.BookId,
                ["@MemberId"] = request.MemberId,
                ["@BorrowedAt"] = DateTime.UtcNow,
                ["@DueDate"] = DateTime.UtcNow.AddDays(request.LoanPeriodDays)
            };
            actionResult = _dbConnectionService.ExecuteQuery(_connection, insertQuery, insertParam);
        }

        result.IsSuccess = actionResult.IsSuccess;
        result.Response = actionResult.Response;

        return result;
    }

    // Returning: stamps ReturnedAt and gives the copy back to Book.AvailableQuantity.
    public async Task<EndpointResponse> Return(LoanRequest request)
    {
        var result = new EndpointResponse();
        ActionResponse actionResult;

        if (_localStorageService.IsLocal())
        {
            var loans = await _localStorageService.SelectAsync<Loan>(_tableName);
            var loanRecords = JsonSerializer.Deserialize<List<Loan>>(loans.Response) ?? [];
            var loan = loanRecords.FirstOrDefault(l => l.Id == request.Id);

            if (loan == null)
            {
                result.IsSuccess = false;
                result.Response = "Loan not found.";
                return result;
            }

            if (loan.ReturnedAt != null)
            {
                result.IsSuccess = false;
                result.Response = "Loan has already been returned.";
                return result;
            }

            loan.ReturnedAt = DateTime.UtcNow;
            actionResult = await _localStorageService.UpdateAsync(_tableName, loan);

            if (actionResult.IsSuccess)
            {
                var books = await _localStorageService.SelectAsync<Book>(_bookTableName);
                var bookRecords = JsonSerializer.Deserialize<List<Book>>(books.Response) ?? [];
                var book = bookRecords.FirstOrDefault(b => b.Id == loan.BookId);

                if (book != null)
                {
                    book.AvailableQuantity = Math.Min(book.Quantity, book.AvailableQuantity + 1);
                    await _localStorageService.UpdateAsync(_bookTableName, book);
                }
            }
        }
        else
        {
            string returnQuery = $"UPDATE {_tableName} SET ReturnedAt = @ReturnedAt " +
                                  "WHERE Id = @Id AND ReturnedAt IS NULL";
            var returnParam = new Dictionary<string, object>
            {
                ["@Id"] = request.Id,
                ["@ReturnedAt"] = DateTime.UtcNow
            };
            actionResult = _dbConnectionService.ExecuteQuery(_connection, returnQuery, returnParam);

            if (actionResult.IsSuccess)
            {
                string incrementQuery = $"UPDATE {_bookTableName} SET AvailableQuantity = AvailableQuantity + 1 " +
                                         $"WHERE Id = (SELECT BookId FROM {_tableName} WHERE Id = @Id) " +
                                         "AND AvailableQuantity < Quantity";
                var incrementParam = new Dictionary<string, object> { ["@Id"] = request.Id };
                _dbConnectionService.ExecuteQuery(_connection, incrementQuery, incrementParam);
            }
        }

        result.IsSuccess = actionResult.IsSuccess;
        result.Response = actionResult.Response;

        return result;
    }

    public async Task<EndpointResponse> Delete(LoanRequest request)
    {
        var result = new EndpointResponse();
        ActionResponse actionResult;

        if (_localStorageService.IsLocal())
            actionResult = await _localStorageService.DeleteAsync<Loan>(_tableName, l => l.Id == request.Id);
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