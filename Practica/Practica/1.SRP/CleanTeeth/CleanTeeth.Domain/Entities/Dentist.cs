using CleanTeeth.Domain.Exceptions;
using CleanTeeth.Domain.ValueObjects;

namespace CleanTeeth.Domain.Entities;

public class Dentist
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public Email Email { get; private set; } = null!;
    public List<Specialty> Specialties { get; private set; } = new();
    public PhoneNumber PhoneNumber { get; private set; }
    public Address Address { get; private set; }

    public Dentist(string name, Email email, PhoneNumber phoneNumber, Address address)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new BusinessRuleException($"El {nameof(name)} es requerido");
        }

        if (email is null)
        {
            throw new BusinessRuleException($"El {nameof(email)} es requerido");
        }

        if (phoneNumber is null)
        {
            throw new BusinessRuleException($"El {nameof(phoneNumber)} es requerido");
        }
        if (address is null)
        {
            throw new BusinessRuleException($"El {nameof(address)} es requerido");
        }

        Name = name;
        Email = email;
        Id = Guid.CreateVersion7();
        PhoneNumber = phoneNumber;
        Address = address;
    }
    public void AddSpecialty(Specialty specialty)
    {
        if (specialty is null)
        {
            throw new BusinessRuleException("La especialidad es requerida");
        }

        if (Specialties.Any(s => s.Name == specialty.Name))
        {
            throw new BusinessRuleException("El dentista ya tiene esta especialidad");
        }

        Specialties.Add(specialty);
    }
}

