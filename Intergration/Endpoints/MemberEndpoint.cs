using Modules.Extensions;
using Modules.Model;
using Modules.Interfaces;
using Modules.Validation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Builder;

namespace Modules.Endpoints
{
    public class MemberEndpoint
    {
        private static string endpoint = "/Member";
        private static string tag = "For Member";

        public static void Register(IEndpointRouteBuilder app)
        {
            var thisApp = app.MapGroup(endpoint).WithTags(tag);

            thisApp.MapPostWithValidation<IMemberService, MemberRequest>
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

            thisApp.MapPostWithValidation<IMemberService, MemberRequest>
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
                MemberValidator.ValidateInsert
            );

            thisApp.MapPostWithValidation<IMemberService, MemberRequest>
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
                MemberValidator.ValidateUpdate
            );

            thisApp.MapPostWithValidation<IMemberService, MemberRequest>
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
                MemberValidator.ValidateDelete
            );
        }
    }
}