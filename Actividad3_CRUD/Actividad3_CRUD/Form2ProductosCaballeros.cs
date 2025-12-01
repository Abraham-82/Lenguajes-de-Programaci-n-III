using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Actividad3_CRUD
{
    public partial class Form2ProductosCaballeros : Form
    {
        public Form2ProductosCaballeros()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Cerrar este formulario
            this.Close();

        }

        private void Form2ProductosCaballeros_Load(object sender, EventArgs e)
        {
            //Quitar la barra de los botones Minimizar, restaurar y cerrar
            this.ControlBox = false;

        }
    }
}
