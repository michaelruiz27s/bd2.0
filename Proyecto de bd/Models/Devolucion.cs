using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Proyecto_de_bd.Models
{
    public class Devolucion
    {
        [Key]
        public int IdDevolucion { get; set; }

        [Required]
        public int IdMedicamento { get; set; }

        [ForeignKey("IdMedicamento")]
        public virtual Medicamento Medicamento { get; set; }

        [Required]
        public int Cantidad { get; set; }

        [StringLength(200)]
        public string Motivo { get; set; }

        public DateTime FechaDevolucion { get; set; } = DateTime.Now;
    }
}