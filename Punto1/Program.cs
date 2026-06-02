using EspacioCalculadora;
//creo un nuevo objeto (calculadora)
Calculadora MiCalculadora = new Calculadora();
bool continuar= true;
while (continuar)
{
    Console.WriteLine($"Resultado: {MiCalculadora.Resultado}");
    Console.WriteLine("Elija una operacion:\n");
    Console.WriteLine("1 - Sumar");
    Console.WriteLine("2 - Restar");
    Console.WriteLine("3 - Multiplicar");
    Console.WriteLine("4 - Dividir");
    Console.WriteLine("5 - Limpiar");
    Console.WriteLine("6 - Salir");

    string opcion=Console.ReadLine();

    if (opcion == "6")
    {
        continuar=false;
        Console.WriteLine("ADIOS");
    }
    double numero=0;
    if(opcion=="1" || opcion=="2" || opcion=="3" || opcion == "4")
    {
        Console.WriteLine("Ingrese el numero: ");
        double.TryParse(Console.ReadLine(),out numero);
    }

    switch (opcion)
    {
        case "1":
            MiCalculadora.Sumar(numero);
            break;
        case "2":
            MiCalculadora.Restar(numero);
            break;
        case "3":
            MiCalculadora.Multiplicar(numero);
            break;
        case "4":
            MiCalculadora.Dividir(numero);
            break;
        case "5":
            MiCalculadora.Limpiar();
            break;
        default:
            Console.WriteLine("Opcion Invalida");
            break;
    }
}