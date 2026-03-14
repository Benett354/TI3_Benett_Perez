using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2.metadatos
{
    // Esta clase representa una lista enlazada simple de metadatos de imágenes
    public class ListaEnlazadaImagen
    {
        // "cabeza" es el primer nodo de la lista
        // Desde aquí comienza todo el recorrido
        private NodoImagen cabeza;

        // Constructor de la lista enlazada
        public ListaEnlazadaImagen()
        {
            // Al inicio la lista está vacía
            cabeza = null;
        }

        // Método para insertar un metadato al inicio de la lista
        public void InsertarInicio(MetadatoImagen dato)
        {
            // Se crea un nuevo nodo con el metadato recibido
            NodoImagen nuevo = new NodoImagen(dato);

            // El nuevo nodo apunta a lo que antes era la cabeza
            nuevo.Siguiente = cabeza;

            // Ahora el nuevo nodo pasa a ser la cabeza
            cabeza = nuevo;
        }

        // Método para insertar un metadato al final de la lista
        public void InsertarFinal(MetadatoImagen dato)
        {
            // Se crea un nuevo nodo
            NodoImagen nuevo = new NodoImagen(dato);

            // Si la lista está vacía, el nuevo nodo será la cabeza
            if (cabeza == null)
            {
                cabeza = nuevo;
                return;
            }

            // Nodo auxiliar para recorrer la lista
            NodoImagen actual = cabeza;

            // Se avanza hasta llegar al último nodo
            while (actual.Siguiente != null)
            {
                actual = actual.Siguiente;
            }

            // El último nodo apunta ahora al nuevo nodo
            actual.Siguiente = nuevo;
        }

        // Método para insertar un metadato en una posición específica
        public void InsertarEnPosicion(MetadatoImagen dato, int posicion)
        {
            // Se crea el nuevo nodo
            NodoImagen nuevo = new NodoImagen(dato);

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
            NodoImagen actual = cabeza;

            // Contador para controlar en qué posición vamos
            int contador = 0;

            // Se recorre hasta llegar al nodo anterior a la posición deseada
            while (actual.Siguiente != null && contador < posicion - 1)
            {
                actual = actual.Siguiente;
                contador++;
            }

            // El nuevo nodo apunta al siguiente del nodo actual
            nuevo.Siguiente = actual.Siguiente;

            // El nodo actual apunta ahora al nuevo nodo
            actual.Siguiente = nuevo;
        }

        // Método para eliminar un nodo buscando por el nombre del archivo
        public bool Eliminar(string nombreArchivo)
        {
            // Si la lista está vacía, no hay nada que eliminar
            if (cabeza == null)
                return false;

            // Si el primer nodo contiene el nombre buscado
            if (string.Equals(cabeza.Dato.NombreArchivo, nombreArchivo, StringComparison.OrdinalIgnoreCase))
            {
                // La cabeza pasa a ser el siguiente nodo
                cabeza = cabeza.Siguiente;
                return true;
            }

            // Nodo auxiliar para recorrer la lista
            NodoImagen actual = cabeza;

            // Se recorre mientras exista un siguiente nodo
            while (actual.Siguiente != null)
            {
                // Si el siguiente nodo contiene el nombre buscado
                if (string.Equals(actual.Siguiente.Dato.NombreArchivo, nombreArchivo, StringComparison.OrdinalIgnoreCase))
                {
                    // Se elimina saltando ese nodo
                    actual.Siguiente = actual.Siguiente.Siguiente;
                    return true;
                }

                // Avanza al siguiente nodo
                actual = actual.Siguiente;
            }

            // Si no lo encontró, devuelve false
            return false;
        }

        // Método para buscar un metadato por nombre de archivo
        public MetadatoImagen Buscar(string nombreArchivo)
        {
            // Empieza a recorrer desde la cabeza
            NodoImagen actual = cabeza;

            // Mientras exista un nodo
            while (actual != null)
            {
                // Compara el nombre del archivo sin importar mayúsculas o minúsculas
                if (string.Equals(actual.Dato.NombreArchivo, nombreArchivo, StringComparison.OrdinalIgnoreCase))
                {
                    // Si lo encuentra, devuelve el metadato
                    return actual.Dato;
                }

                // Avanza al siguiente nodo
                actual = actual.Siguiente;
            }

            // Si no encuentra nada, devuelve null
            return null;
        }

        // Método para obtener todos los metadatos de la lista enlazada
        public List<MetadatoImagen> ObtenerTodos()
        {
            // Se crea una lista normal para guardar los datos
            List<MetadatoImagen> lista = new List<MetadatoImagen>();

            // Nodo auxiliar para recorrer la lista enlazada
            NodoImagen actual = cabeza;

            // Recorre toda la lista
            while (actual != null)
            {
                // Agrega el dato del nodo actual a la lista normal
                lista.Add(actual.Dato);

                // Avanza al siguiente nodo
                actual = actual.Siguiente;
            }

            // Devuelve todos los metadatos guardados
            return lista;
        }
    }
}