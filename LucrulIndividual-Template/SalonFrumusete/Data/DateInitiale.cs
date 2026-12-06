using System;
using System.Collections.Generic;
using SalonFrumusete.Models;

namespace SalonFrumusete.Data
{
    // Datele inițiale: se inserează în baza de date doar dacă aceasta este goală
    public static class DateInitiale
    {
        public static (List<Specialist> Specialisti, List<ProgramareSalon> Programari) Creeaza()
        {
            var s1 = new Specialist { Id = 1, Nume = "Elena Popescu", Specializare = "Hair Stylist" };
            var s2 = new Specialist { Id = 2, Nume = "Maria Ionescu", Specializare = "Manichiuristă" };
            var s3 = new Specialist { Id = 3, Nume = "Andreea Dobre", Specializare = "Cosmeticiană / Make-up" };

            var specialisti = new List<Specialist> { s1, s2, s3 };

            var programari = new List<ProgramareSalon>
            {
                Noua(1, "Victoria Lungu", "Tuns / Coafat", 1, 45, 350, s1, "Client fidel"),
                Noua(2, "Dumitru Rusu", "Manichiură / Pedichiură", 2, 60, 250, s2, "Simplu"),
                Noua(3, "Cristina Ciobanu", "Tratament Facial", 3, 90, 600, s3, "Ten sensibil"),
                Noua(4, "Ion Creangă", "Machiaj Profesional", 4, 120, 800, s3, "Eveniment"),
                Noua(5, "Alina Răileanu", "Tuns / Coafat", 5, 60, 400, s1, "Fără vopsit"),
                Noua(6, "Sergiu Munteanu", "Manichiură / Pedichiură", 6, 50, 220, s2, "Clasic"),
                Noua(7, "Natalia Codreanu", "Tratament Facial", 7, 75, 550, s3, "Hidratare"),
                Noua(8, "Radu Călugăru", "Tuns / Coafat", 8, 30, 200, s1, "Tuns scurt"),
                Noua(9, "Olga Bivol", "Machiaj Profesional", 9, 90, 750, s3, "De seară"),
                Noua(10, "Valeriu Gurschi", "Manichiură / Pedichiură", 10, 60, 280, s2, "Medicală")
            };

            return (specialisti, programari);
        }

        private static ProgramareSalon Noua(int id, string client, string serviciu, int zileDeAcum,
            int durata, decimal pret, Specialist specialist, string observatii)
        {
            return new ProgramareSalon
            {
                Id = id,
                NumeClient = client,
                Serviciu = serviciu,
                DataOra = DateTime.Now.AddDays(zileDeAcum),
                DurataMinute = durata,
                Pret = pret,
                SpecialistAlocat = specialist,
                SpecialistId = specialist.Id,
                Observatii = observatii
            };
        }
    }
}
