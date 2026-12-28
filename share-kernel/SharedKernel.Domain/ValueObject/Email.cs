using System.Text.RegularExpressions;

namespace SharedKernel.Domain.ValueObject;

public record Email()
{

    private static readonly Regex EmailRegix = new Regex(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase
    );

    public string Value { get; init; }

    private Email(string value) : this()
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"Email value '{value}' is invalid");
        }

        if (!EmailRegix.IsMatch(value))
        {
            throw new ArgumentException($"Email value '{value}' is invalid");
        }
       Value = value.ToLowerInvariant();
    }


    public static Email Create(string value)
    {
        return new Email(value);
    }


    public override string ToString()
    {
        return Value;
    } 
    
};