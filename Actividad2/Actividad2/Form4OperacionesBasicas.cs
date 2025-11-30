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
    public partial class Form4OperacionesBasicas : Form
    {
        public Form4OperacionesBasicas()
        {
            InitializeComponent();
        }

        private void btn4Regresar_Click(object sender, EventArgs e)
        {
            //Cerrar este formulario
            this.Close();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Limpiar las cantidades

            txt4Cantidad1.Clear();
            txt4Cantidad2.Clear();
            txt4Resultado.Clear();

        }

        private void Form4OperacionesBasicas_Load(object sender, EventArgs e)
        {
            //Quitar la barra de los botones Minimizar, restaurar y cerrar
            this.ControlBox = false;

        }

        private void button5_Click(object sender, EventArgs e)
        {
            //Tomar las dos cantidades y realizar una suma
            double valor1 = double.Parse(txt4Cantidad1.Text);
            double valor2 = double.Parse(txt4Cantidad2.Text);

            double resultado = valor1 + valor2;

            txt4Resultado.Text = resultado.ToString();
        
        
        
        
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //Tomar las dos cantidades y realizar una resta
            double valor1 = double.Parse(txt4Cantidad1.Text);
            double valor2 = double.Parse(txt4Cantidad2.Text);

            double resultado = valor1 - valor2;

            txt4Resultado.Text = resultado.ToString();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            //Tomar las dos cantidades y realizar una multiplicación
            double valor1 = double.Parse(txt4Cantidad1.Text);
            double valor2 = double.Parse(txt4Cantidad2.Text);

            double resultado = valor1 * valor2;

            txt4Resultado.Text = resultado.ToString();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Tomar las dos cantidades y realizar una suma
            double valor1 = double.Parse(txt4Cantidad1.Text);
            double valor2 = double.Parse(txt4Cantidad2.Text);

            double resultado = valor1 / valor2;

            txt4Resultado.Text = resultado.ToString();

        }
    }
}
