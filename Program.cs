static double Sumar(double a, double b) => a + b;
static double Restar(double a, double b) => a - b;
static double Multiplicar(double a, double b) => a * b;
static double Dividir(double a, double b) => b == 0 ? double.NaN : a / b;

static void ValidarEdad(int edad)
{
    if (edad < 18)
    {
        Console.WriteLine("Acceso Denegado");
    }
    else
    {
        Console.WriteLine("Bienvenido");
    }
}

static void CrearPerfil(string nombre, string hobby = "Dormir")
{
    Console.WriteLine($"Perfil creado:\n - Nombre: {nombre}\n - Hobby: {hobby}");
}

// --- Programa Principal ---

Console.WriteLine("=== Calculadora Modular ===");

Console.Write("Ingrese el primer número: ");
var inputA = Console.ReadLine() ?? "";
Console.Write("Ingrese el segundo número: ");
var inputB = Console.ReadLine() ?? "";

if (double.TryParse(inputA, out var a) && double.TryParse(inputB, out var b))
{
    Console.WriteLine($"Suma: {Sumar(a, b)}");
    Console.WriteLine($"Resta: {Restar(a, b)}");
    Console.WriteLine($"Multiplicación: {Multiplicar(a, b)}");
    Console.WriteLine($"División: {Dividir(a, b)}");
}
else
{
    Console.WriteLine("Entrada inválida. Por favor ingrese números válidos.");
}

Console.WriteLine();
Console.WriteLine("=== Validador de Acceso ===");
Console.Write("Ingrese su edad: ");
var inputEdad = Console.ReadLine() ?? "";
if (int.TryParse(inputEdad, out var edad))
{
    ValidarEdad(edad);
}
else
{
    Console.WriteLine("Edad inválida.");
}

Console.WriteLine();
Console.WriteLine("=== Formulario Flexible ===");

Console.Write("Ingrese nombre para el primer perfil: ");
var nombre1 = Console.ReadLine() ?? "";
Console.Write("Ingrese hobby para el primer perfil (deje vacío para Dormir): ");
var hobby1 = Console.ReadLine() ?? "";
if (string.IsNullOrWhiteSpace(nombre1))
{
    Console.WriteLine("Nombre obligatorio. No se creó el perfil 1.");
}
else
{
    CrearPerfil(nombre1, string.IsNullOrWhiteSpace(hobby1) ? "Dormir" : hobby1);
}

Console.WriteLine();
Console.Write("Ingrese nombre para el segundo perfil: ");
var nombre2 = Console.ReadLine() ?? "";
if (string.IsNullOrWhiteSpace(nombre2))
{
    Console.WriteLine("Nombre obligatorio. No se creó el perfil 2.");
}
else
{
    CrearPerfil(nombre2);
}

