using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1.Con_3_datos
{
    // Esta clase representa un producto dentro del programa
    public class Producto
    {
        // Propiedad que guarda el código del producto
        public string Codigo { get; set; }

        // Propiedad que guarda el nombre del producto
        public string Nombre { get; set; }

        // Propiedad que guarda el precio del producto
        public double Precio { get; set; }

        // Constructor de la clase Producto
        // Se usa para crear un nuevo producto con código, nombre y precio
        public Producto(string codigo, string nombre, double precio)
        {
            // Asigna el valor recibido a la propiedad Codigo
            Codigo = codigo;

            // Asigna el valor recibido a la propiedad Nombre
            Nombre = nombre;

            // Asigna el valor recibido a la propiedad Precio
            Precio = precio;
        }
    }
}