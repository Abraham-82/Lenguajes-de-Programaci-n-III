


namespace Actividad3_CRUD
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //Quitar la barra de los botones Minimizar, restaurar y cerrar
            this.ControlBox = false;

        }

        private void bienvenidaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Cerrar el menu
            Application.Exit();


        }

        private void bienToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Mandar a llamar el Form2Bienvenida
            Form2Bienvenida ventana = new Form2Bienvenida();
            ventana.ShowDialog();

        }

        private void productosToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void registroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Mandar a llamar el Form4Registro
            Form4Registro ventana = new Form4Registro();
            ventana.ShowDialog();

        }

        private void comprasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Mandar a llamar el Form5Compras
            Form5Compras ventana = new Form5Compras();
            ventana.ShowDialog();

        }

        private void damasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Mandar a llamar el Form3Productos
            Form3ProductosDamas ventana = new Form3ProductosDamas();
            ventana.ShowDialog();

        }

        private void caballerosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Mandar a llamar el Form2ProductosCaballeros
            Form2ProductosCaballeros ventana = new Form2ProductosCaballeros();
            ventana.ShowDialog();

        }
    }
}
