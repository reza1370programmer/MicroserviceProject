namespace Catalog.Domain.ValueObject;

public class ProductDescription
{
    public string ShortDescriptions { get; init; }
    public string? LongDescriptions { get; init; }


    private ProductDescription(string shortDescriptions, string? longDescriptions)
    {
        if (string.IsNullOrWhiteSpace(shortDescriptions))
        {
            throw new ArgumentException($"{nameof(ShortDescriptions)} cannot be empty");
        }

        if (shortDescriptions.Length>200)
        {
            throw new ArgumentException($"{nameof(ShortDescriptions)} cannot be longer than 200 characters");
        }

        if (longDescriptions!=null && longDescriptions.Length>2000)
        {
            throw new ArgumentException($"{nameof(longDescriptions)} cannot be longer than 2000 characters");
        }
        
        ShortDescriptions = shortDescriptions;
        LongDescriptions = longDescriptions;
    }

    public static ProductDescription Create(string shortDescriptions, string? longDescriptions)
    {
        return new ProductDescription(shortDescriptions, longDescriptions);
    }
}