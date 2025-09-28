using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Proyecto_de_bd.Models
{
    public class Promocion
    {

        [Key]
        public int IdPromocion { get; set; }

        [StringLength(150)]
        public string Descripcion { get; set; }

        [Range(0, 100)]
        public decimal Porcentaje { get; set; }

        [Required]
        public DateTime FechaInicio { get; set; }

        [Required]
        public DateTime FechaFin { get; set; }

        // Relación N:M con Medicamentos
        public virtual ICollection<Medicamento> Medicamentos { get; set; }
    }
}