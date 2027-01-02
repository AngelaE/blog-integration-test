using AwesomeAssertions;
using BookApi.Store;
using BookStats.Client;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace BookApi.IntegrationTests
{
  public class BookControllerCancellationTests
  {
    [Fact]
    public async Task Get_Book_cancels_the_stats_request_if_the_client_disconnects()
    {
      var stats = new HangingBookStatsClient();
      await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
          builder.ConfigureTestServices(services => services.AddSingleton<IBookStatsClient>(stats)));
      var client = factory.CreateClient();
      var book = await factory.Services.GetRequiredService<IBookStore>().AddBook(
          new BookApi.Models.CreateBookRequest { Title = "title", Author = "author" });
      using var disconnect = new CancellationTokenSource();

      // Act
      var request = client.GetAsync($"Books/{book.Id}", disconnect.Token);
      await stats.Started.Task.WaitAsync(TimeSpan.FromSeconds(10));
      disconnect.Cancel();

      // Assert
      await stats.Cancelled.Task.WaitAsync(TimeSpan.FromSeconds(10));
      await ((Func<Task>)(() => request)).Should().ThrowAsync<OperationCanceledException>();
    }

    /// <summary>
    /// Never returns a result, like a service which hangs
    /// </summary>
    private class HangingBookStatsClient : IBookStatsClient
    {
      public TaskCompletionSource Started { get; } = new();
      public TaskCompletionSource Cancelled { get; } = new();

      public Task<BookStats.Client.BookStats> GetBookStatsAsync(int bookid) => GetBookStatsAsync(bookid, CancellationToken.None);

      public async Task<BookStats.Client.BookStats> GetBookStatsAsync(int bookid, CancellationToken cancellationToken)
      {
        using var registration = cancellationToken.Register(() => Cancelled.TrySetResult());
        Started.TrySetResult();
        await Task.Delay(Timeout.Infinite, cancellationToken);
        return null;
      }
    }
  }
}
