using ExamenAppsMoviles.Data;
using ExamenAppsMoviles.Models;

namespace ExamenAppsMoviles
{
    public partial class DetalleCajaPage : ContentPage
    {
        private readonly int _cajaId;
        private readonly Cajas _cajas = new("floricolapostcosecha.db");
        private readonly Bonches _bonchesRepo = new("floricolapostcosecha.db");
        private Caja? _caja;
        private List<Bonche> _bonches = new();

        public DetalleCajaPage(int cajaId)
        {
            InitializeComponent();
            _cajaId = cajaId;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            CargarDatos();
        }

        private void CargarDatos()
        {
            _caja = _cajas.LeerPorId(_cajaId);
            if (_caja == null) return;

            _bonches = _bonchesRepo.LeerPorCaja(_cajaId);
            cvBonches.ItemsSource = _bonches;

            // Cabecera
            lblEtiqueta.Text = $"Caja {_caja.CodigoEtiqueta}";
            lblEstado.Text = _caja.Estado;
            lblClienteTipo.Text = $"Cliente: {_caja.Cliente} | Tipo: {_caja.TipoCaja} (Máx {_caja.CapacidadMaxima} bonches válidos)";

            lblFechaCierre.IsVisible = !string.IsNullOrEmpty(_caja.FechaCierre);
            lblFechaCierre.Text = $"Cerrada el: {_caja.FechaCierre}";

            lblMotivoReapertura.IsVisible = !string.IsNullOrEmpty(_caja.MotivoReapertura);
            lblMotivoReapertura.Text = $"Último motivo de reapertura: {_caja.MotivoReapertura}";

            // Resumen en tiempo real
            var bonchesValidos = _bonches.Where(b => !b.Rechazado).ToList();
            int totalTallos = bonchesValidos.Sum(b => b.Tallos);
            int variedadesDistintas = bonchesValidos.Select(b => b.VariedadId).Distinct().Count();

            lblTotalBonches.Text = $"{bonchesValidos.Count}/{_caja.CapacidadMaxima}";
            lblTotalTallos.Text = totalTallos.ToString();
            lblVariedades.Text = variedadesDistintas.ToString();

            // Estado de botones
            btnAgregarBonche.IsEnabled = !_caja.EstaCerrada;
            btnCerrarReabrir.Text = _caja.EstaCerrada ? "Reabrir Caja" : "Cerrar Caja";
        }

        private async void OnVolverClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void OnAgregarBoncheClicked(object sender, EventArgs e)
        {
            if (_caja == null || _caja.EstaCerrada) return;
            await Navigation.PushAsync(new BonchePage(_caja.Id));
        }

        private async void OnBoncheSeleccionado(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is Bonche bonche)
            {
                cvBonches.SelectedItem = null;
                if (_caja != null && _caja.EstaCerrada)
                {
                    await DisplayAlert("Caja Cerrada", "Una caja cerrada no puede editarse. Reábrala primero indicando el motivo.", "OK");
                    return;
                }
                await Navigation.PushAsync(new BonchePage(_cajaId, bonche.Id));
            }
        }

        private async void OnCerrarReabrirClicked(object sender, EventArgs e)
        {
            if (_caja == null) return;

            if (!_caja.EstaCerrada)
            {
                // Regla 6: No se permite cerrar una caja vacía ni con únicamente bonches rechazados
                bool tieneValidos = _bonches.Any(b => !b.Rechazado);
                if (_bonches.Count == 0 || !tieneValidos)
                {
                    await DisplayAlert("No se puede cerrar", "La caja no puede cerrarse vacía ni con únicamente bonches rechazados.", "OK");
                    return;
                }

                bool confirmar = await DisplayAlert("Cerrar Caja", "¿Desea cerrar esta caja?", "Sí", "No");
                if (confirmar)
                {
                    _cajas.Cerrar(_caja.Id);
                    CargarDatos();
                }
            }
            else
            {
                // Regla 5: Para modificar una caja cerrada se debe reabrir indicando obligatoriamente el motivo
                string motivo = await DisplayPromptAsync(
                    "Reabrir Caja",
                    "Ingrese el motivo obligatorio para reabrir la caja:",
                    accept: "Reabrir",
                    cancel: "Cancelar",
                    placeholder: "Motivo de reapertura");

                if (string.IsNullOrWhiteSpace(motivo))
                {
                    if (motivo != null)
                        await DisplayAlert("Validación", "El motivo de reapertura es obligatorio.", "OK");
                    return;
                }

                _cajas.Reabrir(_caja.Id, motivo.Trim());
                CargarDatos();
            }
        }
    }
}
