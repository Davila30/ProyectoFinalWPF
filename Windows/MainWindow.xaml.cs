using System.Data.SQLite;
using System.Windows;

namespace ProyectoFinalUD2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            try
            {
                Db.Inicializar();
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show($"No se pudo inicializar la base de datos: {ex.Message}",
                    "Error de base de datos", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AbrirGestionSets_Click(object sender, RoutedEventArgs e)
        {
            GestionSets ventana = new GestionSets { Owner = this };
            ventana.ShowDialog();
        }

        private void AbrirGestionCartas_Click(object sender, RoutedEventArgs e)
        {
            GestionCartas ventana = new GestionCartas { Owner = this };
            ventana.ShowDialog();
        }
    }
}