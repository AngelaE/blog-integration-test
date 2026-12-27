using BookApi.Configuration;
using BookApi.Store;
using BookStats.Autorest;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddSingleton<IBookStore, InMemoryBookStore>();
builder.Services.AddSingleton<IServiceDiscovery, ServiceDiscovery>();
builder.Services.AddHttpClient();
builder.Services.AddScoped<IBookStatsClient, BookStatsClient>(services =>
{
  var httpClient = services.GetRequiredService<IHttpClientFactory>().CreateClient(nameof(IBookStatsClient));
  return new BookStatsClient(services.GetRequiredService<IServiceDiscovery>().GetServiceUri("bookstats"), httpClient);
});

builder.Services.AddOpenApi(options =>
    // By default enums which are sent as string have no type in the OpenAPI document. Client generators may then expect numbers.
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

app.MapControllers();

app.Run();
