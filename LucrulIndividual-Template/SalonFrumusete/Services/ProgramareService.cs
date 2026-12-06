using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using SalonFrumusete.Data;
using SalonFrumusete.Models;

namespace SalonFrumusete.Services
{
    public class ProgramareService : IProgramareService
    {
        // Creează baza (dacă nu există) și o populează cu datele inițiale (dacă este goală)
        public void InitializeazaBaza()
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();

            if (!db.Specialisti.Any())
            {
                var (specialisti, programari) = DateInitiale.Creeaza();
                db.Specialisti.AddRange(specialisti);
                db.Programari.AddRange(programari);
                db.SaveChanges();
            }
        }

        public List<Specialist> CitesteSpecialisti()
        {
            using var db = new AppDbContext();
            return db.Specialisti.AsNoTracking().OrderBy(s => s.Id).ToList();
        }

        public List<ProgramareSalon> CitesteProgramari()
        {
            using var db = new AppDbContext();
            return db.Programari
                .Include(p => p.SpecialistAlocat)
                .AsNoTracking()
                .OrderBy(p => p.Id)
                .ToList();
        }

        public void Adauga(ProgramareSalon programare)
        {
            using var db = new AppDbContext();

            var entitate = new ProgramareSalon();
            CopiazaValorile(programare, entitate);

            db.Programari.Add(entitate);
            db.SaveChanges();

            // Id-ul este generat de baza de date; îl transmitem obiectului din interfață
            programare.Id = entitate.Id;
            programare.SpecialistId = entitate.SpecialistId;
        }

        public void Modifica(ProgramareSalon programare)
        {
            using var db = new AppDbContext();

            var existenta = db.Programari.Find(programare.Id)
                ?? throw new InvalidOperationException("Programarea nu mai există în baza de date.");

            CopiazaValorile(programare, existenta);
            db.SaveChanges();
        }

        public void Sterge(ProgramareSalon programare)
        {
            using var db = new AppDbContext();

            var existenta = db.Programari.Find(programare.Id);
            if (existenta == null)
                return;

            db.Programari.Remove(existenta);
            db.SaveChanges();
        }

        private static void CopiazaValorile(ProgramareSalon sursa, ProgramareSalon destinatie)
        {
            int specialistId = sursa.SpecialistAlocat?.Id ?? sursa.SpecialistId;
            if (specialistId == 0)
                throw new InvalidOperationException("Programarea trebuie să aibă un specialist alocat.");

            destinatie.NumeClient = sursa.NumeClient;
            destinatie.Telefon = sursa.Telefon;
            destinatie.Serviciu = sursa.Serviciu;
            destinatie.DataOra = sursa.DataOra;
            destinatie.DurataMinute = sursa.DurataMinute;
            destinatie.Pret = sursa.Pret;
            destinatie.EsteConfirmata = sursa.EsteConfirmata;
            destinatie.Observatii = sursa.Observatii;
            destinatie.SpecialistId = specialistId;
        }
    }
}
