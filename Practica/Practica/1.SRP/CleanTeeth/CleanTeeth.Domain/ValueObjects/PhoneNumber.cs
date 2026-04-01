        using CleanTeeth.Domain.Exceptions;
using System.Text.RegularExpressions;

namespace CleanTeeth.Domain.ValueObjects;

public sealed class PhoneNumber
{
    public string Value { get; }

    public PhoneNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new BusinessRuleException("El número de teléfono es requerido");
        }

        // Solo permite números, espacios, +, -, ()
        var pattern = @"^[0-9+\-\(\)\s]+$";
        if (!Regex.IsMatch(value, pattern))
        {
            throw new BusinessRuleException(
                "El número solo puede contener números y símbolos (+, -, paréntesis, espacios)"
            );
        }

        // Contar solo dígitos
        var digitsCount = Regex.Matches(value, @"\d").Count;
        if (digitsCount < 10)
        {
            throw new BusinessRuleException(
                "El número de teléfono debe tener al menos 10 dígitos"
            );
        }

        Value = value;
    }

    public override bool Equals(object? obj)
    {
        return obj is PhoneNumber other && Value == other.Value;
    }

    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }

}
