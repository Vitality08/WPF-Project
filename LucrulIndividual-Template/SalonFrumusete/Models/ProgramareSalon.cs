using System;

namespace SalonFrumusete.Models
{
    public class ProgramareSalon
    {
        public int Id { get; set; }
        public string NumeClient { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string Serviciu { get; set; } = string.Empty;
        public DateTime DataOra { get; set; }
        public int DurataMinute { get; set; }
        public decimal Pret { get; set; }
        public bool EsteConfirmata { get; set; }
        public string Observatii { get; set; } = string.Empty;

        public int SpecialistId { get; set; }                  // cheia străină
        public Specialist? SpecialistAlocat { get; set; }      // proprietatea de navigare
    }
}
