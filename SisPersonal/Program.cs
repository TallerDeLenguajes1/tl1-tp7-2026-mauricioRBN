
namespace SisPersonal
{
    class program
    {
        static void Main(string[] args)
        {
            //Empleado 1
            DateTime Nacimiento1=new DateTime(1990,5,29);
            DateTime Ingreso1=new DateTime(2015,1,5);
            Empleado empleado1=new Empleado(
                "Carlos",
                "Herrera",
                Nacimiento1,
                "Casado",
                Ingreso1,
                571000.0,
                Cargos.Especialista
            );
            //Empleado2
            DateTime Nacimiento2=new DateTime(2003,8,21);
            DateTime Ingreso2= new DateTime(2021,4,8);

            Empleado empleado2= new Empleado(
                "Mario",
                "Fernandez",
                Nacimiento2,
                "Casado",
                Ingreso2,
                1532000.0,
                Cargos.Ingeniero
            
            );

             //Empleado3
            DateTime Nacimiento3=new DateTime(2007,8,21);
            DateTime Ingreso3= new DateTime(2025,4,8);

            Empleado empleado3= new Empleado(
                "Jorge",
                "Salas",
                Nacimiento3,
                "Soltero",
                Ingreso3,
                250000.0,
                Cargos.Administrativo
            
            );

            double MontoTotalAPagar=empleado1.Salario+empleado2.Salario+empleado3.Salario;
            Console.WriteLine($"MONTO TOTAL A PAGAR EN CONCEPTO DE SALARIOS: ${MontoTotalAPagar:N2}");

            Console.WriteLine($"EMPLEADO 1: {empleado1.Apellido}, {empleado1.Nombre}");
            Console.WriteLine($"Cargo: {empleado1.Cargo} | Estado Civil: {empleado1.EstadoCivil}");
            Console.WriteLine($"Edad: {empleado1.Edad} años | Antiguedad: {empleado1.Antiguedad} años");
            Console.WriteLine($"Años restantes para jubilacion: {empleado1.AniosParaJubirse}");
            Console.WriteLine($"Sueldo Basico: ${empleado1.SueldoBasico:N2}");
            Console.WriteLine($"SALARIO: ${empleado1.Salario:N2}\n");

            Console.WriteLine($"EMPLEADO 2: {empleado2.Apellido}, {empleado2.Nombre}");
            Console.WriteLine($"Cargo: {empleado2.Cargo} | Estado Civil: {empleado2.EstadoCivil}");
            Console.WriteLine($"Edad: {empleado2.Edad} años | Antiguedad: {empleado2.Antiguedad} años");
            Console.WriteLine($"Años restantes para jubilacion: {empleado2.AniosParaJubirse}");
            Console.WriteLine($"Sueldo Basico: ${empleado2.SueldoBasico:N2}");
            Console.WriteLine($"SALARIO: ${empleado2.Salario:N2}\n");

            Console.WriteLine($"EMPLEADO 3: {empleado3.Apellido}, {empleado3.Nombre}");
            Console.WriteLine($"Cargo: {empleado3.Cargo} | Estado Civil: {empleado3.EstadoCivil}");
            Console.WriteLine($"Edad: {empleado3.Edad} años | Antiguedad: {empleado3.Antiguedad} años");
            Console.WriteLine($"Años restantes para jubilacion: {empleado3.AniosParaJubirse}");
            Console.WriteLine($"Sueldo Basico: ${empleado3.SueldoBasico:N2}");
            Console.WriteLine($"SALARIO: ${empleado3.Salario:N2}\n");

            
            

            Console.ReadKey();
        }
    }
}