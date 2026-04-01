using CleanTeeth.Domain.Exceptions;
namespace CleanTeeth.Domain.ValueObjects;

public sealed class Specialty
{
    public string Name { get; }

    public Specialty(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new BusinessRuleException("La especialidad no puede estar vacía");
        }
        Name = name;
    }
    public override bool Equals(object? obj)
    {
        return obj is Specialty specialty &&
               Name == specialty.Name;
    }
    public override int GetHashCode()
    {
        return Name.GetHashCode();
    }
}
