using KeyGeneratorRSA.Services;

var rsaService = new RsaKeyGeneratorService();

while (true)
{
    Console.Clear();
    MostrarMenu();

    var option = Console.ReadLine();

    Console.Clear();

    switch (option)
    {
        case "1":
            rsaService.GenerateBase64Keys();
            Pausar();
            break;

        case "2":
            rsaService.GenerateMoviiPaymentPageKeys();
            Pausar();
            break;

        case "0":
            return;

        default:
            Console.WriteLine("Opción no válida.");
            Pausar();
            break;
    }

}

static void MostrarMenu()
{
    Console.WriteLine("======================================");
    Console.WriteLine("        GENERADOR DE CLAVES RSA       ");
    Console.WriteLine("======================================");
    Console.WriteLine();
    Console.WriteLine("1. Generar claves actuales Base64 PKCS#8 / SPKI");
    Console.WriteLine("2. Generar claves payment page integration - Movii PEM");
    Console.WriteLine("0. Salir");
    Console.WriteLine();
    Console.Write("Seleccione una opción: ");
}

static void Pausar()
{
    Console.WriteLine();
    Console.WriteLine("Presiona cualquier tecla para volver al menú...");
    Console.ReadKey();

    // Cuando vuelva al inicio del while, Console.Clear() limpiará todo.
}
