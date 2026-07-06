using Spectre.Console;
using VentaVehiculos.Services;

VehiculoService servicio = new VehiculoService();

bool salir = false;

while (!salir)
{
    AnsiConsole.Clear();

    var opcion = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
        .Title("[yellow]SISTEMA DE VENTA DE VEHÍCULOS[/]")
        .AddChoices(
            "Registrar Vehículo",
            "Listar Vehículos",
            "Eliminar Vehículo",
            "Salir"));

    switch (opcion)
    {
        case "Registrar Vehículo":
            servicio.AgregarVehiculo();
            break;

        case "Listar Vehículos":
            servicio.MostrarVehiculos();
            break;

        case "Eliminar Vehículo":
            servicio.EliminarVehiculo();
            break;

        case "Salir":
            salir = true;
            break;
    }

    if (!salir)
    {
        AnsiConsole.MarkupLine("\n[blue]Presione ENTER para continuar...[/]");
        Console.ReadLine();
    }
}
