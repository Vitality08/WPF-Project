using System.Collections.Generic;
using SalonFrumusete.Models;

namespace SalonFrumusete.Services
{
    // Contractul accesului la date: ViewModel-ul cunoaște doar această interfață, nu EF Core
    public interface IProgramareService
    {
        void InitializeazaBaza();
        List<Specialist> CitesteSpecialisti();
        List<ProgramareSalon> CitesteProgramari();
        void Adauga(ProgramareSalon programare);
        void Modifica(ProgramareSalon programare);
        void Sterge(ProgramareSalon programare);
    }
}
