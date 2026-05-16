// ==========================================================
// SISTEMA DE INVENTARIO - Clase 1.2
// Estado: Estructura profesional configurada
// ==========================================================


using System.Reflection;

var assembly = Assembly.GetExecutingAssembly();
var version =assembly.GetName();

Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
Console.WriteLine("║      SISTEMA DE GESTIÓN DE INVENTARIO                    ║");
Console.WriteLine("╚══════════════════════════════════════════════════════════╝");
Console.WriteLine();
Console.WriteLine($"Version:{version}");
Console.WriteLine($"Plataforma: {Environment.OSVersion}");
Console.WriteLine($".NET Version: {Environment.Version}");
Console.WriteLine();
Console.WriteLine("structure of Project");
Console.WriteLine("Configuration csproj");
Console.WriteLine("Create folder - src");
Console.WriteLine("Configurate Metadato");