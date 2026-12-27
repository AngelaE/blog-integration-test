using Microsoft.Extensions.Logging;
using System;
using Xunit.Abstractions;

// Credits go to https://www.meziantou.net/how-to-get-asp-net-core-logs-in-the-output-of-xunit-tests.htm

namespace IntegrationTests.Logging
{
  internal sealed class XUnitLoggerProvider : ILoggerProvider
  {
    private readonly Func<ITestOutputHelper> _getTestOutputHelper;
    private readonly LoggerExternalScopeProvider _scopeProvider = new LoggerExternalScopeProvider();

    // The service is started once and shared by all tests in a fixture, but every test has its own ITestOutputHelper.
    // Therefore the logger needs to get the current helper for each message.
    public XUnitLoggerProvider(Func<ITestOutputHelper> getTestOutputHelper)
    {
      _getTestOutputHelper = getTestOutputHelper;
    }

    public ILogger CreateLogger(string categoryName)
    {
      return new XUnitLogger(_getTestOutputHelper, _scopeProvider, categoryName);
    }

    public void Dispose()
    {
    }
  }
}
