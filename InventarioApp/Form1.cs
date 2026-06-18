using System;
using System.IO;
using System.Windows.Forms;

namespace InventarioApp
{
    public partial class Form1 : Form
    {
        private GestorInventario gestor;

        public Form1()
        {
            InitializeComponent();
            gestor = new GestorInventario();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(txtId.Text);
                string nombre = txtNombre.Text.Trim();
                string categoria = txtCategoria.Text.Trim();
                int cantidad = int.Parse(txtCantidad.Text);
                double precio = double.Parse(txtPrecio.Text);

                if (string.IsNullOrEmpty(nombre))
                {
                    MessageBox.Show("El nombre no puede estar vacio.", "Dato invalido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (gestor.BuscarPorId(id) != null)
                {
                    MessageBox.Show($"Ya existe un producto con ID {id}.", "ID duplicado",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Producto producto = new Producto(id, nombre, categoria, cantidad, precio);
                gestor.Agregar(producto);

                MostrarMensaje($"Producto '{nombre}' agregado correctamente.");
                ActualizarLista();
                LimpiarCampos();
            }
            catch (FormatException)
            {
                MessageBox.Show("Verifica que ID, Cantidad y Precio sean numeros validos.",
                    "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(txtId.Text);
                string nombre = txtNombre.Text.Trim();
                string categoria = txtCategoria.Text.Trim();
                int cantidad = int.Parse(txtCantidad.Text);
                double precio = double.Parse(txtPrecio.Text);

                bool editado = gestor.Editar(id, nombre, categoria, cantidad, precio);

                if (editado)
                {
                    MostrarMensaje($"Producto con ID {id} actualizado correctamente.");
                    ActualizarLista();
                    LimpiarCampos();
                }
                else
                {
                    MessageBox.Show($"No se encontro un producto con ID {id}.", "No encontrado",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Verifica que ID, Cantidad y Precio sean numeros validos.",
                    "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(txtId.Text);
                bool eliminado = gestor.Eliminar(id);

                if (eliminado)
                {
                    MostrarMensaje($"Producto con ID {id} eliminado correctamente.");
                    ActualizarLista();
                    LimpiarCampos();
                }
                else
                {
                    MessageBox.Show($"No se encontro un producto con ID {id}.", "No encontrado",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Ingresa un ID numerico valido.", "Error de formato",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                string textoBusqueda = txtNombre.Text.Trim();

                if (string.IsNullOrEmpty(textoBusqueda))
                {
                    MessageBox.Show("Escribe un nombre (o parte de el) en el campo Nombre para buscar.",
                        "Dato requerido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var resultados = gestor.BuscarPorNombre(textoBusqueda);

                lstProductos.Items.Clear();
                if (resultados.Count == 0)
                {
                    MostrarMensaje("No se encontraron productos con ese nombre.");
                }
                else
                {
                    foreach (Producto p in resultados)
                    {
                        lstProductos.Items.Add(p.ToString());
                    }
                    MostrarMensaje($"Se encontraron {resultados.Count} producto(s).");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            ActualizarLista();
            MostrarMensaje($"Mostrando todos los productos ({gestor.ObtenerTodos().Count}).");
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                gestor.GuardarEnArchivo();
                MostrarMensaje("Inventario guardado correctamente en archivo binario.");
            }
            catch (IOException ex)
            {
                MessageBox.Show("Error de entrada/salida: " + ex.Message, "Error de E/S",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado al guardar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            try
            {
                gestor.CargarDesdeArchivo();
                ActualizarLista();
                MostrarMensaje("Inventario cargado correctamente desde archivo binario.");
            }
            catch (FileNotFoundException ex)
            {
                MessageBox.Show(ex.Message, "Archivo no encontrado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (IOException ex)
            {
                MessageBox.Show("Error de entrada/salida: " + ex.Message, "Error de E/S",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado al cargar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReporte_Click(object sender, EventArgs e)
        {
            try
            {
                double valorTotal = gestor.ValorTotalInventario();
                var bajoStock = gestor.ProductosBajoStock(5);

                string reporte = $"=== REPORTE DE INVENTARIO ===\r\n";
                reporte += $"Total de productos: {gestor.ObtenerTodos().Count}\r\n";
                reporte += $"Valor total del inventario: {valorTotal:C2}\r\n\r\n";
                reporte += $"Productos con bajo stock (menos de 5 unidades): {bajoStock.Count}\r\n";

                foreach (Producto p in bajoStock)
                {
                    reporte += $"  - {p.Nombre} (Cantidad: {p.Cantidad})\r\n";
                }

                txtMensajes.Text = reporte;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado al generar el reporte: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarLista()
        {
            lstProductos.Items.Clear();
            foreach (Producto p in gestor.ObtenerTodos())
            {
                lstProductos.Items.Add(p.ToString());
            }
        }

        private void MostrarMensaje(string mensaje)
        {
            txtMensajes.Text = mensaje;
        }

        private void LimpiarCampos()
        {
            txtId.Clear();
            txtNombre.Clear();
            txtCategoria.Clear();
            txtCantidad.Clear();
            txtPrecio.Clear();
        }
    }
}
