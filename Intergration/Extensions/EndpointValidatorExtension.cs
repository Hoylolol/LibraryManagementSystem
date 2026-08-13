using Modules.Model;
using Modules.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;

namespace Modules.Extensions
{
    public static class EndpointValidatorExtension
    {
        public static RouteHandlerBuilder MapPostWithValidation<TService, TRequest>(
        this IEndpointRouteBuilder app,
        string pattern,
        Func<TService, TRequest, Task<IResult>> handler,
        Func<TRequest, IResult?> validator)
        where TRequest : BaseRequest
        {
            return app.MapPost(pattern,
            async (TService service, TRequest request, ICancellationTokenService ctService) =>
            {
                try
                {
                    var validationResult = validator(request);
                    if (validationResult != null)
                        return validationResult;

                    ctService.CreateToken(request.CancellationTokenId, request.CancellationTimeoutSecond);

                    return await handler(service, request);
                }
                catch (OperationCanceledException)
                {
                    return Results.StatusCode(StatusCodes.Status499ClientClosedRequest);
                }
                catch (TimeoutException)
                {
                    return Results.StatusCode(StatusCodes.Status408RequestTimeout);
                }
            })
            .Accepts<TRequest>("application/json")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status408RequestTimeout)
            .Produces(StatusCodes.Status499ClientClosedRequest);
        }

        public static RouteHandlerBuilder MapGetWithValidation<TService, TRequest>(
        this IEndpointRouteBuilder app,
        string pattern,
        Func<TService, TRequest?, Task<IResult>> handler,
        Func<TRequest, IResult>? validator)
        where TRequest : BaseRequest
        {
            return app.MapGet(pattern,
            async (TService service, [AsParameters] TRequest request, ICancellationTokenService ctService) =>
            {
                try
                {
                    if (request != null && request.GetType() != typeof(object))
                    {
                        if (validator != null)
                        {
                            var validationResult = validator(request);
                            if (validationResult != null)
                                return validationResult;
                        }

                        ctService.CreateToken(request.CancellationTokenId, request.CancellationTimeoutSecond);
                    }

                    return await handler(service, request);
                }
                catch (OperationCanceledException)
                {
                    return Results.StatusCode(StatusCodes.Status499ClientClosedRequest);
                }
                catch (TimeoutException)
                {
                    return Results.StatusCode(StatusCodes.Status408RequestTimeout);
                }
            })
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status408RequestTimeout)
            .Produces(StatusCodes.Status499ClientClosedRequest);
        }
    }
}
