using Modules.Model;
using Microsoft.AspNetCore.Http;

namespace Modules.Validation
{
    public class BookValidator
    {
        public static IResult? Validation(BookRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
                return Results.BadRequest(new
                {
                    ValidationError = "Title cannot be null or empty."
                });

            return null;
        }

        public static IResult? ValidateInsert(BookRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
                return Results.BadRequest(new { ValidationError = "Title cannot be null or empty." });

            if (string.IsNullOrWhiteSpace(request.ISBN))
                return Results.BadRequest(new { ValidationError = "ISBN cannot be null or empty." });

            if (request.AuthorId <= 0)
                return Results.BadRequest(new { ValidationError = "AuthorId must be a valid Author." });

            if (request.Quantity <= 0)
                return Results.BadRequest(new { ValidationError = "Quantity must be greater than 0." });

            return null;
        }

        public static IResult? ValidateUpdate(BookRequest request)
        {
            if (request.Id <= 0)
                return Results.BadRequest(new { ValidationError = "Id must be a valid Book." });

            return ValidateInsert(request);
        }

        public static IResult? ValidateDelete(BookRequest request)
        {
            if (request.Id <= 0)
                return Results.BadRequest(new { ValidationError = "Id must be a valid Book." });

            return null;
        }
    }
}