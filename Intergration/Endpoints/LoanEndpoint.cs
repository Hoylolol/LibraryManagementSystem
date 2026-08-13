using Modules.Extensions;
using Modules.Model;
using Modules.Interfaces;
using Modules.Validation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Builder;

namespace Modules.Endpoints
{
    public class LoanEndpoint
    {
        private static string endpoint = "/Loan";
        private static string tag = "For Loan";

        public static void Register(IEndpointRouteBuilder app)
        {
            var thisApp = app.MapGroup(endpoint).WithTags(tag);

            thisApp.MapPostWithValidation<ILoanService, LoanRequest>
            (
                $"InquiryAll",
                async (service, request) =>
                {
                    var result = await service.InquiryAll();
                    var response = result.IsSuccess
                        ? Results.Ok(result)
                        : Results.BadRequest(result);

                    return response;
                },
                _ => null
            );

            // Borrowing a book.
            thisApp.MapPostWithValidation<ILoanService, LoanRequest>
            (
                $"Insert",
                async (service, request) =>
                {
                    var result = await service.Insert(request);
                    var response = result.IsSuccess
                        ? Results.Ok(result)
                        : Results.BadRequest(result);

                    return response;
                },
                LoanValidator.ValidateInsert
            );

            // Returning a book.
            thisApp.MapPostWithValidation<ILoanService, LoanRequest>
            (
                $"Return",
                async (service, request) =>
                {
                    var result = await service.Return(request);
                    var response = result.IsSuccess
                        ? Results.Ok(result)
                        : Results.BadRequest(result);

                    return response;
                },
                LoanValidator.ValidateReturn
            );

            thisApp.MapPostWithValidation<ILoanService, LoanRequest>
            (
                $"Delete",
                async (service, request) =>
                {
                    var result = await service.Delete(request);
                    var response = result.IsSuccess
                        ? Results.Ok(result)
                        : Results.BadRequest(result);

                    return response;
                },
                LoanValidator.ValidateDelete
            );
        }
    }
}