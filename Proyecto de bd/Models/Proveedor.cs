using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Proyecto_de_bd.Models
{
    public class Proveedor
    {
        [Key]
        public int IdProveedor { get; set; }

        [Required, StringLength(100)]
        public string Nombre { get; set; }

        [StringLength(20)]
        public string Telefono { get; set; }

        [StringLength(200)]
        public string Direccion { get; set; }

        // Relación N:M con Medicamentos
        public virtual ICollection<Medicamento> Medicamentos { get; set; }
    }
}