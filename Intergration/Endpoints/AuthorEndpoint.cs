using Modules.Extensions;
using Modules.Model;
using Modules.Interfaces;
using Modules.Validation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Builder;

namespace Modules.Endpoints
{
    public class AuthorEndpoint
    {
        private static string endpoint = "/Author";
        private static string tag = "For Author";

        public static void Register(IEndpointRouteBuilder app)
        {
            var thisApp = app.MapGroup(endpoint).WithTags(tag);

            thisApp.MapPostWithValidation<IAuthorService, AuthorRequest>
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

            thisApp.MapPostWithValidation<IAuthorService, AuthorRequest>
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
                AuthorValidator.ValidateInsert
            );

            thisApp.MapPostWithValidation<IAuthorService, AuthorRequest>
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
                AuthorValidator.ValidateUpdate
            );

            thisApp.MapPostWithValidation<IAuthorService, AuthorRequest>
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
                AuthorValidator.ValidateDelete
            );
        }
    }
}