using System;
using System.Text;

namespace ListaDobleCircular
{
    // Nodo de la lista doblemente ligada circular
    public class Nodo<T>
    {
        public T Valor { get; set; }
        public Nodo<T> Siguiente { get; set; }
        public Nodo<T> Anterior { get; set; }

        public Nodo(T valor)
        {
            Valor = valor;
            Siguiente = this;
            Anterior = this;
        }

        public override string ToString() => Valor?.ToString() ?? "null";
    }

    // Lista doblemente ligada circular
    public class ListaDobleCircular<T>
    {
        private Nodo<T> cabeza;
        public int Count { get; private set; }

        public bool EstaVacia => cabeza == null;

        public void InsertarFinal(T valor)
        {
            var nuevo = new Nodo<T>(valor);
            if (cabeza == null)
            {
                cabeza = nuevo;
            }
            else
            {
                var ultimo = cabeza.Anterior;
                ultimo.Siguiente = nuevo;
                nuevo.Anterior = ultimo;
                nuevo.Siguiente = cabeza;
                cabeza.Anterior = nuevo;
            }
            Count++;
        }

        public void InsertarInicio(T valor)
        {
            InsertarFinal(valor);
            cabeza = cabeza?.Anterior;
        }

        public bool InsertarDespues(T buscarValor, T valorNuevo)
        {
            var nodo = BuscarNodo(buscarValor);
            if (nodo == null) return false;

            var nuevo = new Nodo<T>(valorNuevo);
            var siguiente = nodo.Siguiente;

            nodo.Siguiente = nuevo;
            nuevo.Anterior = nodo;

            nuevo.Siguiente = siguiente;
            siguiente.Anterior = nuevo;

            Count++;
            return true;
        }

        private Nodo<T> BuscarNodo(T valor)
        {
            if (cabeza == null) return null;
            var actual = cabeza;
            do
            {
                if (Equals(actual.Valor, valor)) return actual;
                actual = actual.Siguiente;
            } while (actual != cabeza);
            return null;
        }

        public bool Eliminar(T valor)
        {
            var nodo = BuscarNodo(valor);
            if (nodo == null) return false;

            if (Count == 1)
            {
                cabeza = null;
            }
            else
            {
                var prev = nodo.Anterior;
                var next = nodo.Siguiente;
                prev.Siguiente = next;
                next.Anterior = prev;
                if (nodo == cabeza) cabeza = next;
            }

            Count--;
            return true;
        }

        public string RecorrerAdelante()
        {
            var sb = new StringBuilder();
            sb.Append("[");
            if (cabeza != null)
            {
                var actual = cabeza;
                do
                {
                    sb.Append(actual.Valor);
                    actual = actual.Siguiente;
                    if (actual != cabeza) sb.Append(" <-> ");
                } while (actual != cabeza);
            }
            sb.Append("]");
            return sb.ToString();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var lista = new ListaDobleCircular<int>();

            lista.InsertarFinal(10);
            lista.InsertarFinal(20);
            lista.InsertarFinal(30);

            Console.WriteLine("Lista doble circular:");
            Console.WriteLine(lista.RecorrerAdelante());

            Console.ReadLine();
        }
    }
}
