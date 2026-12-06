using System.Collections.Generic;

namespace SalonFrumusete.Models
{
    public class Specialist
    {
        public int Id { get; set; }
        public string Telefon { get; set; } = string.Empty;
        public string Nume { get; set; } = string.Empty;
        public string Specializare { get; set; } = string.Empty;

        // Partea „N” a relației 1:N (un specialist are mai multe programări)
        public List<ProgramareSalon> Programari { get; set; } = new();

        public override string ToString()
        {
            return $"{Nume} ({Specializare})";
        }
    }
}
