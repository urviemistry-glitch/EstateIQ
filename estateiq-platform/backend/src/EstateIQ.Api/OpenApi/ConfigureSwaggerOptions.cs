using Asp.Versioning.ApiExplorer;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace EstateIQ.Api.OpenApi;

/// <summary>
/// Creates one OpenAPI document per discovered API version.
/// </summary>
public sealed class ConfigureSwaggerOptions(IApiVersionDescriptionProvider provider)
    : IConfigureOptions<SwaggerGenOptions>
{
    public void Configure(SwaggerGenOptions options)
    {
        foreach (var description in provider.ApiVersionDescriptions)
        {
            options.SwaggerDoc(
                description.GroupName,
                new OpenApiInfo
                {
                    Title = "EstateIQ API",
                    Version = description.ApiVersion.ToString(),
                    Description = "EstateIQ platform API. Phase 0 exposes infrastructure status only."
                });
        }
    }
}
