using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1.Con_3_datos
{
    // Esta clase representa un nodo de la lista enlazada
    public class Nodo
    {
        // Aquí se guarda el producto que contiene este nodo
        public Producto Dato { get; set; }

        // Aquí se guarda la referencia al siguiente nodo de la lista
        public Nodo Siguiente { get; set; }

        // Constructor de la clase Nodo
        // Se usa para crear un nodo nuevo recibiendo un producto
        public Nodo(Producto dato)
        {
            // Guarda el producto recibido dentro del nodo
            Dato = dato;

            // Al crearse, el nodo todavía no apunta a ningún otro nodo
            // por eso se inicializa en null
            Siguiente = null;
        }
    }
}