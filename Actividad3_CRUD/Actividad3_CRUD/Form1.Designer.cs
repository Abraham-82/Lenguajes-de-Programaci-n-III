namespace Actividad3_CRUD
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            menuStrip1 = new MenuStrip();
            bienvenidaToolStripMenuItem = new ToolStripMenuItem();
            bienToolStripMenuItem = new ToolStripMenuItem();
            productosToolStripMenuItem = new ToolStripMenuItem();
            damasToolStripMenuItem = new ToolStripMenuItem();
            caballerosToolStripMenuItem = new ToolStripMenuItem();
            registroToolStripMenuItem = new ToolStripMenuItem();
            comprasToolStripMenuItem = new ToolStripMenuItem();
            salirToolStripMenuItem = new ToolStripMenuItem();
            pictureBox1 = new PictureBox();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { bienvenidaToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(244, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // bienvenidaToolStripMenuItem
            // 
            bienvenidaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { bienToolStripMenuItem, productosToolStripMenuItem, registroToolStripMenuItem, comprasToolStripMenuItem, salirToolStripMenuItem });
            bienvenidaToolStripMenuItem.Name = "bienvenidaToolStripMenuItem";
            bienvenidaToolStripMenuItem.Size = new Size(50, 20);
            bienvenidaToolStripMenuItem.Text = "Menu";
            bienvenidaToolStripMenuItem.Click += bienvenidaToolStripMenuItem_Click;
            // 
            // bienToolStripMenuItem
            // 
            bienToolStripMenuItem.Name = "bienToolStripMenuItem";
            bienToolStripMenuItem.Size = new Size(132, 22);
            bienToolStripMenuItem.Text = "Bienvenida";
            bienToolStripMenuItem.Click += bienToolStripMenuItem_Click;
            // 
            // productosToolStripMenuItem
            // 
            productosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { damasToolStripMenuItem, caballerosToolStripMenuItem });
            productosToolStripMenuItem.Name = "productosToolStripMenuItem";
            productosToolStripMenuItem.Size = new Size(132, 22);
            productosToolStripMenuItem.Text = "Productos";
            productosToolStripMenuItem.Click += productosToolStripMenuItem_Click;
            // 
            // damasToolStripMenuItem
            // 
            damasToolStripMenuItem.Name = "damasToolStripMenuItem";
            damasToolStripMenuItem.Size = new Size(129, 22);
            damasToolStripMenuItem.Text = "Damas";
            damasToolStripMenuItem.Click += damasToolStripMenuItem_Click;
            // 
            // caballerosToolStripMenuItem
            // 
            caballerosToolStripMenuItem.Name = "caballerosToolStripMenuItem";
            caballerosToolStripMenuItem.Size = new Size(129, 22);
            caballerosToolStripMenuItem.Text = "Caballeros";
            caballerosToolStripMenuItem.Click += caballerosToolStripMenuItem_Click;
            // 
            // registroToolStripMenuItem
            // 
            registroToolStripMenuItem.Name = "registroToolStripMenuItem";
            registroToolStripMenuItem.Size = new Size(132, 22);
            registroToolStripMenuItem.Text = "Registro";
            registroToolStripMenuItem.Click += registroToolStripMenuItem_Click;
            // 
            // comprasToolStripMenuItem
            // 
            comprasToolStripMenuItem.Name = "comprasToolStripMenuItem";
            comprasToolStripMenuItem.Size = new Size(132, 22);
            comprasToolStripMenuItem.Text = "Compras";
            comprasToolStripMenuItem.Click += comprasToolStripMenuItem_Click;
            // 
            // salirToolStripMenuItem
            // 
            salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            salirToolStripMenuItem.Size = new Size(132, 22);
            salirToolStripMenuItem.Text = "Salir";
            salirToolStripMenuItem.Click += salirToolStripMenuItem_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(39, 61);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(172, 162);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(244, 260);
            Controls.Add(pictureBox1);
            Controls.Add(menuStrip1);
            Cursor = Cursors.Hand;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Zapateria UMI";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem bienvenidaToolStripMenuItem;
        private ToolStripMenuItem bienToolStripMenuItem;
        private ToolStripMenuItem productosToolStripMenuItem;
        private ToolStripMenuItem registroToolStripMenuItem;
        private ToolStripMenuItem comprasToolStripMenuItem;
        private ToolStripMenuItem salirToolStripMenuItem;
        private PictureBox pictureBox1;
        private ToolStripMenuItem damasToolStripMenuItem;
        private ToolStripMenuItem caballerosToolStripMenuItem;
    }
}
