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

The clients are generated during the build and are not checked in:
* `BookApi` writes its OpenAPI document to `BookApi/openapi/BookApi.json`. `IntegrationTests` generates the `BookApiClient` from it.
* `BookStats` generates the `BookStatsClient` from `bookstats.yaml`.
