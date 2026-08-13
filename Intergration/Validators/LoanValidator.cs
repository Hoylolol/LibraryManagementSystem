using Modules.Model;
using Microsoft.AspNetCore.Http;

namespace Modules.Validation
{
    public class LoanValidator
    {
        public static IResult? ValidateInsert(LoanRequest request)
        {
            if (request.BookId <= 0)
                return Results.BadRequest(new { ValidationError = "BookId must be a valid Book." });

            if (request.MemberId <= 0)
                return Results.BadRequest(new { ValidationError = "MemberId must be a valid Member." });

            if (request.LoanPeriodDays <= 0)
                return Results.BadRequest(new { ValidationError = "LoanPeriodDays must be greater than 0." });

            return null;
        }

        public static IResult? ValidateReturn(LoanRequest request)
        {
            if (request.Id <= 0)
                return Results.BadRequest(new { ValidationError = "Id must be a valid Loan." });

            return null;
        }

        public static IResult? ValidateDelete(LoanRequest request)
        {
            if (request.Id <= 0)
                return Results.BadRequest(new { ValidationError = "Id must be a valid Loan." });

            return null;
        }
    }
}