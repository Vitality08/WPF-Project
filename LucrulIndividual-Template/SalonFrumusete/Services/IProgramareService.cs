using System.Collections.Generic;
using System.Threading.Tasks;
using SalonFrumusete.Models;

namespace SalonFrumusete.Services
{
    public interface IProgramareService
    {
        Task InitializeazaBazaAsync();
        Task<List<Specialist>> CitesteSpecialistiAsync();
        Task<List<ProgramareSalon>> CitesteProgramariAsync();
        Task AdaugaAsync(ProgramareSalon programare);
        Task ModificaAsync(ProgramareSalon programare);
        Task StergeAsync(ProgramareSalon programare);
    }
}