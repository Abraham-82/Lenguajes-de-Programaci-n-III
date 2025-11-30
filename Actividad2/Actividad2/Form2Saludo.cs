using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Actividad2
{
    public partial class Form2Saludo : Form
    {
        public Form2Saludo()
        {
            InitializeComponent();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            //Cerrar este formulario
            this.Close();

        }

        private void btnSaludar_Click(object sender, EventArgs e)
        {
            //Tomar el nombre integrado en el txt2Saludo

            //Declarar variables
            string nombre;

            //Tomar el nombre y colocarlo en la variable nombre
            nombre=txt2Saludo.Text;

            MessageBox.Show("Hola " + nombre + ", Que tal va tu día?");


        }

        private void Form2Saludo_Load(object sender, EventArgs e)
        {
            //Quitar la barra de los botones Minimizar, restaurar y cerrar
            this.ControlBox = false;

        }
    }
}
