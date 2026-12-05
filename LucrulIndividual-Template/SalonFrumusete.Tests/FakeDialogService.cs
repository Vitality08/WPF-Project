using SalonFrumusete.Services;

namespace SalonFrumusete.Tests
{
    // Dialog fals: nu deschide ferestre MessageBox, doar înregistrează mesajele
    public class FakeDialogService : IDialogService
    {
        public bool RaspunsConfirmare { get; set; } = true;
        public List<string> Mesaje { get; } = new();

        public void Informare(string mesaj, string titlu) => Mesaje.Add(mesaj);

        public void Atentie(string mesaj, string titlu) => Mesaje.Add(mesaj);

        public bool Confirma(string mesaj, string titlu)
        {
            Mesaje.Add(mesaj);
            return RaspunsConfirmare;
        }
    }
}
