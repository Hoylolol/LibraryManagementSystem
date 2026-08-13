using Modules.Model;
using Microsoft.AspNetCore.Http;

namespace Modules.Validation
{
    public class MemberValidator
    {
        public static IResult? ValidateInsert(MemberRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                return Results.BadRequest(new { ValidationError = "Name cannot be null or empty." });

            if (string.IsNullOrWhiteSpace(request.Email))
                return Results.BadRequest(new { ValidationError = "Email cannot be null or empty." });

            if (string.IsNullOrWhiteSpace(request.MemberNumber))
                return Results.BadRequest(new { ValidationError = "MemberNumber cannot be null or empty." });

            return null;
        }

        public static IResult? ValidateUpdate(MemberRequest request)
        {
            if (request.Id <= 0)
                return Results.BadRequest(new { ValidationError = "Id must be a valid Member." });

            return ValidateInsert(request);
        }

        public static IResult? ValidateDelete(MemberRequest request)
        {
            if (request.Id <= 0)
                return Results.BadRequest(new { ValidationError = "Id must be a valid Member." });

            return null;
        }
    }
}