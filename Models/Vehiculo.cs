namespace VentaVehiculos.Models
{
    public class Vehiculo
    {
        public int Id { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Año { get; set; }
        public decimal Precio { get; set; }
        public string Color { get; set; }

        public Vehiculo(int id, string marca, string modelo, int año, decimal precio, string color)
        {
            Id = id;
            Marca = marca;
            Modelo = modelo;
            Año = año;
            Precio = precio;
            Color = color;
        }
    }
}