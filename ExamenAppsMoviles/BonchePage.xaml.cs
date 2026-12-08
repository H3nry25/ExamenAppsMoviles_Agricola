using ExamenAppsMoviles.Data;
using ExamenAppsMoviles.Models;

namespace ExamenAppsMoviles
{
    public partial class BonchePage : ContentPage
    {
        private readonly int _cajaId;
        private readonly int? _boncheId;
        private readonly Variedades _variedadesRepo = new("floricolapostcosecha.db");
        private readonly Cajas _cajasRepo = new("floricolapostcosecha.db");
        private readonly Bonches _bonchesRepo = new("floricolapostcosecha.db");
        private List<Variedad> _variedades = new();

        public BonchePage(int cajaId, int? boncheId = null)
        {
            InitializeComponent();
            _cajaId = cajaId;
            _boncheId = boncheId;
            Title = boncheId.HasValue ? "Editar Bonche" : "Nuevo Bonche";

            CargarVariedades();
            if (_boncheId.HasValue)
            {
                CargarBonche(_boncheId.Value);
                btnEliminar.IsVisible = true;
            }
        }

        private void CargarVariedades()
        {
            _variedades = _variedadesRepo.Leer();
            pckVariedad.ItemsSource = _variedades;
        }

        private void CargarBonche(int boncheId)
        {
            var bonche = _bonchesRepo.LeerPorId(boncheId);
            if (bonche == null) return;

            pckVariedad.SelectedItem = _variedades.FirstOrDefault(v => v.Id == bonche.VariedadId);
            txtBloque.Text = bonche.Bloque;
            txtCosechador.Text = bonche.Cosechador;
            txtLongitud.Text = bonche.LongitudCm.ToString();
            swtRechazado.IsToggled = bonche.Rechazado;
            txtCausaRechazo.Text = bonche.CausaRechazo;
            pnlCausaRechazo.IsVisible = bonche.Rechazado;
            ActualizarTallos(bonche.LongitudCm);
        }

        private void OnLongitudChanged(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(txtLongitud.Text, out int longitud))
            {
                ActualizarTallos(longitud);
            }
        }

        private int CalcularTallos(int longitudCm) => longitudCm >= 80 ? 20 : 25;

        private void ActualizarTallos(int longitudCm)
        {
            int tallos = CalcularTallos(longitudCm);
            lblTallosCalculados.Text = $"Tallos: {tallos} (automático)";
        }

        private void OnRechazadoToggled(object sender, ToggledEventArgs e)
        {
            pnlCausaRechazo.IsVisible = e.Value;
        }

        private async void OnGuardarClicked(object sender, EventArgs e)
        {
            var caja = _cajasRepo.LeerPorId(_cajaId);
            if (caja == null) return;

            if (caja.EstaCerrada)
            {
                await DisplayAlert("Caja Cerrada", "No se puede modificar una caja cerrada.", "OK");
                return;
            }

            if (pckVariedad.SelectedItem is not Variedad variedad)
            {
                await DisplayAlert("Validación", "Seleccione una variedad.", "OK");
                return;
            }

            string bloque = txtBloque.Text?.Trim() ?? string.Empty;
            string cosechador = txtCosechador.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(bloque) || string.IsNullOrWhiteSpace(cosechador))
            {
                await DisplayAlert("Validación", "Ingrese el bloque y el cosechador.", "OK");
                return;
            }

            if (!int.TryParse(txtLongitud.Text, out int longitudCm) || longitudCm <= 0)
            {
                await DisplayAlert("Validación", "Ingrese una longitud válida en cm.", "OK");
                return;
            }

            // Regla 2: Longitud dentro del rango de la variedad
            if (longitudCm < variedad.LongitudMinCm || longitudCm > variedad.LongitudMaxCm)
            {
                await DisplayAlert(
                    "Longitud fuera de rango",
                    $"Para la variedad {variedad.Nombre}, la longitud debe estar entre {variedad.LongitudMinCm} cm y {variedad.LongitudMaxCm} cm.",
                    "OK");
                return;
            }

            bool rechazado = swtRechazado.IsToggled;
            string? causaRechazo = txtCausaRechazo.Text?.Trim();
            if (rechazado && string.IsNullOrWhiteSpace(causaRechazo))
            {
                await DisplayAlert("Validación", "Debe indicar la causa de rechazo.", "OK");
                return;
            }

            // Regla 1: Límite de capacidad (QB: 4, HB: 8). Los rechazados no cuentan.
            if (!rechazado)
            {
                int validosActuales = _bonchesRepo.ContarValidosEnCaja(_cajaId, _boncheId);
                if (validosActuales >= caja.CapacidadMaxima)
                {
                    await DisplayAlert(
                        "Caja llena",
                        $"Una caja {caja.TipoCaja} admite máximo {caja.CapacidadMaxima} bonches válidos.",
                        "OK");
                    return;
                }
            }

            var bonche = new Bonche
            {
                Id = _boncheId ?? 0,
                CajaId = _cajaId,
                VariedadId = variedad.Id,
                Bloque = bloque,
                Cosechador = cosechador,
                LongitudCm = longitudCm,
                Tallos = CalcularTallos(longitudCm),
                Rechazado = rechazado,
                CausaRechazo = rechazado ? causaRechazo : null
            };

            if (_boncheId.HasValue)
            {
                _bonchesRepo.Actualizar(bonche);
            }
            else
            {
                _bonchesRepo.Insertar(bonche);
            }

            await Navigation.PopAsync();
        }

        private async void OnVolverClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void OnEliminarClicked(object sender, EventArgs e)
        {
            if (!_boncheId.HasValue) return;
            bool confirmar = await DisplayAlert("Eliminar", "¿Desea eliminar este bonche?", "Sí", "No");
            if (confirmar)
            {
                _bonchesRepo.Eliminar(_boncheId.Value);
                await Navigation.PopAsync();
            }
        }
    }
}
