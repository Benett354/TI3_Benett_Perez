using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2.metadatos
{
    // Esta clase representa el formulario principal del programa
    public partial class Form1 : Form
    {
        // Se crea una lista enlazada para guardar los metadatos de las imágenes
        ListaEnlazadaImagen lista = new ListaEnlazadaImagen();

        // Constructor del formulario
        public Form1()
        {
            // Inicializa todos los controles del formulario
            InitializeComponent();

            // Hace que las columnas del DataGridView se ajusten automáticamente
            dgvMetadatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Hace que la imagen se ajuste al tamaño del PictureBox
            picImagen.SizeMode = PictureBoxSizeMode.StretchImage;
        }

        // Método para crear un objeto MetadatoImagen usando los datos del formulario
        private MetadatoImagen CrearMetadatoDesdeFormulario()
        {
            // Verifica si hay una imagen cargada
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Primero selecciona una imagen.");
                return null;
            }

            // Se crea un nuevo objeto de tipo MetadatoImagen
            MetadatoImagen dato = new MetadatoImagen();

            // Se llenan sus propiedades con los datos de los TextBox
            dato.NombreArchivo = txtNombre.Text.Trim();
            dato.Formato = txtFormato.Text.Trim();
            dato.Dimensiones = txtDimensiones.Text.Trim();
            dato.TamanioKB = txtTamanioKB.Text.Trim();
            dato.FechaModificacion = txtFechaModificacion.Text.Trim();
            dato.Ruta = txtRuta.Text.Trim();

            // Devuelve el objeto creado
            return dato;
        }

        // Método para mostrar todos los metadatos en el DataGridView
        private void MostrarDatos()
        {
            // Se limpia el origen de datos actual
            dgvMetadatos.DataSource = null;

            // Se asigna al DataGridView la lista completa de metadatos
            dgvMetadatos.DataSource = lista.ObtenerTodos();
        }

        // Método para cargar en el formulario los datos de una imagen encontrada
        private void CargarDatosEnFormulario(MetadatoImagen dato)
        {
            // Si el dato viene vacío, no hace nada
            if (dato == null) return;

            // Carga los datos en los TextBox
            txtNombre.Text = dato.NombreArchivo;
            txtFormato.Text = dato.Formato;
            txtDimensiones.Text = dato.Dimensiones;
            txtTamanioKB.Text = dato.TamanioKB;
            txtFechaModificacion.Text = dato.FechaModificacion;
            txtRuta.Text = dato.Ruta;

            // Verifica si la ruta del archivo existe realmente
            if (File.Exists(dato.Ruta))
            {
                // Si ya había una imagen cargada antes, la libera de memoria
                if (picImagen.Image != null)
                    picImagen.Image.Dispose();

                // Abre la imagen desde el archivo
                using (Image img = Image.FromFile(dato.Ruta))
                {
                    // Crea una copia de la imagen y la muestra en el PictureBox
                    picImagen.Image = new Bitmap(img);
                }
            }
        }

        // Botón para seleccionar una imagen desde la computadora
        private void btnSeleccionarImagen_Click(object sender, EventArgs e)
        {
            // Título de la ventana para seleccionar archivo
            openFileDialog1.Title = "Selecciona una imagen";

            // Filtro para permitir solo archivos de imagen
            openFileDialog1.Filter = "Imágenes|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

            // Si el usuario selecciona una imagen y acepta
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Guarda la ruta del archivo seleccionado
                string ruta = openFileDialog1.FileName;

                // Crea un objeto FileInfo para obtener información del archivo
                FileInfo archivo = new FileInfo(ruta);

                // Si ya había una imagen cargada, la libera de memoria
                if (picImagen.Image != null)
                    picImagen.Image.Dispose();

                // Carga la imagen seleccionada
                using (Image img = Image.FromFile(ruta))
                {
                    // Llena los TextBox con los metadatos de la imagen
                    txtNombre.Text = Path.GetFileNameWithoutExtension(ruta);
                    txtFormato.Text = Path.GetExtension(ruta).Replace(".", "").ToUpper();
                    txtDimensiones.Text = img.Width + " x " + img.Height;
                    txtTamanioKB.Text = (archivo.Length / 1024.0).ToString("0.00");
                    txtFechaModificacion.Text = archivo.LastWriteTime.ToString("dd/MM/yyyy HH:mm");
                    txtRuta.Text = ruta;

                    // Muestra una copia de la imagen en el PictureBox
                    picImagen.Image = new Bitmap(img);
                }
            }
        }

        // Botón para insertar un registro al inicio de la lista enlazada
        private void btnInsertarInicio_Click(object sender, EventArgs e)
        {
            // Crea el metadato desde el formulario
            MetadatoImagen dato = CrearMetadatoDesdeFormulario();

            // Si no se pudo crear, se detiene
            if (dato == null) return;

            // Inserta el dato al inicio
            lista.InsertarInicio(dato);

            // Actualiza la tabla
            MostrarDatos();

            // Mensaje de confirmación
            MessageBox.Show("Registro insertado al inicio.");
        }

        // Botón para insertar un registro al final de la lista enlazada
        private void btnInsertarFinal_Click(object sender, EventArgs e)
        {
            // Crea el metadato desde el formulario
            MetadatoImagen dato = CrearMetadatoDesdeFormulario();

            // Si no se pudo crear, se detiene
            if (dato == null) return;

            // Inserta el dato al final
            lista.InsertarFinal(dato);

            // Actualiza la tabla
            MostrarDatos();

            // Mensaje de confirmación
            MessageBox.Show("Registro insertado al final.");
        }

        // Botón para insertar un registro en una posición específica
        private void btnInsertarPosicion_Click(object sender, EventArgs e)
        {
            // Crea el metadato desde el formulario
            MetadatoImagen dato = CrearMetadatoDesdeFormulario();

            // Si no se pudo crear, se detiene
            if (dato == null) return;

            int posicion;

            // Verifica que la posición escrita sea válida
            if (!int.TryParse(txtPosicion.Text.Trim(), out posicion))
            {
                MessageBox.Show("Ingresa una posición válida.");
                return;
            }

            // Inserta el dato en la posición indicada
            lista.InsertarEnPosicion(dato, posicion);

            // Actualiza la tabla
            MostrarDatos();

            // Mensaje de confirmación
            MessageBox.Show("Registro insertado en la posición indicada.");
        }

        // Botón para eliminar un registro buscando por nombre de imagen
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            // Verifica que se haya escrito el nombre a eliminar
            if (txtBuscar.Text.Trim() == "")
            {
                MessageBox.Show("Escribe el nombre de la imagen a eliminar.");
                return;
            }

            // Intenta eliminar el registro
            bool eliminado = lista.Eliminar(txtBuscar.Text.Trim());

            // Si se eliminó correctamente
            if (eliminado)
            {
                MostrarDatos();
                MessageBox.Show("Registro eliminado correctamente.");
            }
            else
            {
                // Si no se encontró
                MessageBox.Show("No se encontró el registro.");
            }
        }

        // Botón para buscar un registro por nombre de imagen
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            // Verifica que se haya escrito el nombre a buscar
            if (txtBuscar.Text.Trim() == "")
            {
                MessageBox.Show("Escribe el nombre de la imagen a buscar.");
                return;
            }

            // Busca el registro en la lista enlazada
            MetadatoImagen encontrado = lista.Buscar(txtBuscar.Text.Trim());

            // Si se encontró
            if (encontrado != null)
            {
                // Carga sus datos en el formulario
                CargarDatosEnFormulario(encontrado);

                MessageBox.Show("Registro encontrado.");
            }
            else
            {
                // Si no se encontró
                MessageBox.Show("No se encontró el registro.");
            }
        }

        // Botón para mostrar todos los registros
        private void btnMostrar_Click(object sender, EventArgs e)
        {
            // Muestra todos los datos guardados
            MostrarDatos();
        }
    }
}