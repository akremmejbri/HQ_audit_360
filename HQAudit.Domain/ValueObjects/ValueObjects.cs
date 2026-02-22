using System.Text.Json.Serialization;

namespace HQAudit.Domain.ValueObjects;

/// <summary>
/// Represents an address value object
/// </summary>
public class Address
{
    /// <summary>
    /// Street address
    /// </summary>
    [JsonPropertyName("street")]
    public string Street { get; set; } = string.Empty;

    /// <summary>
    /// City name
    /// </summary>
    [JsonPropertyName("city")]
    public string City { get; set; } = string.Empty;

    /// <summary>
    /// Postal code
    /// </summary>
    [JsonPropertyName("postalCode")]
    public string PostalCode { get; set; } = string.Empty;

    /// <summary>
    /// Country
    /// </summary>
    [JsonPropertyName("country")]
    public string Country { get; set; } = string.Empty;

    public Address() { }

    public Address(string street, string city, string postalCode, string country)
    {
        Street = street;
        City = city;
        PostalCode = postalCode;
        Country = country;
    }
}

/// <summary>
/// Represents photo metadata
/// </summary>
public class PhotoMetadata
{
    /// <summary>
    /// Photo file name
    /// </summary>
    [JsonPropertyName("fileName")]
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// Photo URL
    /// </summary>
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    /// <summary>
    /// Upload timestamp
    /// </summary>
    [JsonPropertyName("uploadedAt")]
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// User ID who uploaded the photo
    /// </summary>
    [JsonPropertyName("uploadedBy")]
    public Guid? UploadedBy { get; set; }

    public PhotoMetadata() { }

    public PhotoMetadata(string fileName, string url, Guid? uploadedBy = null)
    {
        FileName = fileName;
        Url = url;
        UploadedBy = uploadedBy;
    }
}
