using AwesomeAssertions;
using IntegrationTests;
using IntegrationTests.Clients;
using System.Threading.Tasks;
using Xunit;
using Type = IntegrationTests.Clients.Type;

namespace BookApi.IntegrationTests
{
  // Creating a book changes the data of the service. This class has its own fixture, and therefore its own
  // instance of the service, so that it does not affect tests which expect an empty book store.
  public class BookControllerCreateTests : IClassFixture<DefaultTestWebApplicationFactory<Program>>
  {
    private readonly DefaultTestWebApplicationFactory<Program> _factory;

    public BookControllerCreateTests(DefaultTestWebApplicationFactory<Program> factory, ITestOutputHelper outputHelper)
    {
      _factory = factory;
      _factory.TestOutputHelper = outputHelper;
    }

    [Fact]
    public async Task Book_can_be_created()
    {
      var client = _factory.CreateClient();
      var bookApiClient = new BookApiClient(client);

      // Act
      var book = await bookApiClient.StoreBookAsync(new Book { Id = 3, Title = "test title", Author = "author", Type = Type.EBook });

      // Assert
      book.Should().NotBeNull();
    }
  }
}
