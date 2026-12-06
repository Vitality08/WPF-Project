using SalonFrumusete.Data;
using SalonFrumusete.Models;
using SalonFrumusete.Services;

namespace SalonFrumusete.Tests
{
    public class FakeProgramareService : IProgramareService
    {
        public List<Specialist> Specialisti { get; }
        public List<ProgramareSalon> Programari { get; }

        public bool ArunciExceptie { get; set; }

        public int NumarAdaugari { get; private set; }
        public int NumarModificari { get; private set; }
        public int NumarStergeri { get; private set; }

        public FakeProgramareService()
        {
            var (specialisti, programari) = DateInitiale.Creeaza();
            Specialisti = specialisti;
            Programari = programari;
        }

        public Task InitializeazaBazaAsync()
        {
            VerificaEroare();
            return Task.CompletedTask;
        }

        public Task<List<Specialist>> CitesteSpecialistiAsync()
        {
            VerificaEroare();
            return Task.FromResult(new List<Specialist>(Specialisti));
        }

        public Task<List<ProgramareSalon>> CitesteProgramariAsync()
        {
            VerificaEroare();
            return Task.FromResult(new List<ProgramareSalon>(Programari));
        }

        public Task AdaugaAsync(ProgramareSalon programare)
        {
            VerificaEroare();
            programare.Id = Programari.Count == 0 ? 1 : Programari.Max(p => p.Id) + 1;
            Programari.Add(programare);
            NumarAdaugari++;
            return Task.CompletedTask;
        }

        public Task ModificaAsync(ProgramareSalon programare)
        {
            VerificaEroare();
            NumarModificari++;
            return Task.CompletedTask;
        }

        public Task StergeAsync(ProgramareSalon programare)
        {
            VerificaEroare();
            Programari.RemoveAll(p => p.Id == programare.Id);
            NumarStergeri++;
            return Task.CompletedTask;
        }

        private void VerificaEroare()
        {
            if (ArunciExceptie)
                throw new InvalidOperationException("Eroare simulată a bazei de date.");
        }
    }
}