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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void saludoToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //Mandar a llamar el fomulario2Saludo
            Form2Saludo ventana = new Form2Saludo();
            ventana.ShowDialog();

        }

        private void datosPersonalesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //Mandar a llamar el Form3DatosPersonales
            Form3DatosPersonales ventana = new Form3DatosPersonales();
            ventana.ShowDialog();

        }

        private void operacionesBásicasToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //Mandar a llamar el Form4OperacionesBasicas
            Form4OperacionesBasicas ventana = new Form4OperacionesBasicas();
            ventana.ShowDialog();
        }

        private void salirToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //Salir de la aplicacion
            Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //Quitar la barra de los botones Minimizar, restaurar y cerrar
            this.ControlBox = false;
            
        }
    }
}
