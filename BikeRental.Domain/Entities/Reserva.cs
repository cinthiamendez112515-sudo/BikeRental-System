using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BikeRental.Domain.Core;

namespace BikeRental.Domain.Entities
{
    [Table("Reservas")]
    public class Reserva : BaseEntity
    {
        [Key]
        public int ReservaID { get; set; }

        [Required]
        public int ClienteID { get; set; }

        [Required]
        public int BicicletaID { get; set; }

        [Required]
        public DateTime FechaInicio { get; set; }

        [Required]
        public DateTime FechaFin { get; set; }

        [Required]
        [StringLength(20)]
        public string EstadoReserva { get; set; } = string.Empty;

        // Propiedades de navegación inicializadas para evitar advertencias de nulabilidad
        [ForeignKey("ClienteID")]
        public virtual Cliente Cliente { get; set; } = null!;

        [ForeignKey("BicicletaID")]
        public virtual Bicicleta Bicicleta { get; set; } = null!;
    }
}