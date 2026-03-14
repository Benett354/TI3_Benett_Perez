using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2.metadatos
{
    // Esta clase representa los metadatos de una imagen
    public class MetadatoImagen
    {
        // Guarda el nombre del archivo de imagen
        // Ejemplo: foto1.jpg
        public string NombreArchivo { get; set; }

        // Guarda el formato de la imagen
        // Ejemplo: JPG, PNG, BMP
        public string Formato { get; set; }

        // Guarda las dimensiones de la imagen
        // Ejemplo: 1920 x 1080
        public string Dimensiones { get; set; }

        // Guarda el tamaño del archivo en kilobytes
        // Ejemplo: 350 KB
        public string TamanioKB { get; set; }

        // Guarda la fecha de modificación del archivo
        // Es la última fecha en que el archivo fue cambiado
        public string FechaModificacion { get; set; }

        // Guarda la ruta completa donde está ubicada la imagen
        // Ejemplo: C:\Users\Usuario\Pictures\foto1.jpg
        public string Ruta { get; set; }
    }
}