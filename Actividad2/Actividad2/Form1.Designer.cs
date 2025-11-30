namespace Actividad2
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.saludoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saludoToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.datosPersonalesToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.operacionesBásicasToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.salirToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.saludoToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(389, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // saludoToolStripMenuItem
            // 
            this.saludoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.saludoToolStripMenuItem1,
            this.datosPersonalesToolStripMenuItem1,
            this.operacionesBásicasToolStripMenuItem1,
            this.salirToolStripMenuItem1});
            this.saludoToolStripMenuItem.Name = "saludoToolStripMenuItem";
            this.saludoToolStripMenuItem.Size = new System.Drawing.Size(69, 20);
            this.saludoToolStripMenuItem.Text = "Opciones";
            // 
            // saludoToolStripMenuItem1
            // 
            this.saludoToolStripMenuItem1.Name = "saludoToolStripMenuItem1";
            this.saludoToolStripMenuItem1.Size = new System.Drawing.Size(181, 22);
            this.saludoToolStripMenuItem1.Text = "Saludo";
            this.saludoToolStripMenuItem1.Click += new System.EventHandler(this.saludoToolStripMenuItem1_Click);
            // 
            // datosPersonalesToolStripMenuItem1
            // 
            this.datosPersonalesToolStripMenuItem1.Name = "datosPersonalesToolStripMenuItem1";
            this.datosPersonalesToolStripMenuItem1.Size = new System.Drawing.Size(181, 22);
            this.datosPersonalesToolStripMenuItem1.Text = "Datos Personales";
            this.datosPersonalesToolStripMenuItem1.Click += new System.EventHandler(this.datosPersonalesToolStripMenuItem1_Click);
            // 
            // operacionesBásicasToolStripMenuItem1
            // 
            this.operacionesBásicasToolStripMenuItem1.Name = "operacionesBásicasToolStripMenuItem1";
            this.operacionesBásicasToolStripMenuItem1.Size = new System.Drawing.Size(181, 22);
            this.operacionesBásicasToolStripMenuItem1.Text = "Operaciones Básicas";
            this.operacionesBásicasToolStripMenuItem1.Click += new System.EventHandler(this.operacionesBásicasToolStripMenuItem1_Click);
            // 
            // salirToolStripMenuItem1
            // 
            this.salirToolStripMenuItem1.Name = "salirToolStripMenuItem1";
            this.salirToolStripMenuItem1.Size = new System.Drawing.Size(181, 22);
            this.salirToolStripMenuItem1.Text = "Salir";
            this.salirToolStripMenuItem1.Click += new System.EventHandler(this.salirToolStripMenuItem1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ClientSize = new System.Drawing.Size(389, 121);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Menú";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem saludoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saludoToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem datosPersonalesToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem operacionesBásicasToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem salirToolStripMenuItem1;
    }
}

