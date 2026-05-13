using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Parcial3
{
    public partial class Form1 : Form
    {
        Grafo grafo;
        int index;
        public Form1()
        {
            InitializeComponent();
            Algoritmo.SelectedIndex = 0;
            grafo = new Grafo();
            index = 0;
            textBoxNodo.Text = "" + index;
            Bitmap bpm = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            DrawPlane(bpm);
        }

        private void buttonNodo_Click(object sender, EventArgs e)
        {
            if ((textBoxX.Text=="")||(textBoxY.Text==""))
            {
                MessageBox.Show("Necesitas introducir datos", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                int x, y;
                x = int.Parse(textBoxX.Text);
                y = int.Parse(textBoxY.Text);
                if ((x > 7) || (x < -7) || (y > 7) || (y < -7))
                {
                    MessageBox.Show("Nodo esta fuera del rango", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                Nodo n = new Nodo(x, y, index);
                grafo.addNodo(n);
                if (index != grafo.Size)
                {
                    Nodo1.Items.Add(index);
                    Nodo2.Items.Add(index);
                    NodoInicial.Items.Add(index);
                    NodoFinal.Items.Add(index);
                }
                index=grafo.Size;
                textBoxNodo.Text = "" + index;
                DrawGraph(grafo.Nodos.ToList(), grafo.GetAristas().ToList());
                grafo.reset();
            }
        }

        private void buttonArista_Click(object sender, EventArgs e)
        {
            if ((Nodo1.Text == "") || (textBoxCosto.Text == "") || (Nodo2.Text == ""))
            {
                MessageBox.Show("Necesitas introducir datos", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                if (Nodo1.SelectedIndex == Nodo2.SelectedIndex)
                {
                    MessageBox.Show("El nodo no puede estar conectado a si mismo", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    int nodo1, nodo2, costo;
                    nodo1 = Nodo1.SelectedIndex;
                    nodo2 = Nodo2.SelectedIndex;
                    costo = int.Parse(textBoxCosto.Text);
                    grafo.addArista(nodo1, nodo2, costo);
                    DrawGraph(grafo.Nodos.ToList(),grafo.GetAristas().ToList());
                    grafo.reset();
                }
            }
        }

        private void buttonEjecutar_Click(object sender, EventArgs e)
        {
            grafo.reset();
            if (NodoInicial.Text=="")
            {
                MessageBox.Show("Necesitas introducir datos", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if((NodoFinal.Text == "")&&(NodoFinal.Visible))
            {
                MessageBox.Show("Necesitas introducir datos", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (NodoFinal.SelectedIndex == NodoInicial.SelectedIndex)
            {
                MessageBox.Show("No puede ser el mismo nodo inicial y final", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            switch (Algoritmo.SelectedIndex)
            {
                case 0:
                    textBoxResultado.Text = grafo.recorridoProfundidad(NodoInicial.SelectedIndex, NodoFinal.SelectedIndex, grafo.Size - 1);
                    break;
                case 1:
                    textBoxResultado.Text = grafo.Dijkstra(NodoInicial.SelectedIndex, NodoFinal.SelectedIndex) + "";
                    break;
                case 2:
                    textBoxResultado.Text = grafo.Kruskal(NodoInicial.SelectedIndex) + "";
                    break;
                case 3:
                    textBoxResultado.Text = grafo.Floyd(NodoInicial.SelectedIndex, NodoFinal.SelectedIndex) + "";
                    break;
                    
            }
            DrawGraph(grafo.Nodos.ToList(),grafo.GetAristas().ToList());
        }

        private void Algoritmo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Algoritmo.SelectedIndex==2)
            {
                label8.Visible = false;
                NodoFinal.Visible = false;
            }
            else
            {
                label8.Visible = true;
                NodoFinal.Visible = true;
            }
        }

        private void textBoxX_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsNumber(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsPunctuation(e.KeyChar);
        }

        private void textBoxY_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsNumber(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsPunctuation(e.KeyChar);
        }

        private void textBoxCosto_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsNumber(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void NodoInicial_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void NodoFinal_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
