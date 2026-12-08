using ExamenAppsMoviles.Data;

namespace ExamenAppsMoviles
{
    public partial class ReporteRechazosPage : ContentPage
    {
        private readonly Bonches _bonchesRepo = new("floricolapostcosecha.db");

        public ReporteRechazosPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            var rechazados = _bonchesRepo.LeerRechazados();
            cvRechazos.ItemsSource = rechazados;
            int totalTallos = rechazados.Sum(b => b.Tallos);
            lblResumen.Text = $"Total bonches rechazados: {rechazados.Count} ({totalTallos} tallos)";
        }

        private async void OnVolverClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
