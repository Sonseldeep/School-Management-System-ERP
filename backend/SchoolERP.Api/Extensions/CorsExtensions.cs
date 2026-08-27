namespace SchoolERP.Api.Extensions;


public static class CorsExtensions
{
    private const string AngularClientPolicy = "AngularClient";

    public static IServiceCollection AddAngularCors(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddCors(options =>
        {
            options.AddPolicy(AngularClientPolicy, policy =>
            {
                var allowedOrigins = configuration
                    .GetSection("Cors:AllowedOrigins")
                    .Get<string[]>() ?? [];

                policy.WithOrigins(allowedOrigins)
                      .AllowAnyHeader()
                      .AllowAnyMethod()
                      .AllowCredentials();
            });
        });

        return services;
    }

    // Wraps UseCors so Program.cs never needs to know the policy name string.
    public static IApplicationBuilder UseAngularCors(this IApplicationBuilder app) =>
        app.UseCors(AngularClientPolicy);
}
