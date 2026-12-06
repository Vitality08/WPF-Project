using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SalonFrumusete.Data;
using SalonFrumusete.Models;

namespace SalonFrumusete.Services
{
    public class ProgramareService : IProgramareService
    {
        public async Task InitializeazaBazaAsync()
        {
            await using var db = new AppDbContext();
            await db.Database.MigrateAsync();

            if (!await db.Specialisti.AnyAsync())
            {
                var (specialisti, programari) = DateInitiale.Creeaza();
                await db.Specialisti.AddRangeAsync(specialisti);
                await db.Programari.AddRangeAsync(programari);
                await db.SaveChangesAsync();
            }
        }

        public async Task<List<Specialist>> CitesteSpecialistiAsync()
        {
            await using var db = new AppDbContext();
            return await db.Specialisti.AsNoTracking().OrderBy(s => s.Id).ToListAsync();
        }

        public async Task<List<ProgramareSalon>> CitesteProgramariAsync()
        {
            await using var db = new AppDbContext();
            return await db.Programari
                .Include(p => p.SpecialistAlocat)
                .AsNoTracking()
                .OrderBy(p => p.Id)
                .ToListAsync();
        }

        public async Task AdaugaAsync(ProgramareSalon programare)
        {
            await using var db = new AppDbContext();

            var entitate = new ProgramareSalon();
            CopiazaValorile(programare, entitate);

            await db.Programari.AddAsync(entitate);
            await db.SaveChangesAsync();

            programare.Id = entitate.Id;
            programare.SpecialistId = entitate.SpecialistId;
        }

        public async Task ModificaAsync(ProgramareSalon programare)
        {
            await using var db = new AppDbContext();

            var existenta = await db.Programari.FindAsync(programare.Id)
                ?? throw new InvalidOperationException("Programarea nu mai există în baza de date.");

            CopiazaValorile(programare, existenta);
            await db.SaveChangesAsync();
        }

        public async Task StergeAsync(ProgramareSalon programare)
        {
            await using var db = new AppDbContext();

            var existenta = await db.Programari.FindAsync(programare.Id);
            if (existenta == null)
                return;

            db.Programari.Remove(existenta);
            await db.SaveChangesAsync();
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