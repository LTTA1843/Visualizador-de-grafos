using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using System.Drawing;

namespace Parcial3
{
    class Grafo
    {
        private LinkedList<Nodo> nodos;

        public Grafo()
        {
            nodos = new LinkedList<Nodo>();
        }

        public LinkedList<Nodo> Nodos
        {
            get { return nodos; }
        }

        public LinkedList<Arista> GetAristas()
        {
            LinkedList<Arista> a = new LinkedList<Arista>();
            LinkedListNode<Nodo> n = nodos.First;
            for(int i = 0; i < nodos.Count; i++)
            {
                foreach (Arista arista in n.Value.Aristas)
                    a.AddLast(arista);
                n = n.Next;
            }
            return a;
        }

        public void reset()
        {
            LinkedList<Arista> a = GetAristas();
            foreach(Arista temp in a)
            {
                temp.Color = Color.Black;
                temp.Width = 3;
            }
        }

        public void addNodo(Nodo n)
        {
            if (!nodos.Contains(n))
            {
                nodos.AddLast(n);
            }
        }

        public void addArista(int index1, int index2, int cost)
        {
            Arista a = new Arista(index1, index2, cost), b = new Arista(index2, index1, cost);
            LinkedListNode<Nodo> nodo = Find(index1);
            if (!nodo.Value.Aristas.Contains(a))
            {
                a.Start = nodo.Value.Location;
                b.End = nodo.Value.Location;
                nodo.Value.addArista(a);
                nodo = Find(index2);
                a.End = nodo.Value.Location;
                b.Start = nodo.Value.Location;
                nodo.Value.addArista(b);
            }
        }

        private LinkedListNode<Nodo> Find(int index)
        {
            LinkedListNode<Nodo> node = nodos.First;
            while(node != null)
            {
                if (node.Value.Index == index)
                    return node;
                node = node.Next;
            }
            return null;
        }

        public string recorridoProfundidad(int start, int end, int max)
        {
            int costo=0;
            if (!busquedaProfundidad(start, end, max, ref costo))
                return "No se encontro un camino";
            return costo + "";
        }

        public bool busquedaProfundidad(int inicio, int final, int max, ref int costo)
        {
            for (int i = 0; i <= max; i++)
                if (busqueda(inicio, final, i, ref costo))
                    return true;
            return false;
        }

        private bool busqueda(int v, int end, int limite, ref int costo)
        {
            if (v == end)
                return true;
            if (limite <= 0)
                return false;
            LinkedList<Arista> aristas = Find(v).Value.Aristas;
            foreach(Arista a in aristas)
            {
                if (busqueda(a.Final, end, limite - 1, ref costo))
                {
                    a.Color = Color.Red;
                    a.Width = 8;
                    costo += a.Costo;
                    return true;
                }
            }
            return false;
        }

        public int Kruskal(int start)
        {
            int costo=0, aristasAgregadas=0;
            List<Arista> aristas = new List<Arista>();
            InitializeAristas(aristas);
            aristas.Sort(compare);
            UnionFind uf = new UnionFind(Size);
            int i=0;
            while (aristasAgregadas < Size - 1)
            {
                int a = uf.Find(aristas[i].Inicial);
                int b = uf.Find(aristas[i].Final);
                if (a != b)
                {
                    aristas[i].Color = Color.Red;
                    aristas[i].Width = 8;
                    uf.Union(a, b);
                    costo += aristas[i].Costo;
                    aristasAgregadas++;
                }
                i++;
            }
            return costo;
        }

        private static int compare(Arista a, Arista b)
        {
            if (a.Costo < b.Costo)
                return -1;
            if (a.Costo > b.Costo)
                return 1;
            return 0;
        }

        private void InitializeAristas(List<Arista> aristas)
        {
            LinkedListNode<Nodo> temp = nodos.First;
            LinkedListNode<Arista> a;
            for (int i = 0; i < nodos.Count; i++)
            {
                a = temp.Value.Aristas.First;
                for (int j = 0; j < temp.Value.Aristas.Count; j++)
                {
                    if (!aristas.Contains(a.Value))
                        aristas.Add(a.Value);
                    a = a.Next;
                }
                temp = temp.Next;
            }
        }


        public int Dijkstra(int start, int end)
        {
            int[,] matrix = ToMatrix();
            int[] D = new int[Size], P = new int[Size];
            int w;
            List<int> V = new List<int>(), S = new List<int>();
            for (int i = 0; i < Size; i++)
            {
                V.Add(i);
            } 
            w = start;
            S.Add(w);
            for(int i = 0; i < Size; i++)
            {
                D[i] = matrix[w,i];
                P[i] = w;
            }
            while ((V.Count-S.Count > 0)&&(w!=end))
            {
                w = findMin(D, V, S);
                S.Add(w);
                foreach(int i in V)
                {
                    D[i] = minimo(D[i], D[w], matrix[w, i]);
                    if (D[i] == D[w] + matrix[w, i])
                    {
                        P[i] = w;
                    }
                        
                }
            }
            int final = end;
            while (final != start)
            {
                int nodo = P[final];
                Arista a = Find(nodo).Value.findArista(nodo, final);
                a.Color = Color.Red;
                a.Width = 8;
                final = nodo;
            }
            return D[end];
        }

        private int[,] ToMatrix()
        {
            int[,] matrix = new int[Size, Size];
            for (int i = 0; i < Size; i++)
            {
                for (int j = 0; j < Size; j++)
                    matrix[i, j] = int.MaxValue;
            }
            LinkedListNode<Nodo> n = nodos.First;
            for (int i = 0; i < Size; i++)
            {
                LinkedListNode<Arista> a = n.Value.Aristas.First;
                for (int j = 0; j < n.Value.Aristas.Count; j++)
                {
                    matrix[a.Value.Inicial, a.Value.Final] = a.Value.Costo;
                    a = a.Next;
                }
                n = n.Next;
            }
            return matrix;
        }

        private int findMin(int[] d, List<int> v, List<int> s)
        {
            int min=d[v[0]], index=0;
            for(int i=1;i<v.Count;i++)
            {
                if (min > d[i] && !s.Contains(i))
                {
                    min = d[i]; index = i;
                }
            }
            return index;
        }

        public int Floyd(int start, int end)
        {
            int[,] matrix = ToMatrix(), predecesor = new int[Size,Size];
            for(int i = 0; i < Size; i++)
            {
                for(int j = 0; j < Size; j++)
                {
                    if (matrix[i, j] != int.MaxValue)
                        predecesor[i, j] = j;
                    else
                        predecesor[i, j] = -1;
                }
            }
            for(int k = 0; k < Size; k++)
            {
                for(int i=0; i < Size ; i++)
                {
                    for(int j = 0; j < Size; j++)
                    {
                        matrix[i, j] = minimo(matrix[i,j], matrix[i,k], matrix[k,j]);
                        if(matrix[i,j] == matrix[i, k] + matrix[k, j])
                        {
                            predecesor[i, j] = predecesor[i, k];
                        }
                    }
                }
            }
            int inicio = start, nodo;
            while (inicio != end)
            {
                nodo = predecesor[inicio, end];
                Arista a = Find(inicio).Value.findArista(inicio, nodo);
                a.Color = Color.Red;
                a.Width = 8;
                inicio = nodo;
            }
            return matrix[start, end];
        }

        private int minimo(int a, int b, int c)
        {
            if (b != int.MaxValue && c != int.MaxValue && b + c < a)
            {
                a = b + c;
            }
            return a;
        }

        public int Size
        {
            get { return nodos.Count; }
        }

        public override string ToString()
        {
            String temp = "--\n";
            LinkedListNode<Nodo> n = nodos.First;
            do
            {
                temp += n.Value.ToString() + "\n";
                n = n.Next;
            } while (n!=null);
            temp += "--";
            return temp;
        }

        public string getInfo(int index)
        {
            String temp = "--\n";
            LinkedListNode<Nodo> n = Find(index);
            temp += n.Value.AristaInfo() + "\n--";
            return temp;
        }
    }

    //Este es necesario para el algoritmo de Kruskal pero no deberia ser utilizado en algun otro lugar
    class UnionFind
    {
        int[] parent, size;
        public UnionFind(int s)
        {
            parent = new int[s];
            size = new int[s];
            for(int i = 0; i < s; i++)
            {
                parent[i] = i; size[i] = 0;
            }
        }

        public int Find(int n)
        {
            if (n == parent[n])
                return n;

            while (n != parent[n])
                n = parent[n];

            return n;
        }

        public void Union(int a, int b)
        {
            a = Find(a);
            b = Find(b);
            if (a != b)
            {
                if (size[a] < size[b])
                {
                    parent[a] = b;
                    if (size[a] == size[b])
                        size[b]++;
                }
                else
                {
                    parent[b] = a;
                    if (size[a] == size[b])
                        size[a]++;
                }
            }
        }
    }
}
