using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Proyecto_de_bd.Models
{
    public class DetalleVenta
    {
        [Key]
        public int IdDetalle { get; set; }

        [Required]
        public int IdVenta { get; set; }
        [ForeignKey("IdVenta")]
        public virtual Venta Venta { get; set; }

        [Required]
        public int IdMedicamento { get; set; }
        [ForeignKey("IdMedicamento")]
        public virtual Medicamento Medicamento { get; set; }

        [Required]
        public int Cantidad { get; set; }

        [Required]
        public decimal PrecioUnitario { get; set; }
    }
}