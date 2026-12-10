using System.Text.Json.Serialization;
using Microsoft.OpenApi.Models;

namespace InvestmentCreditCard.API.Extensions;

public static class ApiServiceCollectionExtensions
{
    public const string FrontendCorsPolicy = "Frontend";

    public static IServiceCollection AddApi(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers()
            .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
        services.AddProblemDetails();

        var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
        var allowAnyLoopbackOrigin = configuration.GetValue<bool>("Cors:AllowAnyLoopbackOrigin");
        services.AddCors(options => options.AddPolicy(FrontendCorsPolicy, policy => policy
            .SetIsOriginAllowed(origin => allowedOrigins.Contains(origin, StringComparer.OrdinalIgnoreCase)
                                          || (allowAnyLoopbackOrigin && Uri.TryCreate(origin, UriKind.Absolute, out var uri) && uri.IsLoopback))
            .AllowAnyHeader()
            .AllowAnyMethod()));

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Investment-Backed Credit Card API",
                Version = "v1",
                Description = "Portfolios, liens and simulated investment-backed credit cards. No real payment processing."
            });
        });

        return services;
    }
}
