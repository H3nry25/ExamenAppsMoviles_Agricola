using ExamenAppsMoviles.Data;
using ExamenAppsMoviles.Models;

namespace ExamenAppsMoviles
{
    public partial class ListaCajasPage : ContentPage
    {
        private readonly Cajas _cajas = new("floricolapostcosecha.db");

        public ListaCajasPage()
        {
            InitializeComponent();
            pckTipoCaja.SelectedIndex = 0;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            CargarCajas();
        }

        private void CargarCajas()
        {
            string filtro = txtCliente?.Text?.Trim() ?? string.Empty;
            cvCajas.ItemsSource = string.IsNullOrWhiteSpace(filtro)
                ? _cajas.Leer()
                : _cajas.LeerPorTexto(filtro);
        }

        private void OnBuscarClicked(object sender, EventArgs e)
        {
            CargarCajas();
        }

        private async void OnCrearCajaClicked(object sender, EventArgs e)
        {
            string cliente = txtCliente.Text?.Trim() ?? string.Empty;
            string etiqueta = txtCodigoEtiqueta.Text?.Trim() ?? string.Empty;
            string tipo = pckTipoCaja.SelectedItem?.ToString() ?? "QB";

            if (string.IsNullOrWhiteSpace(cliente) || string.IsNullOrWhiteSpace(etiqueta))
            {
                await DisplayAlert("Validación", "Ingrese el cliente y el código de etiqueta.", "OK");
                return;
            }

            var nueva = new Caja
            {
                Cliente = cliente,
                TipoCaja = tipo,
                CodigoEtiqueta = etiqueta,
                Estado = "Armando"
            };

            _cajas.Insertar(nueva);
            txtCliente.Text = string.Empty;
            txtCodigoEtiqueta.Text = string.Empty;
            CargarCajas();
        }

        private async void OnCajaSeleccionada(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is Caja caja)
            {
                cvCajas.SelectedItem = null;
                await Navigation.PushAsync(new DetalleCajaPage(caja.Id));
            }
        }

        private async void OnVariedadesClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new VariedadesPage());
        }

        private async void OnReporteRechazosClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ReporteRechazosPage());
        }
    }
}
