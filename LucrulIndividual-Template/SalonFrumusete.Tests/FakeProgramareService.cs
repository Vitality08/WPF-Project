using SalonFrumusete.Data;
using SalonFrumusete.Models;
using SalonFrumusete.Services;

namespace SalonFrumusete.Tests
{
    // Serviciu de date fals: păstrează datele în memorie, fără bază de date SQLite
    public class FakeProgramareService : IProgramareService
    {
        public List<Specialist> Specialisti { get; }
        public List<ProgramareSalon> Programari { get; }

        // Când este true, orice operație aruncă o excepție (simulează o eroare a bazei de date)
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

        public void InitializeazaBaza() => VerificaEroare();

        public List<Specialist> CitesteSpecialisti()
        {
            VerificaEroare();
            return new List<Specialist>(Specialisti);
        }

        public List<ProgramareSalon> CitesteProgramari()
        {
            VerificaEroare();
            return new List<ProgramareSalon>(Programari);
        }

        public void Adauga(ProgramareSalon programare)
        {
            VerificaEroare();
            programare.Id = Programari.Count == 0 ? 1 : Programari.Max(p => p.Id) + 1;
            Programari.Add(programare);
            NumarAdaugari++;
        }

        public void Modifica(ProgramareSalon programare)
        {
            VerificaEroare();
            NumarModificari++;
        }

        public void Sterge(ProgramareSalon programare)
        {
            VerificaEroare();
            Programari.RemoveAll(p => p.Id == programare.Id);
            NumarStergeri++;
        }

        private void VerificaEroare()
        {
            if (ArunciExceptie)
                throw new InvalidOperationException("Eroare simulată a bazei de date.");
        }
    }
}