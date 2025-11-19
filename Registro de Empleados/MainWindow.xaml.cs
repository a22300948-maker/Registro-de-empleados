using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Registro_de_empleados
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>


    public partial class MainWindow : Window
    {
        public class Empleado
        {
            public string Nombre { get; set; }
            public string Puesto { get; set; }
            public string Departamento { get; set; }
        }
        List<Empleado> listaEmpleados = new List<Empleado>();


        public MainWindow()
        {
            InitializeComponent();
            DatosEmpleados.ItemsSource = listaEmpleados;

        }
    
        private void btnAgregar_click(object sender, RoutedEventArgs e)
        {
            string nombre = txtNombre.Text;
            string puesto = txtPuesto.Text;
            string departamento = txtDepartamento.Text;
            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(puesto) ||
                string.IsNullOrWhiteSpace(departamento))
            {
                MessageBox.Show("Debes llenar todos los campos.");
                return;
            }
            MessageBox.Show($"Empleado:\nNombre: {nombre}\nPuesto: {puesto}\nDepartamento: {departamento}");
            Empleado nuevoEmpleado = new Empleado
            {
                Nombre = nombre,
                Puesto = puesto,
                Departamento = departamento
            };
            listaEmpleados.Add(nuevoEmpleado);
            DatosEmpleados.Items.Refresh(); 

            txtNombre.Clear();
            txtPuesto.Clear();
            txtDepartamento.Clear();

        }
        private void btnLimpiar_click(object sender, RoutedEventArgs e)
        {
            txtNombre.Clear();
            txtPuesto.Clear();
            txtDepartamento.Clear();

        }
        private void btnEliminar_click(object sender, RoutedEventArgs e)
        {
            int index = DatosEmpleados.SelectedIndex;
            if (DatosEmpleados.SelectedIndex == null)
            {
                MessageBox.Show("Seleccione un registro valido");
            }
            else
            {
                listaEmpleados.RemoveAt(index);
            }
            MessageBox.Show("Campos limpiados.");
            DatosEmpleados.Items.Refresh();
        }
        private void btnRegresar_click(object sender, RoutedEventArgs e)
        {
            if (DatosEmpleados.SelectedIndex > 0)
            {
                DatosEmpleados.SelectedIndex--;
            }
        }
        private void btnAdelantar_click(object sender, RoutedEventArgs e)
        {
            if (DatosEmpleados.SelectedIndex < listaEmpleados.Count - 1)
            {
                DatosEmpleados.SelectedIndex++;
            }
        }

    }
}