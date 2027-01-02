using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BookApi.Models
{
  // The attribute applies to the API and to the OpenAPI document. With AddControllers().AddJsonOptions(...)
  // the API would use strings, but the document would still describe the enum as integer.
  [JsonConverter(typeof(TypeConverter))]
  public enum Type
  {
    Hardcover,
    Paperback,
    eBook
  }

  /// <summary>
  /// Only accepts the names of the enum. By default numbers are accepted, too, even if the enum does not define them.
  /// </summary>
  public class TypeConverter : JsonStringEnumConverter<Type>
  {
    public TypeConverter() : base(namingPolicy: null, allowIntegerValues: false) { }
  }

  /// <summary>
  /// The book to create. It has no id, because the API creates it.
  /// </summary>
  public class CreateBookRequest
  {
    // Not for production: the length of the texts is not limited. Better: add [StringLength] to each of them.
    // See https://learn.microsoft.com/aspnet/core/mvc/models/validation
    [Required]
    public string Title { get; init; }

    [Required]
    public string Author { get; init; }

    public string Summary { get; init; }

    // [Required] has no effect on an enum which is not nullable, a missing type would become Hardcover
    [JsonRequired]
    // the converter accepts "Paperback, eBook" and combines the values to one which the enum does not define
    [EnumDataType(typeof(Type))]
    public Type Type { get; init; }
  }

  public class Book
  {
    [Required]
    public int Id { get; init; }
    [Required]
    public string Title { get; init; }

    [Required]
    public string Author { get; init; }

    public string Summary { get; init; }

    [Required]
    public Type Type { get; init; }
  }

  public class BookWithStats
  {
    [Required]
    public int Id { get; init; }
    [Required]
    public string Title { get; init; }

    [Required]
    public string Author { get; init; }

    public string Summary { get; init; }

    [Required]
    public Type Type { get; init; }

    public int? CopiesSold { get; init; }
  }
}
