# ASP.NET Core Integration Test Sample

> [!WARNING]
> **This is demo code, not production code.** It shows how to write integration tests, and the API only exists to have something to test.
> Do not deploy it or use it as a template for a real service. See [Not for Production](#not-for-production) for what is missing.

This is a sample project showing some basic ASP.NET Core integration testing, using .NET 10.

Features:
* include service log output
* how to use a client generated with NSwag
* test downstream dependencies with WireMock.Net

## Run the Tests

Install the .NET 10 SDK and run `dotnet test`.

## Generated Clients

Both clients are generated with [NSwag](https://github.com/RicoSuter/NSwag). `dotnet build` updates them when the OpenAPI document changes.

| Client | Generated from | Configured in |
| --- | --- | --- |
| `IntegrationTests/Generated/BookApiClient.cs` | `BookApi/openapi/BookApi.json`, written when the `BookApi` project is built | `GenerateClient` in `IntegrationTests/IntegrationTests.csproj` |
| `BookStats/Generated/BookStatsClient.cs` | `BookStats/bookstats.yaml` | `GenerateClient` in `BookStats/BookStats.csproj` |

## Not for Production

The sample is kept simple on purpose. These are the known shortcuts and where to find better practices. Comments starting with `Not for production` mark the places in the code.

| Shortcut | Better practice |
| --- | --- |
| There is no authentication or authorization, everybody can read and create books | [ASP.NET Core security](https://learn.microsoft.com/aspnet/core/security/) |
| The API accepts plain HTTP, and calls the stats service over plain HTTP | [Enforce HTTPS](https://learn.microsoft.com/aspnet/core/security/enforcing-ssl) |
| `AllowedHosts` in `appsettings.json` is `*`, so every `Host` header is accepted | List the real host names, see [host filtering](https://learn.microsoft.com/aspnet/core/fundamentals/servers/kestrel/host-filtering) |
| Books are only kept in memory: they are lost on a restart, not shared between instances, and their number is not limited | Use a database, for example with [EF Core](https://learn.microsoft.com/ef/core/) |
| `GET /Books` returns all books at once | [Paging with a maximum page size](https://learn.microsoft.com/azure/architecture/best-practices/api-design) |
| The length of the texts of a book is not limited | [Model validation](https://learn.microsoft.com/aspnet/core/mvc/models/validation), for example `[StringLength]` |
| The number of requests is not limited | [Rate limiting](https://learn.microsoft.com/aspnet/core/performance/rate-limit) |
| Calls to the stats service have no short timeout, retries or circuit breaker | [Resilient HTTP apps](https://learn.microsoft.com/dotnet/core/resilience/http-resilience) |
| All errors of the stats service are caught and only logged, including programming errors | [Best practices for exceptions](https://learn.microsoft.com/dotnet/standard/exceptions/best-practices-for-exceptions) |
| Service discovery only turns the name of a service into a URL | [Service discovery in .NET](https://learn.microsoft.com/dotnet/core/extensions/service-discovery) |
| The API does not follow all REST conventions, for example creating a book returns 200 instead of 201 with a `Location` header | [Web API design](https://learn.microsoft.com/azure/architecture/best-practices/api-design) |

## License

[MIT](LICENSE), so you are welcome to reuse the code.

The xUnit logger in `IntegrationTests/Logging` is based on [a blog post by Meziantou](https://www.meziantou.net/how-to-get-asp-net-core-logs-in-the-output-of-xunit-tests.htm).
