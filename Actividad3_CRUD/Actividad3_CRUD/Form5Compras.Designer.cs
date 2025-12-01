namespace Actividad3_CRUD
{
    partial class Form5Compras
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form5Compras));
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            textBox10 = new TextBox();
            textBox11 = new TextBox();
            textBox12 = new TextBox();
            textBox13 = new TextBox();
            textBox14 = new TextBox();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            groupBox3 = new GroupBox();
            groupBox4 = new GroupBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(12, 229);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 0;
            button1.Text = "Regresar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Firebrick;
            button2.ForeColor = SystemColors.ControlLightLight;
            button2.Location = new Point(500, 109);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 60;
            button2.Text = "Eliminar";
            button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.BackColor = Color.Yellow;
            button3.Location = new Point(500, 81);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 59;
            button3.Text = "Modificar";
            button3.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            button4.BackColor = Color.CadetBlue;
            button4.Location = new Point(500, 53);
            button4.Name = "button4";
            button4.Size = new Size(75, 23);
            button4.TabIndex = 58;
            button4.Text = "Agregar";
            button4.UseVisualStyleBackColor = false;
            // 
            // button5
            // 
            button5.Location = new Point(501, 25);
            button5.Name = "button5";
            button5.Size = new Size(75, 23);
            button5.TabIndex = 57;
            button5.Text = "Buscar";
            button5.UseVisualStyleBackColor = true;
            // 
            // textBox10
            // 
            textBox10.Location = new Point(170, 126);
            textBox10.Name = "textBox10";
            textBox10.Size = new Size(277, 23);
            textBox10.TabIndex = 53;
            // 
            // textBox11
            // 
            textBox11.Location = new Point(169, 102);
            textBox11.Name = "textBox11";
            textBox11.Size = new Size(277, 23);
            textBox11.TabIndex = 52;
            // 
            // textBox12
            // 
            textBox12.Location = new Point(169, 78);
            textBox12.Name = "textBox12";
            textBox12.Size = new Size(277, 23);
            textBox12.TabIndex = 51;
            // 
            // textBox13
            // 
            textBox13.Location = new Point(169, 53);
            textBox13.Name = "textBox13";
            textBox13.Size = new Size(277, 23);
            textBox13.TabIndex = 50;
            // 
            // textBox14
            // 
            textBox14.Location = new Point(168, 27);
            textBox14.Name = "textBox14";
            textBox14.Size = new Size(277, 23);
            textBox14.TabIndex = 49;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(22, 129);
            label10.Name = "label10";
            label10.Size = new Size(118, 15);
            label10.TabIndex = 46;
            label10.Text = "Número de articulos:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(21, 105);
            label11.Name = "label11";
            label11.Size = new Size(92, 15);
            label11.TabIndex = 45;
            label11.Text = "Monto Compra:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(21, 81);
            label12.Name = "label12";
            label12.Size = new Size(67, 15);
            label12.TabIndex = 44;
            label12.Text = "DNICliente:";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(21, 56);
            label13.Name = "label13";
            label13.Size = new Size(41, 15);
            label13.TabIndex = 43;
            label13.Text = "Fecha:";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(22, 30);
            label14.Name = "label14";
            label14.Size = new Size(57, 15);
            label14.TabIndex = 42;
            label14.Text = "IDFactura";
            label14.Click += label14_Click;
            // 
            // groupBox3
            // 
            groupBox3.Location = new Point(2, 4);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(465, 215);
            groupBox3.TabIndex = 56;
            groupBox3.TabStop = false;
            groupBox3.Text = "Datos Compra";
            // 
            // groupBox4
            // 
            groupBox4.Location = new Point(485, 4);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(109, 215);
            groupBox4.TabIndex = 61;
            groupBox4.TabStop = false;
            groupBox4.Text = "Acciones";
            // 
            // Form5Compras
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(605, 260);
            Controls.Add(button2);
            Controls.Add(button3);
            Controls.Add(button4);
            Controls.Add(button5);
            Controls.Add(textBox10);
            Controls.Add(textBox11);
            Controls.Add(textBox12);
            Controls.Add(textBox13);
            Controls.Add(textBox14);
            Controls.Add(label10);
            Controls.Add(label11);
            Controls.Add(label12);
            Controls.Add(label13);
            Controls.Add(label14);
            Controls.Add(groupBox3);
            Controls.Add(groupBox4);
            Controls.Add(button1);
            Cursor = Cursors.Hand;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form5Compras";
            Text = "Compras";
            Load += Form5Compras_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private TextBox textBox10;
        private TextBox textBox11;
        private TextBox textBox12;
        private TextBox textBox13;
        private TextBox textBox14;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label14;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
    }
}