namespace BikeRental.API.DTOs
{
    public class BicicletaDto
    {
        public string Codigo { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public decimal TarifaPorHora { get; set; }
        public string Estado { get; set; } = string.Empty;
    }
}