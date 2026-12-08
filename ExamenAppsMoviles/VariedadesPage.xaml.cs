using ExamenAppsMoviles.Data;
using ExamenAppsMoviles.Models;

namespace ExamenAppsMoviles
{
    public partial class VariedadesPage : ContentPage
    {
        private readonly Variedades _variedades = new("floricolapostcosecha.db");
        private int? _variedadEditandoId;

        public VariedadesPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            CargarVariedades();
        }

        private void CargarVariedades()
        {
            string filtro = txtNombre?.Text?.Trim() ?? string.Empty;
            cvVariedades.ItemsSource = string.IsNullOrWhiteSpace(filtro)
                ? _variedades.Leer()
                : _variedades.LeerPorNombre(filtro);
        }

        private void OnListarClicked(object sender, EventArgs e)
        {
            CargarVariedades();
        }

        private void LimpiarFormulario()
        {
            _variedadEditandoId = null;
            lblTituloForm.Text = "Nueva Variedad";
            txtNombre.Text = string.Empty;
            txtColor.Text = string.Empty;
            txtLongMin.Text = string.Empty;
            txtLongMax.Text = string.Empty;
            btnEliminar.IsVisible = false;
            cvVariedades.SelectedItem = null;
        }

        private void OnVariedadSeleccionada(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is Variedad variedad)
            {
                _variedadEditandoId = variedad.Id;
                lblTituloForm.Text = $"Editando: {variedad.Nombre}";
                txtNombre.Text = variedad.Nombre;
                txtColor.Text = variedad.Color;
                txtLongMin.Text = variedad.LongitudMinCm.ToString();
                txtLongMax.Text = variedad.LongitudMaxCm.ToString();
                btnEliminar.IsVisible = true;
            }
        }

        private async void OnGuardarClicked(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text?.Trim() ?? string.Empty;
            string color = txtColor.Text?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(color))
            {
                await DisplayAlert("Validación", "Ingrese el nombre y el color de la variedad.", "OK");
                return;
            }

            if (!int.TryParse(txtLongMin.Text, out int longMin) ||
                !int.TryParse(txtLongMax.Text, out int longMax) ||
                longMin <= 0 || longMax < longMin)
            {
                await DisplayAlert("Validación", "Ingrese un rango de longitud válido (Mín <= Máx).", "OK");
                return;
            }

            var variedad = new Variedad
            {
                Id = _variedadEditandoId ?? 0,
                Nombre = nombre,
                Color = color,
                LongitudMinCm = longMin,
                LongitudMaxCm = longMax
            };

            if (_variedadEditandoId.HasValue)
            {
                _variedades.Actualizar(variedad);
            }
            else
            {
                _variedades.Insertar(variedad);
            }

            LimpiarFormulario();
            CargarVariedades();
        }

        private void OnLimpiarClicked(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private async void OnEliminarClicked(object sender, EventArgs e)
        {
            if (!_variedadEditandoId.HasValue) return;

            bool confirmar = await DisplayAlert("Eliminar", "¿Desea eliminar esta variedad?", "Sí", "No");
            if (!confirmar) return;

            try
            {
                _variedades.Eliminar(_variedadEditandoId.Value);
                LimpiarFormulario();
                CargarVariedades();
            }
            catch
            {
                await DisplayAlert("No se puede eliminar", "Esta variedad está siendo usada en uno o más bonches.", "OK");
            }
        }

        private async void OnVolverClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
