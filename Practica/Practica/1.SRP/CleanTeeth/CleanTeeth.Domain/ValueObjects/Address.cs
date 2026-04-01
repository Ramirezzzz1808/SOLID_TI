    using CleanTeeth.Domain.Exceptions;
using System.Text.RegularExpressions;

namespace CleanTeeth.Domain.ValueObjects;

public sealed class Address
{
    public string Street { get; }
    public string City { get; }
    public string ZipCode { get; }

    public Address(string street, string city, string zipCode)
    {
        if (string.IsNullOrWhiteSpace(street))
        {
            throw new BusinessRuleException("La calle es requerida");
        }

        if (string.IsNullOrWhiteSpace(city))
        {
            throw new BusinessRuleException("La ciudad es requerida");
        }

        if (string.IsNullOrWhiteSpace(zipCode))
        {
            throw new BusinessRuleException("El código postal es requerido");
        }

        // Validar exactamente 5 dígitos
        if (!Regex.IsMatch(zipCode, @"^\d{5}$"))
        {
            throw new BusinessRuleException("El código postal debe tener exactamente 5 dígitos");
        }

        Street = street;
        City = city;
        ZipCode = zipCode;
    }

    public override bool Equals(object? obj)
    {
        return obj is Address other &&
               Street == other.Street &&
               City == other.City &&
               ZipCode == other.ZipCode;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Street, City, ZipCode);
    }
}
