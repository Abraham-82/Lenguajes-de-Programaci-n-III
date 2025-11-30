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
    public partial class Form0 : Form
    {
        public Form0()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Validar si la constraseña es correcta

            if (txt0Contra.Text == "Coppel01*")
            {
                //Limpia el textbox de la contraseña
                txt0Contra.Clear();
                
                //Oculta este formulario
                this.Hide(); //Oculta el formulario1

                //Mandar a llamar el fomulario1
                Form1 ventana = new Form1();
                ventana.ShowDialog();
 

            }
            else
            {
                MessageBox.Show("La contraseña es incorrecta, favor revisar");
                txt0Contra.Clear();
            }

            

        }
    }
}
