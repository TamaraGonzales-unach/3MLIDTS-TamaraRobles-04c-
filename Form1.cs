using System;
using System.IO;
using System.Windows.Forms;

namespace _3MLIDTS_TamaraRobles_04c_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtApellidos.Clear();
            txtEdad.Clear();
            txtEstatura.Clear();
            txtTelefono.Clear();

            rbMasculino.Checked = false;
            rbFemenino.Checked = false;
            rbNoDefinido.Checked = false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string genero = "No definido";

            if (rbMasculino.Checked)
                genero = "Masculino";
            else if (rbFemenino.Checked)
                genero = "Femenino";
            else if (rbNoDefinido.Checked)
                genero = "No definido";

            string datos =
                "Nombre: " + txtNombre.Text + Environment.NewLine +
                "Apellidos: " + txtApellidos.Text + Environment.NewLine +
                "Edad: " + txtEdad.Text + Environment.NewLine +
                "Telefono: " + txtTelefono.Text + Environment.NewLine +
                "Estatura: " + txtEstatura.Text + Environment.NewLine +
                "Genero: " + genero;

            File.AppendAllText("Datos3N_13Feb26.txt", datos + Environment.NewLine + Environment.NewLine);

            MessageBox.Show("Datos guardados correctamente\n\n" + datos,
                            "Información",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
        }
    }
}