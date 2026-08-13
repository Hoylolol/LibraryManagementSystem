using Modules.Model;
using Microsoft.AspNetCore.Http;

namespace Modules.Validation
{
    public class AuthorValidator
    {
        public static IResult? ValidateInsert(AuthorRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                return Results.BadRequest(new { ValidationError = "Name cannot be null or empty." });

            return null;
        }

        public static IResult? ValidateUpdate(AuthorRequest request)
        {
            if (request.Id <= 0)
                return Results.BadRequest(new { ValidationError = "Id must be a valid Author." });

            return ValidateInsert(request);
        }

        public static IResult? ValidateDelete(AuthorRequest request)
        {
            if (request.Id <= 0)
                return Results.BadRequest(new { ValidationError = "Id must be a valid Author." });

            return null;
        }
    }
}