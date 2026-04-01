using CleanTeeth.Domain.Entities;
using SOLIDPrinciples.Application.Interfaces;

namespace SOLIDPrinciples.Infrastructure.Persistence;

internal class FileIAppointmentRepository : IAppointmentRepository
{
    public void Save(Appointment appointment)
    {
        // Lógica para guardar...
        File.AppendAllText("appointments.txt", appointment.Id + Environment.NewLine);

    }
}