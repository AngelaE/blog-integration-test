using System;

namespace BookApi.Configuration
{
  // Not for production: this only turns the name into a URL, and the service is called over plain HTTP.
  // Better: use HTTPS, and read the address from the configuration or use Microsoft.Extensions.ServiceDiscovery.
  // See https://learn.microsoft.com/dotnet/core/extensions/service-discovery
  public class ServiceDiscovery : IServiceDiscovery
  {
    public Uri GetServiceUri(string name)
    {
      return new Uri($"http://{name}");
    }
  }
}
