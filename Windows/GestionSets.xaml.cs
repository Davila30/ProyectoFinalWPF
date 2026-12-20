using System;
using System.Data.SQLite;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace ProyectoFinalUD2
{
    public partial class GestionSets : Window
    {
        public GestionSets()
        {
            InitializeComponent();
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
                MessageBox.Show($"No se pudieron cargar los sets: {ex.Message}",
                    "Error de base de datos", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Set_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lbSets.SelectedItem is not Set set)
            {
                txtNombre.Clear();
                txtCodigo.Clear();
                btnEliminar.IsEnabled = false;
                return;
            }

            txtNombre.Text = set.Nombre;
            txtCodigo.Text = set.Codigo;
            btnEliminar.IsEnabled = true;
        }

        private void Guardar_Click(object sender, RoutedEventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string codigo = txtCodigo.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(codigo))
            {
                Aviso("El nombre y el código del set son obligatorios.");
                return;
            };
            

            Set set = new Set { Nombre = nombre, Codigo = codigo };

            try
            {
                if (lbSets.SelectedItem is Set seleccionado)
                {
                    set.Id = seleccionado.Id;
                    SetDb.Actualizar(set);
                    MessageBox.Show($"Se ha actualizado el set {set.Nombre}.", "Correcto",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    SetDb.Insertar(set);
                    MessageBox.Show($"Se ha añadido el set {set.Nombre}.", "Correcto",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }

                CargarSets();
                Limpiar();
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show($"No se pudo guardar el set: {ex.Message}",
                    "Error de base de datos", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Eliminar_Click(object sender, RoutedEventArgs e)
        {
            if (lbSets.SelectedItem is not Set seleccionado)
            {
                Aviso("Selecciona un set para eliminar.");
                return;
            }

            MessageBoxResult confirmacion = MessageBox.Show(
                $"Se eliminará el set {seleccionado.Nombre} y todas sus cartas. ¿Continuar?",
                "Confirmar eliminación", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (confirmacion != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                SetDb.Eliminar(seleccionado.Id);
                CargarSets();
                Limpiar();
                MessageBox.Show($"Se ha eliminado el set {seleccionado.Nombre}.", "Correcto",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show($"No se pudo eliminar el set: {ex.Message}",
                    "Error de base de datos", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Limpiar_Click(object sender, RoutedEventArgs e)
        {
            Limpiar();
        }

        private void Limpiar()
        {
            txtNombre.Clear();
            txtCodigo.Clear();
            lbSets.SelectedItem = null;
            btnEliminar.IsEnabled = false;
        }

        private static void Aviso(string mensaje)
        {
            MessageBox.Show(mensaje, "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void txtCodigo_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}