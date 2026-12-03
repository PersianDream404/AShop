using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace Modules.Article.Presentation.Endpoints;

internal static class ArticleEndpointHelpers
{
    public static bool TryGetUserId(HttpContext httpContext, out long userId)
    {
        var value = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)
                    ?? httpContext.User.FindFirstValue("UserId");

        return long.TryParse(value, out userId) && userId > 0;
    }
}
