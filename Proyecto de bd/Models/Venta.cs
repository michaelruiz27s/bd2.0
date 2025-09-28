using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Proyecto_de_bd.Models
{
    public class Venta
    {
        [Key]
        public int IdVenta { get; set; }

        [Required]
        public int IdUsuario { get; set; }

        [ForeignKey("IdUsuario")]
        public virtual Usuario Usuario { get; set; }

        public DateTime FechaVenta { get; set; } = DateTime.Now;

        // Relación 1:1 con Factura
        public virtual Factura Factura { get; set; }

        // Relación N:M con Medicamentos (detalle)
        public virtual ICollection<DetalleVenta> Detalles { get; set; }
    }
}