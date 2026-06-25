using Microsoft.Extensions.Configuration;
using ProyectoDron.Data;
using ProyectoDron.Services;

try
{
    IConfiguration configuration =
        new ConfigurationBuilder()
            .SetBasePath(
                Directory.GetCurrentDirectory())
            .AddJsonFile(
                "appsettings.json",
                optional: false,
                reloadOnChange: true)
            .Build();

    string? connectionString =
        configuration.GetConnectionString(
            "PostgresConnection");

    if (string.IsNullOrWhiteSpace(connectionString))
    {
        Console.WriteLine(
            "No se encontró la cadena de conexión.");
        return;
    }

    Console.WriteLine("====================================");
    Console.WriteLine(" SIMULADOR DE TRAYECTORIA DEL DRON ");
    Console.WriteLine("====================================");
    Console.WriteLine();

    Console.Write("Ingrese tamaño del terreno (N): ");
    int n = Convert.ToInt32(
        Console.ReadLine());

    Console.Write("Ingrese coordenada X inicial: ");
    int inicioX = Convert.ToInt32(
        Console.ReadLine());

    Console.Write("Ingrese coordenada Y inicial: ");
    int inicioY = Convert.ToInt32(
        Console.ReadLine());

    if (n <= 0)
    {
        Console.WriteLine(
            "El tamaño del terreno debe ser mayor a 0.");
        return;
    }

    if (inicioX < 0 ||
        inicioX >= n ||
        inicioY < 0 ||
        inicioY >= n)
    {
        Console.WriteLine(
            "Las coordenadas iniciales son inválidas.");
        return;
    }

    DroneSolver solver =
        new DroneSolver(n);

    int alcanzables =
        solver.ContarAlcanzables(
            inicioX,
            inicioY);

    Console.WriteLine();
    Console.WriteLine(
        $"Parcelas alcanzables: {alcanzables}");

    bool exito =
        solver.Resolver(
            inicioX,
            inicioY);

    Console.WriteLine();

    if (exito)
    {
        Console.WriteLine(
            "SOLUCIÓN ENCONTRADA");
    }
    else
    {
        Console.WriteLine(
            "NO SE ENCONTRÓ SOLUCIÓN");
    }

    Console.WriteLine();
    Console.WriteLine("TABLERO FINAL");
    Console.WriteLine("-------------");

    solver.MostrarTablero();

    if (exito)
    {
        DatabaseManager db =
            new DatabaseManager(
                connectionString);

        int masterId =
            db.GuardarEjecucion(
                n,
                inicioX,
                inicioY);

        db.GuardarMovimientos(
            masterId,
            solver.ObtenerRecorrido());

        Console.WriteLine();
        Console.WriteLine(
            $"Ejecución almacenada con ID: {masterId}");

        db.MostrarUltimosMovimientos(5);
    }
}
catch (FormatException)
{
    Console.WriteLine(
        "Debe ingresar únicamente números enteros.");
}
catch (Exception ex)
{
    Console.WriteLine();
    Console.WriteLine(
        "Ocurrió un error:");

    Console.WriteLine(
        ex.Message);
}