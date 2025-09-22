using System;

namespace API.Models
{
    public partial class Compra
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
        public Producto? Producto { get; set; }

    }
}
