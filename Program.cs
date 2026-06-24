using Microsoft.Extensions.Configuration;
using DroneInspection;


IConfiguration config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .Build();

string? connectionString = config.GetConnectionString("PostgreSQL");
if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.WriteLine("ERROR: No se encontró la cadena de conexión en appsettings.json.");
    return;
}

Console.WriteLine("=== SISTEMA DE NAVEGACIÓN - DRON DE INSPECCIÓN ===");
Console.WriteLine();


int n = 0;
while (true)
{
    Console.Write("Ingrese el tamaño del terreno N (entero >= 1): ");
    string? inputN = Console.ReadLine();
    if (int.TryParse(inputN, out int parsedN) && parsedN >= 1)
    {
        n = parsedN;
        break;
    }
    Console.WriteLine("  -> Valor inválido. N debe ser un entero mayor o igual a 1.");
}


int inicioX = 0;
while (true)
{
    Console.Write($"Ingrese la coordenada X de despegue (fila, rango [0, {n - 1}]): ");
    string? inputX = Console.ReadLine();
    if (int.TryParse(inputX, out int parsedX) && parsedX >= 0 && parsedX <= n - 1)
    {
        inicioX = parsedX;
        break;
    }
    Console.WriteLine($"  -> Valor inválido. X debe estar en el rango [0, {n - 1}].");
}


int inicioY = 0;
while (true)
{
    Console.Write($"Ingrese la coordenada Y de despegue (columna, rango [0, {n - 1}]): ");
    string? inputY = Console.ReadLine();
    if (int.TryParse(inputY, out int parsedY) && parsedY >= 0 && parsedY <= n - 1)
    {
        inicioY = parsedY;
        break;
    }
    Console.WriteLine($"  -> Valor inválido. Y debe estar en el rango [0, {n - 1}].");
}

Console.WriteLine();
Console.WriteLine($"Terreno: {n}x{n}  |  Despegue: ({inicioX}, {inicioY})");
Console.WriteLine("Calculando recorrido...");
Console.WriteLine();


AlgoritmoVuelo algoritmo = new AlgoritmoVuelo(n);
bool exito = algoritmo.Resolver(inicioX, inicioY);


int[,] terreno = algoritmo.Terreno;


int maxVal = algoritmo.TotalAlcanzables - 1;
int ancho = maxVal.ToString().Length;
if (ancho < 1) ancho = 1;

Console.WriteLine("=== MAPA DEL RECORRIDO ===");
for (int f = 0; f < n; f++)
{
    for (int c = 0; c < n; c++)
    {
        if (c > 0) Console.Write("  ");
        if (terreno[f, c] == -1)
            Console.Write(".".PadLeft(ancho));
        else
            Console.Write(terreno[f, c].ToString().PadLeft(ancho));
    }
    Console.WriteLine();
}
Console.WriteLine();

if (!exito)
{
    Console.WriteLine($"RESULTADO: SIN SOLUCIÓN.");
    Console.WriteLine($"El dron puede alcanzar {algoritmo.TotalAlcanzables} parcela(s) " +
                      $"desde ({inicioX}, {inicioY}), pero no existe ninguna ruta que " +
                      $"las cubra todas sin repetir.");
    return;
}

Console.WriteLine($"RESULTADO: ÉXITO.");
Console.WriteLine($"El dron cubrió {algoritmo.TotalAlcanzables} parcela(s) " +
                  $"de {n * n} parcela(s) del terreno.");
Console.WriteLine();


Console.WriteLine("Guardando en la base de datos...");
try
{
    Persistencia db = new Persistencia(connectionString);
    int idGenerado = db.GuardarEjecucion(n, inicioX, inicioY, algoritmo.Secuencia);

    Console.WriteLine($"¡Registro guardado exitosamente! ID de simulación: {idGenerado}");
    Console.WriteLine();

    Console.WriteLine("=== ÚLTIMOS 5 PASOS DEL RECORRIDO (reconstruidos) ===");
    var ultimos5 = db.ObtenerUltimos5(idGenerado);

    if (ultimos5.Count == 0)
    {
        Console.WriteLine("No se encontraron registros.");
    }
    else
    {
        Console.WriteLine($"{"Paso Real",-12}  {"Fila (X)",-10}  {"Col (Y)",-10}");
        Console.WriteLine(new string('-', 38));

        foreach (var (pasoReal, x, y) in ultimos5)
        {
            Console.WriteLine($"{pasoReal,-12}  {x,-10}  {y,-10}");
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine($"ERROR al guardar en la base de datos: {ex.Message}");
    Console.WriteLine("Verifique la cadena de conexión en appsettings.json y que " +
                      "PostgreSQL esté en ejecución con las tablas creadas.");
}

Console.WriteLine();
Console.WriteLine("=== FIN DE LA SIMULACIÓN ===");
