using CleanTeeth.Domain.Entities;
using SOLIDPrinciples.Application.Interfaces;


namespace SOLIDPrinciples.Infrastructure.Persistence;

public class DataBaseAppointmentRepository : IAppointmentRepository
{
    public void Save(Appointment appointment)
    {
        //logica para guardad...
        Console.WriteLine($"Cit con el codigo: {appointment.Id} guardar en la Base de datos");
    }
}