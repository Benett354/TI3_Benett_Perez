using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2.metadatos
{
    // Esta clase representa un nodo dentro de la lista enlazada de imágenes
    public class NodoImagen
    {
        // Aquí se guarda el dato principal del nodo,
        // en este caso un objeto de tipo MetadatoImagen
        public MetadatoImagen Dato { get; set; }

        // Aquí se guarda la referencia al siguiente nodo de la lista
        public NodoImagen Siguiente { get; set; }

        // Constructor de la clase NodoImagen
        // Se usa para crear un nodo nuevo recibiendo un metadato de imagen
        public NodoImagen(MetadatoImagen dato)
        {
            // Guarda el metadato recibido dentro del nodo
            Dato = dato;

            // Al momento de crearse, el nodo todavía no apunta a otro nodo
            // por eso se inicializa en null
            Siguiente = null;
        }
    }
}