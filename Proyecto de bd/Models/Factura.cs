using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Proyecto_de_bd.Models
{
    public class Factura
    {
        [Key]
        public int IdFactura { get; set; }

        [Required]
        public int IdVenta { get; set; }

        [ForeignKey("IdVenta")]
        public virtual Venta Venta { get; set; }

        [Required]
        public decimal Monto_Total { get; set; }
    }
}