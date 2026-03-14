using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1.Con_3_datos
{
    
    public partial class Form1 : Form
    {
        // Se crea un objeto de la clase ListaEnlazada
        // Aquí se guardarán todos los productos
        ListaEnlazada lista = new ListaEnlazada();

      
        public Form1()
        {
            
            InitializeComponent();
        }

        // Método para validar que los campos estén completos
        // y que el precio sea un número válido
        private bool ValidarCampos()
        {
            double precio;

            // Verifica que Código, Nombre y Precio no estén vacíos
            if (txtCodigo.Text.Trim() == "" ||
                txtNombre.Text.Trim() == "" ||
                txtPrecio.Text.Trim() == "")
            {
                MessageBox.Show("Completa Código, Nombre y Precio.");
                return false;
            }

            // Verifica que el precio pueda convertirse a número
            if (!double.TryParse(txtPrecio.Text.Trim(), out precio))
            {
                MessageBox.Show("Ingresa un precio válido.");
                return false;
            }

            // Si todo está correcto, devuelve true
            return true;
        }

        // Método para crear un objeto Producto
        // usando los datos escritos en los TextBox
        private Producto CrearProducto()
        {
            return new Producto(
                txtCodigo.Text.Trim(),
                txtNombre.Text.Trim(),
                Convert.ToDouble(txtPrecio.Text.Trim())
            );
        }

        // Método para mostrar todos los productos en el DataGridView
        private void MostrarDatos()
        {
            // Limpia las filas actuales de la tabla
            dgvProductos.Rows.Clear();

            // Obtiene todos los productos de la lista enlazada
            var datos = lista.ObtenerTodos();

            // Recorre la lista de productos
            for (int i = 0; i < datos.Count; i++)
            {
                // Agrega cada producto al DataGridView
                dgvProductos.Rows.Add(
                    datos[i].Codigo,
                    datos[i].Nombre,
                    datos[i].Precio
                );
            }
        }

        // Método para limpiar los controles del formulario
        private void Limpiar()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtPrecio.Clear();
            txtPosicion.Clear();
            txtBuscar.Clear();

            // Coloca el cursor en el cuadro de código
            txtCodigo.Focus();
        }

        // Botón para insertar un producto al inicio de la lista
        private void btnInicio_Click(object sender, EventArgs e)
        {
            // Si los campos no son válidos, se detiene
            if (!ValidarCampos())
                return;

            // Crea el producto con los datos del formulario
            Producto nuevo = CrearProducto();

            // Inserta el producto al inicio de la lista enlazada
            lista.InsertarInicio(nuevo);

            // Actualiza la tabla
            MostrarDatos();

            // Limpia los campos
            Limpiar();

            // Muestra mensaje de confirmación
            MessageBox.Show("Producto insertado al inicio.");
        }

        // Botón para insertar un producto al final de la lista
        private void btnFinal_Click(object sender, EventArgs e)
        {
            // Valida los campos
            if (!ValidarCampos())
                return;

            // Crea el producto
            Producto nuevo = CrearProducto();

            // Inserta el producto al final
            lista.InsertarFinal(nuevo);

            // Actualiza la tabla
            MostrarDatos();

            // Limpia los campos
            Limpiar();

            // Mensaje de confirmación
            MessageBox.Show("Producto insertado al final.");
        }

        // Botón para insertar un producto en una posición específica
        private void btnPosicion_Click(object sender, EventArgs e)
        {
            // Valida los campos principales
            if (!ValidarCampos())
                return;

            int posicion;

            // Verifica que la posición escrita sea válida
            if (!int.TryParse(txtPosicion.Text.Trim(), out posicion))
            {
                MessageBox.Show("Ingresa una posición válida.");
                return;
            }

            // Crea el producto
            Producto nuevo = CrearProducto();

            // Inserta el producto en la posición indicada
            lista.InsertarEnPosicion(nuevo, posicion);

            // Actualiza la tabla
            MostrarDatos();

            // Limpia los campos
            Limpiar();

            // Mensaje de confirmación
            MessageBox.Show("Producto insertado en la posición indicada.");
        }

        // Botón para eliminar un producto por código
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            // Verifica que se haya escrito un código para buscar
            if (txtBuscar.Text.Trim() == "")
            {
                MessageBox.Show("Ingresa el código a eliminar.");
                return;
            }

            // Llama al método Eliminar de la lista enlazada
            bool eliminado = lista.Eliminar(txtBuscar.Text.Trim());

            // Si se eliminó correctamente
            if (eliminado)
            {
                MostrarDatos();
                Limpiar();
                MessageBox.Show("Producto eliminado correctamente.");
            }
            else
            {
                // Si no se encontró el producto
                MessageBox.Show("No se encontró el producto.");
            }
        }

        // Botón para buscar un producto por código
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            // Verifica que se haya escrito un código
            if (txtBuscar.Text.Trim() == "")
            {
                MessageBox.Show("Ingresa el código a buscar.");
                return;
            }

            // Busca el producto en la lista enlazada
            Producto encontrado = lista.Buscar(txtBuscar.Text.Trim());

            // Si se encontró el producto
            if (encontrado != null)
            {
                // Muestra sus datos en los TextBox
                txtCodigo.Text = encontrado.Codigo;
                txtNombre.Text = encontrado.Nombre;
                txtPrecio.Text = encontrado.Precio.ToString();

                MessageBox.Show("Producto encontrado.");
            }
            else
            {
                // Si no se encontró
                MessageBox.Show("No se encontró el producto.");
            }
        }

        // Botón para mostrar todos los productos
        private void btnMostrar_Click(object sender, EventArgs e)
        {
            MostrarDatos();
        }

        // Botón para limpiar los campos
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }
    }
}