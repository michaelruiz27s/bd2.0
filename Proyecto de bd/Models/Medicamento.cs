using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Proyecto_de_bd.Models
{
    public class Medicamento
    {
        [Key]
        public int IdMedicamento { get; set; }

        [Required, StringLength(100)]
        public string Nombre { get; set; }

        [StringLength(200)]
        public string Descripcion { get; set; }

        // Relación 1:1 con Inventario
        public virtual Inventario Inventario { get; set; }

        // Relación N:M con Proveedores
        public virtual ICollection<Proveedor> Proveedores { get; set; }

        // Relación N:M con Promociones
        public virtual ICollection<Promocion> Promociones { get; set; }
    }
}