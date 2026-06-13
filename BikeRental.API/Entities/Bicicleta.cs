namespace BikeRental.API.Entities
{
    public class Bicicleta
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Tipo { get; set; }
        public decimal TarifaPorHora { get; set; }
        public string Estado { get; set; }
    }
}