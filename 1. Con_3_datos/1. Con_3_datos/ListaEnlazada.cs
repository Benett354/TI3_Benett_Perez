using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1.Con_3_datos
{
    // Esta clase representa una lista enlazada simple
    public class ListaEnlazada
    {
        // "cabeza" guarda el primer nodo de la lista
        // Desde aquí empieza todo el recorrido
        private Nodo cabeza;

        // Constructor de la lista enlazada
        public ListaEnlazada()
        {
            // Al inicio la lista está vacía, por eso cabeza = null
            cabeza = null;
        }

        // Método para insertar un producto al inicio de la lista
        public void InsertarInicio(Producto dato)
        {
            // Se crea un nuevo nodo con el producto recibido
            Nodo nuevo = new Nodo(dato);

            // El nuevo nodo ahora apuntará al que antes era el primero
            nuevo.Siguiente = cabeza;

            // La cabeza pasa a ser el nuevo nodo
            cabeza = nuevo;
        }

        // Método para insertar un producto al final de la lista
        public void InsertarFinal(Producto dato)
        {
            // Se crea un nuevo nodo con el producto recibido
            Nodo nuevo = new Nodo(dato);

            // Si la lista está vacía, el nuevo nodo será la cabeza
            if (cabeza == null)
            {
                cabeza = nuevo;
                return;
            }

            // Se usa un nodo auxiliar para recorrer la lista
            Nodo actual = cabeza;

            // Se avanza mientras exista un siguiente nodo
            while (actual.Siguiente != null)
            {
                actual = actual.Siguiente;
            }

            // Cuando llega al último nodo, se enlaza el nuevo al final
            actual.Siguiente = nuevo;
        }

        // Método para insertar un producto en una posición específica
        public void InsertarEnPosicion(Producto dato, int posicion)
        {
            // Se crea el nuevo nodo
            Nodo nuevo = new Nodo(dato);

            // Si la posición es menor o igual a 0
            // o si la lista está vacía,
            // se inserta al inicio
            if (posicion <= 0 || cabeza == null)
            {
                nuevo.Siguiente = cabeza;
                cabeza = nuevo;
                return;
            }

            // Nodo auxiliar para recorrer la lista
            Nodo actual = cabeza;

            // Contador para controlar la posición
            int contador = 0;

            // Recorre hasta llegar al nodo anterior a la posición deseada
            while (actual.Siguiente != null && contador < posicion - 1)
            {
                actual = actual.Siguiente;
                contador++;
            }

            // El nuevo nodo apunta al siguiente del actual
            nuevo.Siguiente = actual.Siguiente;

            // El nodo actual ahora apunta al nuevo
            actual.Siguiente = nuevo;
        }

        // Método para eliminar un producto buscando por su código
        public bool Eliminar(string codigo)
        {
            // Si la lista está vacía, no hay nada que eliminar
            if (cabeza == null)
                return false;

            // Si el primer nodo contiene el código buscado
            if (cabeza.Dato.Codigo == codigo)
            {
                // La cabeza pasa a ser el siguiente nodo
                cabeza = cabeza.Siguiente;
                return true;
            }

            // Nodo auxiliar para recorrer la lista
            Nodo actual = cabeza;

            // Recorre mientras exista un siguiente nodo
            while (actual.Siguiente != null)
            {
                // Si el siguiente nodo contiene el código buscado
                if (actual.Siguiente.Dato.Codigo == codigo)
                {
                    // Se salta ese nodo, enlazando con el siguiente del siguiente
                    actual.Siguiente = actual.Siguiente.Siguiente;
                    return true;
                }

                // Avanza al siguiente nodo
                actual = actual.Siguiente;
            }

            // Si termina el recorrido y no lo encontró
            return false;
        }

        // Método para buscar un producto por su código
        public Producto Buscar(string codigo)
        {
            // Empieza a recorrer desde la cabeza
            Nodo actual = cabeza;

            // Mientras exista un nodo
            while (actual != null)
            {
                // Si el código coincide, devuelve el producto
                if (actual.Dato.Codigo == codigo)
                {
                    return actual.Dato;
                }

                // Avanza al siguiente nodo
                actual = actual.Siguiente;
            }

            // Si no encuentra el producto, devuelve null
            return null;
        }

        // Método para obtener todos los productos de la lista
        public List<Producto> ObtenerTodos()
        {
            // Se crea una lista normal para guardar los productos
            List<Producto> lista = new List<Producto>();

            // Nodo auxiliar para recorrer la lista enlazada
            Nodo actual = cabeza;

            // Recorre toda la lista
            while (actual != null)
            {
                // Agrega el producto del nodo actual a la lista normal
                lista.Add(actual.Dato);

                // Avanza al siguiente nodo
                actual = actual.Siguiente;
            }

            // Devuelve todos los productos encontrados
            return lista;
        }
    }
}