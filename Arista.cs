using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;

namespace Parcial3
{
    class Arista
    {
        private int costo, nodoInicial, nodoFinal;
        private Point start, end;
        private Color color;
        private int width;

        public Arista(int nodoInicial, int nodoFinal, int costo)
        {
            this.costo = costo;
            this.nodoInicial = nodoInicial;
            this.nodoFinal = nodoFinal;
            color = Color.Black;
            width = 3;
        }

        public int Costo
        {
            get { return costo; }
        }

        public int Inicial
        {
            get { return nodoInicial; }
        }

        public int Final
        {
            get { return nodoFinal; }
        }

        public Point Start { get; set; }
        public Point End { get; set; }
        public Color Color { get { return color; } set { color = value; } }
        public int Width { get { return width; } set { width = value; } }

        public override bool Equals(object obj)
        {
            if(obj == null)
            {
                return false;
            }
            Arista a = (Arista)obj;
            return (this == a);
        }

        public static bool operator== (Arista a, Arista b)
        {
            if ((a.nodoInicial == b.nodoInicial)&&(a.nodoFinal==b.nodoFinal))
                return true;
            if ((a.nodoInicial == b.nodoFinal) && (a.nodoFinal == b.nodoInicial))
                return true;
            return false;
        }

        public static bool operator!= (Arista a, Arista b)
        {
            if ((a.nodoInicial != b.nodoInicial) && (a.nodoFinal != b.nodoFinal))
                return true;
            if ((a.nodoInicial != b.nodoFinal) && (a.nodoFinal != b.nodoInicial))
                return true;
            return false;
        }

        public override string ToString()
        {
            return "(" + nodoInicial + ", " + nodoFinal + ", " + costo + ")";
        }
    }
}
