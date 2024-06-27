using Microsoft.AspNetCore.Builder;
using SarmadMedical.WebFramework.Middlewares;

namespace SarmadMedical.WebFramework.Configuration;
public static class ApplicationBuilderExtensions
{
    public static IApplicationBuilder UseCustomExceptionHandler(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ExceptionMiddleware>();
    }

    public static IApplicationBuilder UseCorsMiddleware(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<CorsMiddleware>();
    }

    public static IApplicationBuilder UseStringSanitizer(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<StringSanitizerMiddleware>();
    }
}
