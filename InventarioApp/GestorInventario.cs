using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventarioApp
{
    public class GestorInventario
    {
        private List<Producto> productos;
        private const string NOMBRE_ARCHIVO = "inventario.dat";

        public GestorInventario()
        {
            productos = new List<Producto>();
        }

        public List<Producto> ObtenerTodos()
        {
            return productos;
        }

        public void Agregar(Producto producto)
        {
            productos.Add(producto);
        }

        public bool Editar(int id, string nombre, string categoria, int cantidad, double precio)
        {
            Producto producto = BuscarPorId(id);
            if (producto == null)
            {
                return false;
            }
            producto.Nombre = nombre;
            producto.Categoria = categoria;
            producto.Cantidad = cantidad;
            producto.Precio = precio;
            return true;
        }

        public bool Eliminar(int id)
        {
            Producto producto = BuscarPorId(id);
            if (producto == null)
            {
                return false;
            }
            productos.Remove(producto);
            return true;
        }

        public Producto BuscarPorId(int id)
        {
            foreach (Producto p in productos)
            {
                if (p.Id == id)
                {
                    return p;
                }
            }
            return null;
        }

        public List<Producto> BuscarPorNombre(string textoBusqueda)
        {
            List<Producto> resultado = new List<Producto>();
            foreach (Producto p in productos)
            {
                if (p.Nombre.ToLower().Contains(textoBusqueda.ToLower()))
                {
                    resultado.Add(p);
                }
            }
            return resultado;
        }

        public double ValorTotalInventario()
        {
            double total = 0;
            foreach (Producto p in productos)
            {
                total += p.ValorTotal();
            }
            return total;
        }

        public List<Producto> ProductosBajoStock(int umbral)
        {
            List<Producto> resultado = new List<Producto>();
            foreach (Producto p in productos)
            {
                if (p.Cantidad < umbral)
                {
                    resultado.Add(p);
                }
            }
            return resultado;
        }

        // ===== PERSISTENCIA CON ARCHIVOS BINARIOS =====

        public void GuardarEnArchivo()
        {
            try
            {
                using (FileStream fs = new FileStream(NOMBRE_ARCHIVO, FileMode.Create))
                using (BinaryWriter writer = new BinaryWriter(fs))
                {
                    writer.Write(productos.Count);

                    foreach (Producto p in productos)
                    {
                        writer.Write(p.Id);
                        writer.Write(p.Nombre);
                        writer.Write(p.Categoria);
                        writer.Write(p.Cantidad);
                        writer.Write(p.Precio);
                    }
                }
            }
            catch (IOException ex)
            {
                throw new IOException("Error de entrada/salida al guardar el archivo: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error inesperado al guardar el inventario: " + ex.Message, ex);
            }
        }

        public void CargarDesdeArchivo()
        {
            if (!File.Exists(NOMBRE_ARCHIVO))
            {
                throw new FileNotFoundException($"No se encontro el archivo '{NOMBRE_ARCHIVO}'. Guarda el inventario primero.");
            }

            try
            {
                List<Producto> productosCargados = new List<Producto>();

                using (FileStream fs = new FileStream(NOMBRE_ARCHIVO, FileMode.Open))
                using (BinaryReader reader = new BinaryReader(fs))
                {
                    int cantidadProductos = reader.ReadInt32();

                    for (int i = 0; i < cantidadProductos; i++)
                    {
                        int id = reader.ReadInt32();
                        string nombre = reader.ReadString();
                        string categoria = reader.ReadString();
                        int cantidad = reader.ReadInt32();
                        double precio = reader.ReadDouble();

                        productosCargados.Add(new Producto(id, nombre, categoria, cantidad, precio));
                    }
                }

                productos = productosCargados;
            }
            catch (EndOfStreamException ex)
            {
                throw new IOException("El archivo de inventario esta corrupto o incompleto: " + ex.Message, ex);
            }
            catch (IOException ex)
            {
                throw new IOException("Error de entrada/salida al cargar el archivo: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error inesperado al cargar el inventario: " + ex.Message, ex);
            }
        }
    }
}
