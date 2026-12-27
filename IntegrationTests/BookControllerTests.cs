using AwesomeAssertions;
using IntegrationTests;
using IntegrationTests.Clients;
using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;
using Type = IntegrationTests.Clients.Type;

namespace BookApi.IntegrationTests
{
  public class BookControllerTests : IClassFixture<DefaultTestWebApplicationFactory<Program>>
  {
    private readonly DefaultTestWebApplicationFactory<Program> _factory;
    private ITestOutputHelper _outputHelper;

    public BookControllerTests(DefaultTestWebApplicationFactory<Program> factory, ITestOutputHelper outputHelper)
    {
      _factory = factory;
      _outputHelper = outputHelper;
      _factory.TestOutputHelper = outputHelper;
    }

    [Fact]
    public async Task Get_Books_returns_empty_list()
    {
      var client = _factory.CreateClient();
      var bookApiClient = new BookApiClient(client);

      // Act
      var books = await bookApiClient.GetAllBooksAsync();

      // Assert
      books.Should().NotBeNull();
      books.Count.Should().Be(0);
    }

    [Fact]
    public async Task Get_Books_returns_404_if_not_found()
    {
      var client = _factory.CreateClient();
      var bookApiClient = new BookApiClient(client);

      // Act
      Func<Task> requestBook = async () => await bookApiClient.GetBookAsync(-1);

      // Assert
      await requestBook.Should().ThrowAsync<ApiException>()
          .Where(e => e.StatusCode == (int)HttpStatusCode.NotFound);
    }


    [Fact(Skip = "Creating a book at the wrong time will cause test failures. This test would need to go into a separate fixture")]
    public async Task Book_can_be_created()
    {
      var client = _factory.CreateClient();
      var bookApiClient = new BookApiClient(client);

      // Act
      var book = await bookApiClient.StoreBookAsync(new Book { Id = 3, Title = "test title", Author = "author", Type = Type.EBook });

      // Assert
      book.Should().NotBeNull();
    }

    [Fact]
    public async Task Create_book_throws_BadRequest_for_string_id()
    {
      var client = _factory.CreateClient();
      // first create a valid model
      var bookString = JsonSerializer.Serialize(new Book { Id = 3, Title = "test title", Author = "author", Type = Type.EBook });
      // then invalidate a property (string instead of number)
      bookString = bookString.Replace("3", "\"invalid\"");

      var content = new StringContent(bookString,
          Encoding.UTF8,
          "application/json");

      // Act
      var response = await client.PostAsync("Books", content);

      // Assert
      response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
      _outputHelper.WriteLine($"Book sent: {bookString}");
      _outputHelper.WriteLine(await response.Content.ReadAsStringAsync());
    }

  }
}
