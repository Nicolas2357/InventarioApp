using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventarioApp
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Categoria { get; set; }
        public int Cantidad { get; set; }
        public double Precio { get; set; }

        public Producto()
        {
            Nombre = string.Empty;
            Categoria = string.Empty;
        }

        public Producto(int id, string nombre, string categoria, int cantidad, double precio)
        {
            Id = id;
            Nombre = nombre;
            Categoria = categoria;
            Cantidad = cantidad;
            Precio = precio;
        }

        public double ValorTotal()
        {
            return Cantidad * Precio;
        }

        public override string ToString()
        {
            return $"[{Id}] {Nombre} | Categoria: {Categoria} | Cant: {Cantidad} | Precio: {Precio:C2} | Valor: {ValorTotal():C2}";
        }
    }
}