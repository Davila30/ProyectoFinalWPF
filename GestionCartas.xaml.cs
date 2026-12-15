using System.Data.SQLite;
using System.Windows;
using System.Windows.Controls;

namespace ProyectoFinalUD2
{
    public partial class GestionCartas : Window
    {
        private const string FiltroTodas = "Todas las rarezas";

        public GestionCartas()
        {
            InitializeComponent();
            ActualizarRarezaSeleccionada();

            try
            {
                Db.Inicializar();
                CargarRarezas();
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show($"No se pudieron cargar las cartas: {ex.Message}",
                    "Error de base de datos", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Guardar_Click(object sender, RoutedEventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string setCodigo = txtSetCodigo.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(setCodigo))
            {
                MostrarError("El nombre de la carta y el código del set son obligatorios.");
                return;
            }

            if (!int.TryParse(txtCoste.Text, out int coste) || coste < 0)
            {
                MostrarError("El coste debe ser un número entero igual o mayor que cero.");
                return;
            }

            string? rareza = ObtenerRarezaSeleccionada();
            if (rareza is null)
            {
                MostrarError("Selecciona una rareza.");
                return;
            }

            string? acabado = ObtenerAcabadoSeleccionado();
            if (acabado is null)
            {
                MostrarError("Selecciona un acabado.");
                return;
            }

            Carta carta = new Carta
            {
                Nombre = nombre,
                SetCodigo = setCodigo,
                Coste = coste,
                Rareza = rareza,
                Acabado = acabado,
                Copias = (int)sliderCopias.Value
            };

            try
            {
                if (lstCartas.SelectedItem is Carta cartaSeleccionada)
                {
                    carta.Id = cartaSeleccionada.Id;
                    CartaDb.Actualizar(carta);
                    MessageBox.Show($"Se ha actualizado la carta {carta.Nombre}.", "Correcto",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    CartaDb.Insertar(carta);
                    MessageBox.Show($"Se ha añadido la carta {carta.Nombre}.", "Correcto",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }

                CargarRarezas();
                LimpiarFormulario();
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show($"No se pudo guardar la carta: {ex.Message}",
                    "Error de base de datos", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Eliminar_Click(object sender, RoutedEventArgs e)
        {
            if (lstCartas.SelectedItem is not Carta cartaSeleccionada)
            {
                MostrarError("Selecciona una carta para eliminar.");
                return;
            }

            try
            {
                CartaDb.Eliminar(cartaSeleccionada.Id);
                CargarRarezas();
                LimpiarFormulario();
                MessageBox.Show($"Se ha eliminado la carta {cartaSeleccionada.Nombre}.", "Correcto",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show($"No se pudo eliminar la carta: {ex.Message}",
                    "Error de base de datos", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Limpiar_Click(object sender, RoutedEventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            if (txtNombre is null || txtSetCodigo is null || txtCoste is null || rbComun is null ||
                rbNormal is null || sliderCopias is null || chkCondiciones is null ||
                btnGuardar is null || btnEliminar is null || lstCartas is null)
            {
                return;
            }

            txtNombre.Clear();
            txtSetCodigo.Clear();
            txtCoste.Clear();
            rbComun.IsChecked = true;
            rbNormal.IsChecked = true;
            sliderCopias.Value = 0;
            chkCondiciones.IsChecked = false;
            lstCartas.SelectedItem = null;
            btnGuardar.IsEnabled = false;
            btnEliminar.IsEnabled = false;
            ActualizarRarezaSeleccionada();
        }

        private void Rareza_Checked(object sender, RoutedEventArgs e)
        {
            ActualizarRarezaSeleccionada();
        }

        private void ActualizarRarezaSeleccionada()
        {
            if (txtRarezaSeleccionada is null)
            {
                return;
            }

            string? rareza = ObtenerRarezaSeleccionada();
            txtRarezaSeleccionada.Text = rareza is null ? string.Empty : $"Rareza seleccionada: {rareza}";
        }

        private string? ObtenerRarezaSeleccionada()
        {
            if (rbComun?.IsChecked == true) return "Común";
            if (rbInfrecuente?.IsChecked == true) return "Infrecuente";
            if (rbRara?.IsChecked == true) return "Rara";
            if (rbEpica?.IsChecked == true) return "Épica";
            return null;
        }

        private string? ObtenerAcabadoSeleccionado()
        {
            if (rbNormal?.IsChecked == true) return "Normal";
            if (rbFoil?.IsChecked == true) return "Foil";
            return null;
        }

        private void Condiciones_Changed(object sender, RoutedEventArgs e)
        {
            if (chkCondiciones is not null && btnGuardar is not null)
            {
                btnGuardar.IsEnabled = chkCondiciones.IsChecked == true;
            }
        }

        private void RarezaFiltro_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbRarezas is null || lstCartas is null)
            {
                return;
            }

            try
            {
                CargarCartas();
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show($"No se pudieron filtrar las cartas: {ex.Message}",
                    "Error de base de datos", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Carta_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstCartas is null || btnEliminar is null)
            {
                return;
            }

            if (lstCartas.SelectedItem is not Carta carta)
            {
                btnEliminar.IsEnabled = false;
                return;
            }

            txtNombre.Text = carta.Nombre;
            txtSetCodigo.Text = carta.SetCodigo;
            txtCoste.Text = carta.Coste.ToString();
            rbComun.IsChecked = carta.Rareza == "Común";
            rbInfrecuente.IsChecked = carta.Rareza == "Infrecuente";
            rbRara.IsChecked = carta.Rareza == "Rara";
            rbEpica.IsChecked = carta.Rareza == "Épica";
            rbNormal.IsChecked = carta.Acabado == "Normal";
            rbFoil.IsChecked = carta.Acabado == "Foil";
            sliderCopias.Value = Math.Clamp(carta.Copias, 0, 20);
            btnEliminar.IsEnabled = true;
            btnGuardar.IsEnabled = chkCondiciones.IsChecked == true;
            ActualizarRarezaSeleccionada();
        }

        private void CargarRarezas()
        {
            if (cmbRarezas is null)
            {
                return;
            }

            string? filtroSeleccionado = cmbRarezas.SelectedItem as string;
            List<string> rarezas = CartaDb.ObtenerTodos()
                .Select(carta => carta.Rareza)
                .Where(rareza => !string.IsNullOrWhiteSpace(rareza))
                .Distinct()
                .OrderBy(rareza => rareza)
                .ToList();

            cmbRarezas.Items.Clear();
            cmbRarezas.Items.Add(FiltroTodas);
            foreach (string rareza in rarezas)
            {
                cmbRarezas.Items.Add(rareza);
            }

            cmbRarezas.SelectedItem = filtroSeleccionado is not null && cmbRarezas.Items.Contains(filtroSeleccionado)
                ? filtroSeleccionado
                : FiltroTodas;
            CargarCartas();
        }

        private void CargarCartas()
        {
            if (cmbRarezas is null || lstCartas is null)
            {
                return;
            }

            List<Carta> cartas = CartaDb.ObtenerTodos();
            if (cmbRarezas.SelectedItem is string rareza && rareza != FiltroTodas)
            {
                cartas = cartas.Where(carta => carta.Rareza == rareza).ToList();
            }

            lstCartas.ItemsSource = cartas;
        }

        private static void MostrarError(string mensaje)
        {
            MessageBox.Show(mensaje, "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
