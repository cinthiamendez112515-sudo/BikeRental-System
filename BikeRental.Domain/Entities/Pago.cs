using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BikeRental.Domain.Core;

namespace BikeRental.Domain.Entities
{
    [Table("Pagos")]
    public class Pago : BaseEntity
    {
        [Key]
        public int PagoID { get; set; }

        [Required]
        public int ReservaID { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Monto { get; set; }

        [Required]
        public DateTime FechaPago { get; set; }

        [Required]
        [StringLength(30)]
        public string MetodoPago { get; set; } = string.Empty;

        
        [ForeignKey("ReservaID")]
        public virtual Reserva Reserva { get; set; } = null!;
    }
}