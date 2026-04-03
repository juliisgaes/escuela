using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio_3
{
    public partial class IngresarAlumno : Form
    {
        public IngresarAlumno()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Genero genero = (Genero) cbxGenero.SelectedIndex;
            // Carrera carrera = (Carrera) cbxCarrera.SelectedIndex;

            if (txtNombre.Text != string.Empty && txtApellidos.Text != string.Empty && txtNoControl.Text != string.Empty && txtPromedio.Text != string.Empty && cbxCarrera.SelectedItem != null && cbxGenero.SelectedItem != null && nudSemestre.Value > 0)
            {
                Alumno nuevoAlumno = new Alumno(txtNombre.Text, txtApellidos.Text, txtNoControl.Text, (Carrera) cbxCarrera.SelectedIndex, (Genero) cbxGenero.SelectedIndex, (int) nudSemestre.Value);
                MessageBox.Show("Se ha registrado un alumno con los siguientes datos:\n" + "Nombre: " + nuevoAlumno.Nombre + "\nApellidos: " + nuevoAlumno.Apellidos + "\nGenero: " + nuevoAlumno.Genero + "\nNúmero de control: " + nuevoAlumno.NoControl + "\nCarrera: " + nuevoAlumno.Carrera + "\nSemestre: " + nuevoAlumno.Semestre);
            }
            else
            {
                MessageBox.Show("Por favor, proporciona los datos mínimos");
            }
        }

        private void IngresarAlumno_Load(object sender, EventArgs e)
        {
            // cbxGenero.DataSource = Enum.GetValues(typeof(Genero));
            // cbxCarrera.DataSource = Enum.GetValues(typeof(Carrera));
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
