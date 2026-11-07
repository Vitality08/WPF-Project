using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalonFrumusete.Models
{
    public class Specialist
    {
        public int Id { get; set; }
        public string Nume { get; set; } = string.Empty;
        public string Specializare { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"{Nume} ({Specializare})";
        }
    }
}