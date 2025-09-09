using FOODRINK.Core.Resources;
using Microsoft.Extensions.Localization;

namespace FOODRINK.Core.Bases;
public class ResponseHandler
{
    #region Fields
    private readonly IStringLocalizer<SharedResources> _sharedResources;
    #endregion
    public ResponseHandler(IStringLocalizer<SharedResources> sharedResources)
    {
        _sharedResources = sharedResources;
    }
    public Response<T> Deleted<T>()
    {
        return new Response<T>()
        {
            StatusCode = System.Net.HttpStatusCode.OK,
            Succeeded = true,
            Message = _sharedResources[SharedResourcesKeys.Deleted]
        };
    }
    public Response<T> Success<T>(T entity, object Meta = null)
    {
        return new Response<T>()
        {
            Data = entity,
            StatusCode = System.Net.HttpStatusCode.OK,
            Succeeded = true,
            Message = _sharedResources[SharedResourcesKeys.Succeeded],
            Meta = Meta
        };
    }
    public Response<T> Unauthorized<T>()
    {
        return new Response<T>()
        {
            StatusCode = System.Net.HttpStatusCode.Unauthorized,
            Succeeded = true,
            Message = _sharedResources[SharedResourcesKeys.Unauthorized]
        };
    }
    public Response<T> BadRequest<T>(string Message = null)
    {
        return new Response<T>()
        {
            StatusCode = System.Net.HttpStatusCode.BadRequest,
            Succeeded = false,
            Message = Message == null ? "Bad Request" : Message
        };
    }

    public Response<T> NotFound<T>(string message = null)
    {
        return new Response<T>()
        {
            StatusCode = System.Net.HttpStatusCode.NotFound,
            Succeeded = false,
            Message = message == null ? _sharedResources[SharedResourcesKeys.NotFound] : message
        };
    }

    public Response<T> Created<T>(T entity, object Meta = null)
    {
        return new Response<T>()
        {
            Data = entity,
            StatusCode = System.Net.HttpStatusCode.Created,
            Succeeded = true,
            Message = _sharedResources[SharedResourcesKeys.Created],
            Meta = Meta
        };
    }
    public Response<T> UnprocessableEntity<T>(string message = null)
    {
        return new Response<T>()
        {
            StatusCode = System.Net.HttpStatusCode.UnprocessableEntity,
            Succeeded = false,
            Message = message == null ? "Unprocessable Entity" : message
        };
    }
}
