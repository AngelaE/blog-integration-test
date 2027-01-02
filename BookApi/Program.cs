using BookApi.Configuration;
using BookApi.Store;
using BookStats.Client;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddSingleton<IBookStore, InMemoryBookStore>();
builder.Services.AddSingleton<IServiceDiscovery, ServiceDiscovery>();
// Not for production: a stats service which hangs blocks the request for 100 seconds, the default timeout of HttpClient.
// Better: add a short timeout, retries and a circuit breaker with AddStandardResilienceHandler().
// See https://learn.microsoft.com/dotnet/core/resilience/http-resilience
builder.Services.AddHttpClient<IBookStatsClient, BookStatsClient>((services, httpClient) =>
    httpClient.BaseAddress = services.GetRequiredService<IServiceDiscovery>().GetServiceUri("bookstats"));

builder.Services.AddOpenApi(options =>
    // By default enums which are sent as string have no type in the OpenAPI document. NSwag would generate a client which expects numbers.
    options.AddSchemaTransformer((schema, context, cancellationToken) =>
    {
      if (context.JsonTypeInfo.Type.IsEnum) schema.Type = JsonSchemaType.String;
      return Task.CompletedTask;
    }));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
  app.MapOpenApi();
}

// Not for production: there is no authentication or authorization, so everybody can read and create books.
// See https://learn.microsoft.com/aspnet/core/security/
// Not for production: the API accepts plain HTTP. Better: only accept HTTPS.
// See https://learn.microsoft.com/aspnet/core/security/enforcing-ssl
// Not for production: the number of requests is not limited.
// See https://learn.microsoft.com/aspnet/core/performance/rate-limit
app.MapControllers();

app.Run();
