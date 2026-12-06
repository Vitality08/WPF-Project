using System.Windows.Data;
using SalonFrumusete.Models;
using SalonFrumusete.ViewModels;

namespace SalonFrumusete.Tests
{
    public class MainViewModelTests
    {
        private static (MainViewModel Vm, FakeDialogService Dialog, FakeProgramareService Date) CreeazaViewModel()
        {
            var dialog = new FakeDialogService();
            var date = new FakeProgramareService();
            return (new MainViewModel(dialog, date), dialog, date);
        }

        private static int NumarElementeAfisate(MainViewModel vm)
            => vm.ProgramariView.Cast<object>().Count();

        [Fact]
        public void Pornire_ContineZeceProgramariDeTest()
        {
            var (vm, _, _) = CreeazaViewModel();

            Assert.Equal(10, vm.Programari.Count);
            Assert.Equal(3, vm.Specialisti.Count);
            Assert.Equal(10, NumarElementeAfisate(vm));
        }

        [Fact]
        public void Pornire_CandBazaDeDateEsueaza_NuInchideAplicatiaSiAfiseazaMesaj()
        {
            var dialog = new FakeDialogService();
            var date = new FakeProgramareService { ArunciExceptie = true };

            var vm = new MainViewModel(dialog, date);

            Assert.Empty(vm.Programari);
            Assert.Single(dialog.Mesaje);
            Assert.Contains("Nu s-au putut încărca datele", dialog.Mesaje[0]);
        }

        [Fact]
        public void Salveaza_FaraNumeClient_EsteBlocata()
        {
            var (vm, _, _) = CreeazaViewModel();
            vm.NumeClientInput = "   ";

            Assert.False(vm.SalveazaCommand.CanExecute(null));
            Assert.Equal("Numele clientului este obligatoriu.", vm.EroareNumeClient);
        }

        [Fact]
        public void Salveaza_CuNumeValid_EsteDeblocata()
        {
            var (vm, _, _) = CreeazaViewModel();
            vm.NumeClientInput = "Client Test";

            Assert.True(vm.SalveazaCommand.CanExecute(null));
            Assert.Equal(string.Empty, vm.EroareNumeClient);
        }

        [Fact]
        public void Salveaza_CuNumePreaScurt_EsteBlocata()
        {
            var (vm, _, _) = CreeazaViewModel();
            vm.NumeClientInput = "A";

            Assert.False(vm.SalveazaCommand.CanExecute(null));
        }

        [Theory]
        [InlineData("-5")]
        [InlineData("0")]
        [InlineData("abc")]
        [InlineData("1000000")]
        public void Salveaza_CuPretInvalid_EsteBlocata(string pret)
        {
            var (vm, _, _) = CreeazaViewModel();
            vm.NumeClientInput = "Client Test";
            vm.PretPersonalizatInput = pret;

            Assert.False(vm.SalveazaCommand.CanExecute(null));
            Assert.NotEqual(string.Empty, vm.EroarePret);
        }

        [Fact]
        public void Salveaza_CuDurataInAfaraIntervalului_EsteBlocata()
        {
            var (vm, _, _) = CreeazaViewModel();
            vm.NumeClientInput = "Client Test";
            vm.DurataInput = 10;

            Assert.False(vm.SalveazaCommand.CanExecute(null));
        }

        [Fact]
        public void Salveaza_ProgramareNoua_SeAdaugaCuPretCalculatDinDurata()
        {
            var (vm, dialog, date) = CreeazaViewModel();
            vm.NumeClientInput = "Client Test";
            vm.DurataInput = 45;

            vm.SalveazaCommand.Execute(null);

            Assert.Equal(11, vm.Programari.Count);
            var noua = vm.Programari.Last();
            Assert.Equal("Client Test", noua.NumeClient);
            Assert.Equal(11, noua.Id);
            Assert.Equal(45, noua.DurataMinute);
            Assert.Equal(180m, noua.Pret); // 45 minute x 4
            Assert.Equal(1, date.NumarAdaugari);
            Assert.Contains("Programare adăugată cu succes!", dialog.Mesaje);
        }

        [Fact]
        public void Salveaza_CuPretIntrodus_FolosestePretulIntrodus()
        {
            var (vm, _, _) = CreeazaViewModel();
            vm.NumeClientInput = "Client Test";
            vm.PretPersonalizatInput = "500";

            vm.SalveazaCommand.Execute(null);

            Assert.Equal(500m, vm.Programari.Last().Pret);
        }

        [Fact]
        public void Salveaza_CandBazaDeDateEsueaza_NuAdaugaProgramareaSiAfiseazaMesaj()
        {
            var (vm, dialog, date) = CreeazaViewModel();
            vm.NumeClientInput = "Client Test";
            date.ArunciExceptie = true;

            vm.SalveazaCommand.Execute(null);

            Assert.Equal(10, vm.Programari.Count);
            Assert.Contains(dialog.Mesaje, m => m.Contains("Nu s-a putut salva programarea"));
        }

        [Fact]
        public void Editeaza_ModificaProgramareaExistentaFaraSaAdaugeUna()
        {
            var (vm, _, date) = CreeazaViewModel();
            vm.ProgramareSelectata = vm.Programari[0];

            vm.EditeazaCommand.Execute(null);
            Assert.Equal("Victoria Lungu", vm.NumeClientInput);

            vm.NumeClientInput = "Victoria Modificata";
            vm.SalveazaCommand.Execute(null);

            Assert.Equal(10, vm.Programari.Count);
            Assert.Equal("Victoria Modificata", vm.Programari[0].NumeClient);
            Assert.Equal(1, date.NumarModificari);
        }

        [Fact]
        public void Sterge_CuConfirmare_EliminaProgramarea()
        {
            var (vm, dialog, date) = CreeazaViewModel();
            dialog.RaspunsConfirmare = true;
            vm.ProgramareSelectata = vm.Programari[0];

            vm.StergeCommand.Execute(null);

            Assert.Equal(9, vm.Programari.Count);
            Assert.DoesNotContain(vm.Programari, p => p.NumeClient == "Victoria Lungu");
            Assert.Equal(1, date.NumarStergeri);
        }

        [Fact]
        public void Sterge_FaraConfirmare_PastreazaProgramarea()
        {
            var (vm, dialog, date) = CreeazaViewModel();
            dialog.RaspunsConfirmare = false;
            vm.ProgramareSelectata = vm.Programari[0];

            vm.StergeCommand.Execute(null);

            Assert.Equal(10, vm.Programari.Count);
            Assert.Equal(0, date.NumarStergeri);
        }

        [Fact]
        public void Sterge_FaraSelectie_EsteBlocata()
        {
            var (vm, _, _) = CreeazaViewModel();
            vm.ProgramareSelectata = null;

            Assert.False(vm.StergeCommand.CanExecute(null));
        }

        [Fact]
        public void Cautare_DupaNume_AfiseazaDoarPotrivirile()
        {
            var (vm, _, _) = CreeazaViewModel();

            vm.TextCautare = "victoria";

            Assert.Equal(1, NumarElementeAfisate(vm));
            Assert.Equal("Victoria Lungu", vm.ProgramariView.Cast<ProgramareSalon>().First().NumeClient);
        }

        [Fact]
        public void Filtru_DupaServiciu_AfiseazaDoarServiciulAles()
        {
            var (vm, _, _) = CreeazaViewModel();

            vm.FiltruServiciu = "Tratament Facial";

            Assert.Equal(2, NumarElementeAfisate(vm));
            Assert.All(vm.ProgramariView.Cast<ProgramareSalon>(), p => Assert.Equal("Tratament Facial", p.Serviciu));
        }

        [Fact]
        public void Sortare_DupaPretDescrescator_PuneCeaMaiScumpaPrima()
        {
            var (vm, _, _) = CreeazaViewModel();

            vm.SortareSelectata = "Preț (descrescător)";

            Assert.Equal(800m, vm.ProgramariView.Cast<ProgramareSalon>().First().Pret);
        }

        [Fact]
        public void Grupare_DupaStare_CreeazaUnSingurGrupCuToateProgramarile()
        {
            var (vm, _, _) = CreeazaViewModel();

            vm.GrupareSelectata = "Stare";

            Assert.Single(vm.ProgramariView.Groups);
            var grup = (CollectionViewGroup)vm.ProgramariView.Groups[0];
            Assert.Equal("În așteptare", grup.Name);
            Assert.Equal(10, grup.ItemCount);
        }

        [Fact]
        public void Grupare_DupaServiciu_CreeazaPatruGrupuri()
        {
            var (vm, _, _) = CreeazaViewModel();

            vm.GrupareSelectata = "Serviciu";

            Assert.Equal(4, vm.ProgramariView.Groups.Count);
        }

        [Fact]
        public void Reseteaza_GolesteFormularul()
        {
            var (vm, _, _) = CreeazaViewModel();
            vm.NumeClientInput = "Ceva";
            vm.PretPersonalizatInput = "123";
            vm.ConfirmataInput = true;

            vm.ReseteazaCommand.Execute(null);

            Assert.Equal(string.Empty, vm.NumeClientInput);
            Assert.Equal(string.Empty, vm.PretPersonalizatInput);
            Assert.False(vm.ConfirmataInput);
        }
    }
}
