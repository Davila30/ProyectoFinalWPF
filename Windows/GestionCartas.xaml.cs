using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ProyectoFinalUD2
{
    public partial class GestionCartas : Window
    {
        private const string FiltroTodas = "Todas las rarezas";
        private static readonly string[] Rarezas = { "Común", "Infrecuente", "Rara", "Épica" };
        private static readonly string[] Acabados = { "Normal", "Foil" };

        public GestionCartas()
        {
            InitializeComponent();

            cbRarezaCarta.ItemsSource = Rarezas;
            cbRarezaCarta.SelectedIndex = 0;
            cbAcabado.ItemsSource = Acabados;
            cbAcabado.SelectedIndex = 0;
            cbRareza.ItemsSource = new List<string> { FiltroTodas }.Concat(Rarezas).ToList();
            cbRareza.SelectedIndex = 0;

            CargarSets();
        }

        private void CargarSets()
        {
            try
            {
                lbSets.ItemsSource = SetDb.ObtenerTodos();
            }
            catch (SQLiteException ex)
            {
                MostrarErrorBD("No se pudieron cargar los sets", ex);
            }
        }

        // Al cambiar de set, se cargan sus cartas con una consulta parametrizada
        private void Set_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LimpiarFormulario();
            CargarCartas();
        }

        private void Filtro_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            CargarCartas();
        }

        private void CargarCartas()
        {
            if (lbSets.SelectedItem is not Set set)
            {
                lstCartas.ItemsSource = null;
                return;
            }

            string? rareza = cbRareza.SelectedItem as string;
            if (rareza == FiltroTodas)
            {
                rareza = null;
            }

            try
            {
                lstCartas.ItemsSource = CartaDb.ObtenerPorSet(set.Id, rareza);
            }
            catch (SQLiteException ex)
            {
                MostrarErrorBD("No se pudieron cargar las cartas", ex);
            }
        }

        private void Guardar_Click(object sender, RoutedEventArgs e)
        {
            if (lbSets.SelectedItem is not Set set)
            {
                Aviso("Selecciona un set antes de añadir o modificar cartas.");
                return;
            }

            string nombre = txtNombre.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                Aviso("El nombre de la carta es obligatorio.");
                return;
            }

            if (!int.TryParse(txtCoste.Text, out int coste) || coste < 0)
            {
                Aviso("El coste debe ser un número entero igual o mayor que cero.");
                return;
            }

            if (cbRarezaCarta.SelectedItem is not string rareza)
            {
                Aviso("Selecciona una rareza.");
                return;
            }

            if (cbAcabado.SelectedItem is not string acabado)
            {
                Aviso("Selecciona un acabado.");
                return;
            }

            if (!int.TryParse(txtCopias.Text, out int copias) || copias < 0)
            {
                Aviso("Las copias deben ser un número entero igual o mayor que cero.");
                return;
            }

            if (!double.TryParse(txtPrecio.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out double precio)
                || precio < 0)
            {
                Aviso("El precio debe ser un número igual o mayor que cero.");
                return;
            }

            Carta carta = new Carta
            {
                Nombre = nombre,
                SetId = set.Id,
                Coste = coste,
                Rareza = rareza,
                Acabado = acabado,
                Copias = copias,
                Precio = precio
            };

            try
            {
                if (lstCartas.SelectedItem is Carta seleccionada)
                {
                    carta.Id = seleccionada.Id;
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

                CargarCartas();
                LimpiarFormulario();
            }
            catch (SQLiteException ex)
            {
                MostrarErrorBD("No se pudo guardar la carta", ex);
            }
        }

        private void Eliminar_Click(object sender, RoutedEventArgs e)
        {
            if (lstCartas.SelectedItem is not Carta seleccionada)
            {
                Aviso("Selecciona una carta para eliminar.");
                return;
            }

            MessageBoxResult confirmacion = MessageBox.Show(
                $"¿Seguro que quieres eliminar la carta {seleccionada.Nombre}? No se puede deshacer.",
                "Confirmar eliminación", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (confirmacion != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                CartaDb.Eliminar(seleccionada.Id);
                CargarCartas();
                LimpiarFormulario();
                MessageBox.Show($"Se ha eliminado la carta {seleccionada.Nombre}.", "Correcto",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (SQLiteException ex)
            {
                MostrarErrorBD("No se pudo eliminar la carta", ex);
            }
        }

        private void Limpiar_Click(object sender, RoutedEventArgs e)
        {
            LimpiarFormulario();
        }

        // Vacía el formulario y deselecciona la carta
        private void LimpiarFormulario()
        {
            txtNombre.Clear();
            txtCoste.Clear();
            txtCopias.Text = "0";
            txtPrecio.Text = "0";
            cbRarezaCarta.SelectedIndex = 0;
            cbAcabado.SelectedIndex = 0;
            lstCartas.SelectedItem = null;
            btnEliminar.IsEnabled = false;
        }

        // Rellena el formulario con la carta seleccionada
        private void Carta_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstCartas.SelectedItem is not Carta carta)
            {
                btnEliminar.IsEnabled = false;
                return;
            }

            txtNombre.Text = carta.Nombre;
            txtCoste.Text = carta.Coste.ToString();
            cbRarezaCarta.SelectedItem = carta.Rareza;
            cbAcabado.SelectedItem = carta.Acabado;
            txtCopias.Text = carta.Copias.ToString();
            txtPrecio.Text = carta.Precio.ToString(CultureInfo.CurrentCulture);
            btnEliminar.IsEnabled = true;
        }

        private static void Aviso(string mensaje)
        {
            MessageBox.Show(mensaje, "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private static void MostrarErrorBD(string mensaje, SQLiteException ex)
        {
            MessageBox.Show($"{mensaje}: {ex.Message}", "Error de base de datos",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}