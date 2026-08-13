using Modules.Extensions;
using Modules.Model;
using Modules.Interfaces;
using Modules.Validation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Builder;

namespace Modules.Endpoints
{
    public class BookEndpoint
    {
        private static string endpoint = "/Book";
        private static string tag = "For Book";

        public static void Register(IEndpointRouteBuilder app)
        {
            var thisApp = app.MapGroup(endpoint).WithTags(tag);

            thisApp.MapPostWithValidation<IBookService, BookRequest>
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

            thisApp.MapPostWithValidation<IBookService, BookRequest>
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
                BookValidator.ValidateInsert
            );

            thisApp.MapPostWithValidation<IBookService, BookRequest>
            (
                $"Update",
                async (service, request) =>
                {
                    var result = await service.Update(request);
                    var response = result.IsSuccess
                        ? Results.Ok(result)
                        : Results.BadRequest(result);

                    return response;
                },
                BookValidator.ValidateUpdate
            );

            thisApp.MapPostWithValidation<IBookService, BookRequest>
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
                BookValidator.ValidateDelete
            );
        }
    }
}