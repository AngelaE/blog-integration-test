using AwesomeAssertions;
using IntegrationTests;
using IntegrationTests.Clients;
using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Xunit;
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

    // The tests in this class share the service and its books. Do not rely on the number of books or on specific ids.
    [Fact]
    public async Task Get_Books_returns_created_book()
    {
      var client = _factory.CreateClient();
      var bookApiClient = new BookApiClient(client);
      var newBook = new CreateBookRequest { Title = "listed title", Author = "listed author", Summary = "listed summary", Type = Type.Paperback };
      var createdBook = await bookApiClient.StoreBookAsync(newBook);

      // Act
      var books = await bookApiClient.GetAllBooksAsync();

      // Assert
      books.Should().ContainEquivalentOf(createdBook);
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

    [Fact]
    public async Task Book_can_be_created()
    {
      var client = _factory.CreateClient();
      var bookApiClient = new BookApiClient(client);
      var newBook = new CreateBookRequest { Title = "test title", Author = "author", Type = Type.EBook };

      // Act
      var book = await bookApiClient.StoreBookAsync(newBook);

      // Assert
      book.Should().BeEquivalentTo(newBook);
      book.Id.Should().BePositive();
    }

    [Fact]
    public async Task Create_book_throws_BadRequest_for_invalid_type()
    {
      var client = _factory.CreateClient();
      // first create a valid model
      var bookString = JsonSerializer.Serialize(new CreateBookRequest { Title = "test title", Author = "author", Type = Type.EBook });
      // then invalidate a property (unknown type of book)
      bookString = bookString.Replace("EBook", "invalid");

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

    [Theory]
    [InlineData("""{ "title": "test title", "author": "author" }""")]
    [InlineData("""{ "title": "test title", "author": "author", "type": 99 }""")]
    [InlineData("""{ "title": "test title", "author": "author", "type": "99" }""")]
    [InlineData("""{ "title": "test title", "author": "author", "type": "Paperback, eBook" }""")]
    public async Task Create_book_returns_BadRequest_for_missing_or_undefined_type(string bookString)
    {
      var client = _factory.CreateClient();
      var content = new StringContent(bookString, Encoding.UTF8, "application/json");

      // Act
      var response = await client.PostAsync("Books", content);

      // Assert
      response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Books_created_in_parallel_are_all_stored()
    {
      var bookApiClient = new BookApiClient(_factory.CreateClient());

      // Act
      var createdBooks = await Task.WhenAll(Enumerable.Range(0, 500).Select(i => Task.Run(() =>
          bookApiClient.StoreBookAsync(new CreateBookRequest { Title = $"parallel {i}", Author = "author", Type = Type.EBook }))));

      // Assert
      var books = await bookApiClient.GetAllBooksAsync();
      books.Select(b => b.Id).Should().Contain(createdBooks.Select(b => b.Id));
    }
  }
}
