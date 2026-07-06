using VentaVehiculos.Models;
using Spectre.Console;

namespace VentaVehiculos.Services
{
    public class VehiculoService
    {
        private List<Vehiculo> vehiculos = new();

        public void AgregarVehiculo()
        {
            int id = AnsiConsole.Ask<int>("ID:");
            string marca = AnsiConsole.Ask<string>("Marca:");
            string modelo = AnsiConsole.Ask<string>("Modelo:");
            int año = AnsiConsole.Ask<int>("Año:");
            decimal precio = AnsiConsole.Ask<decimal>("Precio:");
            string color = AnsiConsole.Ask<string>("Color:");

            vehiculos.Add(new Vehiculo(id, marca, modelo, año, precio, color));

            AnsiConsole.MarkupLine("[green]Vehículo registrado correctamente.[/]");
        }

        public void MostrarVehiculos()
        {
            if (vehiculos.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]No hay vehículos registrados.[/]");
                return;
            }

            var tabla = new Table();

            tabla.Border(TableBorder.Rounded);

            tabla.AddColumn("ID");
            tabla.AddColumn("Marca");
            tabla.AddColumn("Modelo");
            tabla.AddColumn("Año");
            tabla.AddColumn("Precio");
            tabla.AddColumn("Color");

            foreach (var v in vehiculos)
            {
                tabla.AddRow(
                    v.Id.ToString(),
                    v.Marca,
                    v.Modelo,
                    v.Año.ToString(),
                    $"RD${v.Precio}",
                    v.Color
                );
            }

            AnsiConsole.Write(tabla);
        }

        public void EliminarVehiculo()
        {
            if (vehiculos.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]No existen vehículos.[/]");
                return;
            }

            int id = AnsiConsole.Ask<int>("Digite el ID del vehículo:");

            var vehiculo = vehiculos.FirstOrDefault(v => v.Id == id);

            if (vehiculo != null)
            {
                vehiculos.Remove(vehiculo);
                AnsiConsole.MarkupLine("[green]Vehículo eliminado correctamente.[/]");
            }
            else
            {
                AnsiConsole.MarkupLine("[red]No se encontró el vehículo.[/]");
            }
        }
    }
}