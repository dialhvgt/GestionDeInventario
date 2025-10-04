using System;
using System.Collections.Generic;

namespace GestionDeInventario
{
    public class Categoria
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Nombre { get; set; } = string.Empty;
        public override string ToString() => Nombre;
    }

    public class Producto
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Nombre { get; set; } = string.Empty;
        public Categoria Categoria { get; set; } = null!;
        public decimal PrecioUnitario { get; set; }
        public int Cantidad { get; set; }
        public List<Movimiento> Movimientos { get; set; } = new List<Movimiento>();
    }

    public class Movimiento
    {
        public DateTime Fecha { get; set; } = DateTime.Now;
        public bool EsEntrada { get; set; }
        public int Cantidad { get; set; }
        public string Nota { get; set; } = string.Empty;
    }

    public static class InventarioData
    {
        public static List<Categoria> Categorias { get; } = new List<Categoria>();
        public static List<Producto> Productos { get; } = new List<Producto>();

        public static decimal ValorTotalInventario()
        {
            decimal total = 0;
            foreach (var p in Productos)
                total += p.PrecioUnitario * p.Cantidad;
            return total;
        }

        public static Producto? ProductoConMayorStock()
        {
            Producto? best = null;
            foreach (var p in Productos)
            {
                if (best == null || p.Cantidad > best.Cantidad) best = p;
            }
            return best;
        }
    }
}
