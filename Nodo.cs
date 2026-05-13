using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Parcial3
{
    class Nodo
    {
        private int x, y, index;
        private LinkedList<Arista> aristas;
        private Point location;

        public Nodo(int x, int y, int index)
        {
            this.x = x;
            this.y = y;
            this.index = index;
            aristas = new LinkedList<Arista>();
            location = new Point(x, y);
        }

        public int X
        {
            get { return x; }
        }

        public int Y
        {
            get { return y; }
        }

        public int Index
        {
            get { return index; }
        }

        public Point Location
        {
            get { return location; }
        }

        public LinkedList<Arista> Aristas
        {
            get { return aristas; }
        }

        public Arista findArista(int start, int end)
        {
            foreach(Arista a in aristas)
            {
                if (a.Inicial==start && a.Final==end)
                    return a;
            }
            return null;
        }

        public void addArista(Arista a)
        {
            aristas.AddLast(a);
        }

        public override bool Equals(object obj)
        {
            if(obj == null)
            {
                return false;
            }
            else
            {
                Nodo o = (Nodo)obj;
                return (this==o);
            }
        }

        public static bool operator== (Nodo a, Nodo b)
        {
            if (a.index == b.index)
                return true;

            if ((a.x == b.x) && (a.y == b.y))
                return true;

            return false;
        }

        public static bool operator!= (Nodo a, Nodo b)
        {
            if (a.index != b.index)
                return true;

            if ((a.x != b.x) && (a.y != b.y))
                return true;

            return false;
        }

        public string AristaInfo()
        {
            string temp = "{ ";
            LinkedListNode<Arista> a = aristas.First;
            while (a != null)
            {
                temp += a.Value.ToString() + " ";
                a = a.Next;
            }
            temp += "}";
            return temp;
        }

        public override string ToString()
        {
            return "Nodo " + index + " at (" + x + ", "+ y + ")";
        }
    }
}
