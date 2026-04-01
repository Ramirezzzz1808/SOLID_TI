using CleanTeeth.Domain.Entities;
using CleanTeeth.Domain.Enums;
using CleanTeeth.Domain.ValueObjects;
using SOLIDPrinciples.Application;
using SOLIDPrinciples.Infrastructure.Notifications;
using SOLIDPrinciples.Infrastructure.Persistence;

namespace SOLIDPrinciples;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║  PRINCIPIOS SOLID                                                                    ║");
        Console.WriteLine("║  Sistema CleanTeeth                                                                  ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════════════════╝\n");

        // =========================
        // 1. Crear paciente y dentista
        // =========================
        var patientEmail = new Email("johndoe@email.com");
        var phoneNumber = new PhoneNumber("1234567890");
        var addressP = new Address("Av. Londres", "Quito", "17230");
        var patient = new Patient("John Doe", patientEmail,phoneNumber,addressP);

        var dentistEmail = new Email("dentist@gmail.com");
        var phoneNumberD = new PhoneNumber("+593991234567");
        var addressD = new Address("Av. Athagualpa 123", "Quito", "17011");
        var dentist = new Dentist("Dr. Smith", dentistEmail, phoneNumberD, addressD);

        var address = new Address("Av. Siempre Viva 123", "Quito", "17010");
        var dentalOffice = new DentalOffice("Consultorio 1", address);

        // Crear el paciente Maria Lopez
        var emailMaria = new Email("maria.lopez@email.com");
        var phoneNumberMaria = new PhoneNumber("0987654321");
        var addressMaria = new Address("Av. Amazonas 456", "Quito", "17012");
        var patientMaria = new Patient("Maria Lopez",emailMaria,phoneNumberMaria,addressMaria);


        // =========================
        // 2. Crear cita 1 (2:00 PM - 3:00 PM)
        // =========================
        var start1 = DateTime.UtcNow.Date.AddHours(14);
        if (start1 < DateTime.UtcNow) start1 = start1.AddDays(1);

        var end1 = start1.AddHours(1);

        var timeInterval1 = new TimeInterval(start1, end1);

        var appointment1 = new Appointment(
            patient.Id,
            dentist.Id,
            dentalOffice.Id,
            timeInterval1,
            AppointmentType.Tratamiento
        );

        //Programacion de cita para Maria Lopez
        var startMaria = DateTime.UtcNow.AddHours(10);
        var endMaria = startMaria.AddMinutes(30);

        var timeIntervalMaria = new TimeInterval(startMaria, endMaria);
        var appointmentMaria = new Appointment(
            patientMaria.Id,
            dentist.Id,
            dentalOffice.Id,
            timeIntervalMaria,
            AppointmentType.Tratamiento
        );
        var repositoryMaria = new AppointmentRepository();
        var notificationMaria = new EmailNotificationService();
        var appointmentServiceMaria = new AppointmentService(repositoryMaria, notificationMaria);

        appointmentServiceMaria.Schedule(appointmentMaria, emailMaria);

        //cancelar cita de Maria Lopez
        // Si la cita estuviera completada, no se podría cancelar, pero como es una cita programada, se puede cancelar sin problemas.
        appointmentMaria.Cancel();

        //crear una cita en el pasado
        /*var startPast = DateTime.UtcNow.AddDays(-1).AddHours(10);
        var endPast = startPast.AddHours(1);

        var timeIntervalPast = new TimeInterval(startPast, endPast);
        var appointmentPast = new Appointment(
            patientMaria.Id,
            dentist.Id,
            dentalOffice.Id,
            timeIntervalPast,
            AppointmentType.Revision
        );
        var repositoryPast = new AppointmentRepository();*/
        //Da un error porque no se puede programar una cita en el pasado

        //Crear un email invalido
        /*var invalidEmail = new Email("invalid-email");
        var phoneNumberInvalid = new PhoneNumber("1234567890");
        var addressInvalid = new Address("Av. Londres", "Quito", "17230");
        var patientInvalid = new Patient("Andres Nuñez", invalidEmail, phoneNumberInvalid, addressInvalid);*/
        //Da un error en la linea 18 de Email.cs porque el email no es valido


        // =========================
        // Servicios
        // =========================
        var repository = new AppointmentRepository();
        var notification = new EmailNotificationService();
        var appointmentService = new AppointmentService(repository, notification);

        // Agendar cita 1
        appointmentService.Schedule(appointment1, patientEmail);

        // El paciente llega → completar
        appointment1.Complete();

        // =========================
        // 3. Crear segundo paciente y dentista
        // =========================
        var patient2 = new Patient("Gustavo Flores", new Email("gustavo12@gmail.com"), new PhoneNumber("0999999999"), new Address("Av. Rumiñahui", "Ambato", "14581"));
        var dentist2 = new Dentist("Dr. Kevin Arguello", new Email("kevin21@gmail.com"), new PhoneNumber("(099) 123-4567"), new Address("Av. Atahualpa", "Ambato", "12345"));

        // =========================
        // 4. Crear cita 2 (3:30 PM - 4:30 PM)
        // =========================
        var start2 = DateTime.UtcNow.Date.AddHours(15.5);
        if (start2 < DateTime.UtcNow) start2 = start2.AddDays(1);

        var end2 = start2.AddHours(1);

        var timeInterval2 = new TimeInterval(start2, end2);

        var appointment2 = new Appointment(
            patient2.Id,
            dentist2.Id,
            dentalOffice.Id,
            timeInterval2,
            AppointmentType.Limpieza
        );

        // Agendar cita 2
        appointmentService.Schedule(appointment2, patient2.Email);

        // El paciente cancela
        appointment2.Cancel();

        // =========================
        // Mostrar resultados
        // =========================
        Console.WriteLine("\n--- RESULTADOS ---");

        Console.WriteLine("\nCITA 1:");
        Console.WriteLine($"Paciente: {patient.Name}");
        Console.WriteLine($"Estado: {appointment1.Status}");
        Console.WriteLine($"Hora: {start1} - {end1}");

        Console.WriteLine("\nCITA 2:");
        Console.WriteLine($"Paciente: {patient2.Name}");
        Console.WriteLine($"Estado: {appointment2.Status}");
        Console.WriteLine($"Hora: {start2} - {end2}");

        Console.ReadLine();
    }
}