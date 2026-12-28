# ASP.NET Core Integration Test Sample

This is a sample project showing some basic ASP.NET Core integration testing, using .NET 10.

Features:
* include service log output
* how to use a client generated with NSwag
* test downstream dependencies with WireMock.Net

The code in this repository is not ready for use in production! The API does not conform to REST standards, and the test code is very rough.

## Run the Tests

Install the .NET 10 SDK and run `dotnet test`.

## Generated Clients

Both clients are generated with [NSwag](https://github.com/RicoSuter/NSwag). `dotnet build` updates them when the OpenAPI document changes.

| Client | Generated from | Configured in |
| --- | --- | --- |
| `IntegrationTests/Generated/BookApiClient.cs` | `BookApi/openapi/BookApi.json`, written when the `BookApi` project is built | `GenerateClient` in `IntegrationTests/IntegrationTests.csproj` |
| `BookStats/Generated/BookStatsClient.cs` | `BookStats/bookstats.yaml` | `GenerateClient` in `BookStats/BookStats.csproj` |
