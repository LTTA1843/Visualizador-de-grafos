
using System.Collections.Generic;
using System.Drawing;

namespace Parcial3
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.buttonNodo = new System.Windows.Forms.Button();
            this.textBoxNodo = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBoxY = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxX = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.Nodo2 = new System.Windows.Forms.ComboBox();
            this.Nodo1 = new System.Windows.Forms.ComboBox();
            this.textBoxCosto = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.buttonArista = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.NodoFinal = new System.Windows.Forms.ComboBox();
            this.NodoInicial = new System.Windows.Forms.ComboBox();
            this.Algoritmo = new System.Windows.Forms.ComboBox();
            this.textBoxResultado = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.buttonEjecutar = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.buttonNodo);
            this.groupBox1.Controls.Add(this.textBoxNodo);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.textBoxY);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.textBoxX);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(382, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(270, 169);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Agregar Nodo";
            // 
            // buttonNodo
            // 
            this.buttonNodo.Location = new System.Drawing.Point(104, 131);
            this.buttonNodo.Name = "buttonNodo";
            this.buttonNodo.Size = new System.Drawing.Size(94, 29);
            this.buttonNodo.TabIndex = 3;
            this.buttonNodo.Text = "Agregar";
            this.buttonNodo.UseVisualStyleBackColor = true;
            this.buttonNodo.Click += new System.EventHandler(this.buttonNodo_Click);
            // 
            // textBoxNodo
            // 
            this.textBoxNodo.BackColor = System.Drawing.Color.White;
            this.textBoxNodo.Enabled = false;
            this.textBoxNodo.Location = new System.Drawing.Point(108, 98);
            this.textBoxNodo.Name = "textBoxNodo";
            this.textBoxNodo.Size = new System.Drawing.Size(125, 27);
            this.textBoxNodo.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label3.Location = new System.Drawing.Point(34, 99);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 23);
            this.label3.TabIndex = 4;
            this.label3.Text = "Nodo";
            // 
            // textBoxY
            // 
            this.textBoxY.Location = new System.Drawing.Point(108, 65);
            this.textBoxY.Name = "textBoxY";
            this.textBoxY.Size = new System.Drawing.Size(125, 27);
            this.textBoxY.TabIndex = 3;
            this.textBoxY.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxY_KeyPress);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label2.Location = new System.Drawing.Point(34, 66);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 23);
            this.label2.TabIndex = 2;
            this.label2.Text = "Y = ";
            // 
            // textBoxX
            // 
            this.textBoxX.Location = new System.Drawing.Point(108, 32);
            this.textBoxX.Name = "textBoxX";
            this.textBoxX.Size = new System.Drawing.Size(125, 27);
            this.textBoxX.TabIndex = 1;
            this.textBoxX.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxX_KeyPress);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(34, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "X = ";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.White;
            this.pictureBox1.Location = new System.Drawing.Point(12, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(350, 350);
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBox1_Paint);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.Nodo2);
            this.groupBox2.Controls.Add(this.Nodo1);
            this.groupBox2.Controls.Add(this.textBoxCosto);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.buttonArista);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Location = new System.Drawing.Point(382, 193);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(270, 169);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Agregar Arista";
            // 
            // Nodo2
            // 
            this.Nodo2.FormattingEnabled = true;
            this.Nodo2.Location = new System.Drawing.Point(108, 58);
            this.Nodo2.Name = "Nodo2";
            this.Nodo2.Size = new System.Drawing.Size(125, 28);
            this.Nodo2.TabIndex = 10;
            // 
            // Nodo1
            // 
            this.Nodo1.FormattingEnabled = true;
            this.Nodo1.Location = new System.Drawing.Point(108, 25);
            this.Nodo1.Name = "Nodo1";
            this.Nodo1.Size = new System.Drawing.Size(125, 28);
            this.Nodo1.TabIndex = 9;
            // 
            // textBoxCosto
            // 
            this.textBoxCosto.Location = new System.Drawing.Point(108, 91);
            this.textBoxCosto.Name = "textBoxCosto";
            this.textBoxCosto.Size = new System.Drawing.Size(125, 27);
            this.textBoxCosto.TabIndex = 8;
            this.textBoxCosto.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxCosto_KeyPress);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label6.Location = new System.Drawing.Point(34, 92);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(54, 23);
            this.label6.TabIndex = 7;
            this.label6.Text = "Costo";
            // 
            // buttonArista
            // 
            this.buttonArista.Location = new System.Drawing.Point(104, 133);
            this.buttonArista.Name = "buttonArista";
            this.buttonArista.Size = new System.Drawing.Size(94, 29);
            this.buttonArista.TabIndex = 6;
            this.buttonArista.Text = "Agregar";
            this.buttonArista.UseVisualStyleBackColor = true;
            this.buttonArista.Click += new System.EventHandler(this.buttonArista_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label5.Location = new System.Drawing.Point(34, 59);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 23);
            this.label5.TabIndex = 2;
            this.label5.Text = "Nodo 2";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label4.Location = new System.Drawing.Point(34, 26);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 23);
            this.label4.TabIndex = 0;
            this.label4.Text = "Nodo 1";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.NodoFinal);
            this.groupBox3.Controls.Add(this.NodoInicial);
            this.groupBox3.Controls.Add(this.Algoritmo);
            this.groupBox3.Controls.Add(this.textBoxResultado);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Controls.Add(this.buttonEjecutar);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Location = new System.Drawing.Point(12, 368);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(640, 101);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Algoritmos";
            // 
            // NodoFinal
            // 
            this.NodoFinal.FormattingEnabled = true;
            this.NodoFinal.Location = new System.Drawing.Point(287, 58);
            this.NodoFinal.Name = "NodoFinal";
            this.NodoFinal.Size = new System.Drawing.Size(125, 28);
            this.NodoFinal.TabIndex = 11;
            this.NodoFinal.SelectedIndexChanged += new System.EventHandler(this.NodoFinal_SelectedIndexChanged);
            // 
            // NodoInicial
            // 
            this.NodoInicial.FormattingEnabled = true;
            this.NodoInicial.Location = new System.Drawing.Point(287, 23);
            this.NodoInicial.Name = "NodoInicial";
            this.NodoInicial.Size = new System.Drawing.Size(125, 28);
            this.NodoInicial.TabIndex = 10;
            this.NodoInicial.SelectedIndexChanged += new System.EventHandler(this.NodoInicial_SelectedIndexChanged);
            // 
            // Algoritmo
            // 
            this.Algoritmo.FormattingEnabled = true;
            this.Algoritmo.Items.AddRange(new object[] {
            "Busqueda en profundidad",
            "Dijkstra",
            "Kruskal",
            "Floyd"});
            this.Algoritmo.Location = new System.Drawing.Point(31, 40);
            this.Algoritmo.Name = "Algoritmo";
            this.Algoritmo.Size = new System.Drawing.Size(143, 28);
            this.Algoritmo.TabIndex = 9;
            this.Algoritmo.SelectedIndexChanged += new System.EventHandler(this.Algoritmo_SelectedIndexChanged);
            // 
            // textBoxResultado
            // 
            this.textBoxResultado.BackColor = System.Drawing.Color.White;
            this.textBoxResultado.Location = new System.Drawing.Point(478, 23);
            this.textBoxResultado.Name = "textBoxResultado";
            this.textBoxResultado.ReadOnly = true;
            this.textBoxResultado.Size = new System.Drawing.Size(125, 27);
            this.textBoxResultado.TabIndex = 8;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label9.Location = new System.Drawing.Point(418, 24);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(54, 23);
            this.label9.TabIndex = 7;
            this.label9.Text = "Costo";
            // 
            // buttonEjecutar
            // 
            this.buttonEjecutar.Location = new System.Drawing.Point(474, 57);
            this.buttonEjecutar.Name = "buttonEjecutar";
            this.buttonEjecutar.Size = new System.Drawing.Size(94, 29);
            this.buttonEjecutar.TabIndex = 6;
            this.buttonEjecutar.Text = "Ejecutar";
            this.buttonEjecutar.UseVisualStyleBackColor = true;
            this.buttonEjecutar.Click += new System.EventHandler(this.buttonEjecutar_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label8.Location = new System.Drawing.Point(180, 59);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(90, 23);
            this.label8.TabIndex = 1;
            this.label8.Text = "Nodo final";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label7.Location = new System.Drawing.Point(180, 24);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(101, 23);
            this.label7.TabIndex = 0;
            this.label7.Text = "Nodo inicial";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(664, 480);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Name = "Form1";
            this.Text = "Parcial 3";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox textBoxX;
        private System.Windows.Forms.TextBox textBoxY;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxNodo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button buttonNodo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button buttonArista;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBoxCosto;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button buttonEjecutar;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox textBoxResultado;
        private System.Windows.Forms.ComboBox Algoritmo;
        private System.Windows.Forms.ComboBox NodoFinal;
        private System.Windows.Forms.ComboBox NodoInicial;
        private System.Windows.Forms.ComboBox Nodo2;
        private System.Windows.Forms.ComboBox Nodo1;

        private void DrawGraph(List<Nodo> nodos, List<Arista> aristas)
        {
            Bitmap bpm = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            Graphics g = Graphics.FromImage(bpm);
            Pen pen = new Pen(Color.Black, 3);

            DrawPlane(bpm);

            foreach (Arista a in aristas)
            {
                int startX, startY, endX, endY;
                startX = 175 + (a.Start.X * 25);
                startY = 175 - (a.Start.Y * 25);
                endX = 175 + (a.End.X * 25);
                endY = 175 - (a.End.Y * 25);
                Point start = new Point(startX, startY);
                Point end = new Point(endX, endY);
                pen.Color = a.Color;
                pen.Width = a.Width;
                g.DrawLine(pen, start, end);
                Point mid = new Point((startX+endX)/2, (startY+endY)/2);
                g.DrawString(a.Costo+"", Font, Brushes.Black,mid);
            }
            pen = new Pen(Color.Black, 3);
            foreach(Nodo n in nodos)
            {
                Point l = n.Location;
                l.X = 175 + (l.X*25)-10;
                l.Y = 175 - (l.Y*25)-10;
                Rectangle r = new Rectangle(l, new Size(20, 20));
                g.DrawEllipse(pen, r);
                g.FillEllipse(Brushes.LightBlue, r);
                g.DrawString(n.Index + "", Font, Brushes.Black, r, new StringFormat() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center});
            }
            
            pictureBox1.Image = bpm;
        }

        private void DrawPlane(Bitmap bpm)
        {
            Graphics g = Graphics.FromImage(bpm);
            int centroX = pictureBox1.Width / 2, centroY = pictureBox1.Height / 2;
            Pen linea = new Pen(Color.LightGray, 1);
            g.TranslateTransform(centroX, centroY);
            g.ScaleTransform(1, -1);
            for (int i = -centroX; i < centroX; i += 25)
            {
                g.DrawLine(linea, centroY * -1, i, centroY * 2, i);
                g.DrawLine(linea, i, centroX * -1, i, centroX * 2);
            }
            linea.Color = Color.Black;
            linea.Width = 2;
            g.DrawLine(linea, centroX * -1, 0, centroX * 2, 0);
            g.DrawLine(linea, 0, centroY, 0, centroY * -1);
            pictureBox1.Image = bpm;
        }
    }
}

