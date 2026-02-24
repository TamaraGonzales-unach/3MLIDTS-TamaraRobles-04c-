using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO; //Libreria para lectura de archivos de TXT
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Text.RegularExpressions; //Libreria para evaluaciones de estructuras de texto
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace _3MLIDTS_TamaraRobles_04c_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            //Declaracion de los manejadores de eventos
            txtEdad.TextChanged += ValidarEdad;
            txtApellidos.TextChanged += ValidarApellidos;
            txtNombre.TextChanged += ValidarNombre;
            txtEstatura.TextChanged += ValidarEstatura;
            txtTelefono.Leave += ValidarTelefono;
        }

        private void ValidarNombre(object sender, EventArgs e)
        {
            TextBox cajaNombre = (TextBox)sender;
            if (!EsTextoValido(cajaNombre.Text))
            {
                MessageBox.Show("Ingrese valores correctos para el Nombre",
                                "Error Nombre", MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                cajaNombre.Clear();
            }
        }

        private void ValidarApellidos(object sender, EventArgs e)
        {
            TextBox cajaApellidos = (TextBox)sender;
            if (!EsTextoValido(cajaApellidos.Text))
            {
                MessageBox.Show("Ingrese valores correctos para el apellido",
                                "Error Apellido", MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                cajaApellidos.Clear();
            }
        }

        private bool EsTextoValido(string valor)
        {
            return Regex.IsMatch(valor, @"^[a-zA-Z\s]+$");
        }

        private void ValidarEdad(object sender, EventArgs e)
        {
            TextBox textboxEdad = (TextBox)sender;
            if (!EsEnteroValido(textboxEdad.Text))
            {
                MessageBox.Show("Ingrese valores correctos para la edad",
                                "Error edad", MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                textboxEdad.Clear();
            }
        }

        private bool EsEnteroValido(String valor)
        {
            int resultado;
            return int.TryParse(valor, out resultado);
        }

        private void ValidarEstatura(object sender, EventArgs e)
        {
            TextBox textBoxEstatura = (TextBox)sender;
            if (!EsFlotanteValido(textBoxEstatura.Text))
            {
                MessageBox.Show("Ingrese valores correctos para la estatura",
                                "Error Estatura", MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                textBoxEstatura.Clear();
            }
        }

        private bool EsFlotanteValido(String valor)
        {
            float resultado;
            return float.TryParse(valor, out resultado);
        }

        private void ValidarTelefono(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            string input = textBox.Text;
            if (input.Length > 10)
            {
                if (!EsEnteroValidoDe10Digitos(input))
                {
                    textBox.BackColor = Color.Red;
                }
            }
            else if (!EsEnteroValidoDe10Digitos(input))
            {
                textBox.BackColor = Color.Yellow;
            }
            else
            {
                textBox.BackColor = Color.SeaGreen;
            }
        }

        private bool EsEnteroValidoDe10Digitos(string valor)
        {
            long resultado;
            return long.TryParse(valor, out resultado) && valor.Length == 10;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            string apellidos = txtApellidos.Text;
            string edad = txtEdad.Text;
            string estatura = txtEstatura.Text;
            string telefono = txtTelefono.Text;
            string genero = "";

            if (rbMasculino.Checked)
            {
                genero = "Masculino";
            }
            else if (rbFemenino.Checked)
            {
                genero = "Femenino";
            }

            string datos = $"Nombres: {nombre}\r\n" +
                           $"Apellidos: {apellidos}\r\n" +
                           $"Edad: {edad}\r\nEstatura: {estatura}\r\n" +
                           $"Telefono: {telefono} \r\n" +
                           $"Genero: {genero}";

            string rutaArchivo = "C:/Users/ygbal/Documents/3M_DAtos_20261102.txt";
            bool archivoExiste = File.Exists(rutaArchivo);

            using (StreamWriter escritor = new StreamWriter(rutaArchivo, true))
            {
                if (archivoExiste)
                {
                    escritor.WriteLine();
                }
                escritor.WriteLine(datos);
            }

            MessageBox.Show("Datos Guardados Correctamente: \r\n" + datos,
                            "Información - Actividad 04 Vr. 0002",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            txtApellidos.Clear();
            txtNombre.Clear();
            txtEstatura.Clear();
            txtEdad.Clear();
            txtTelefono.Clear();
            rbFemenino.Checked = false;
            rbMasculino.Checked = false;
        }
    }
}