namespace SalonFrumusete.Services
{
    public interface IDialogService
    {
        void Informare(string mesaj, string titlu);
        void Atentie(string mesaj, string titlu);
        bool Confirma(string mesaj, string titlu);
    }
}
