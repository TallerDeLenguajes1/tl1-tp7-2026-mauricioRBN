using System;

namespace SisPersonal
{
    public enum Cargos
    {
        Auxiliar,
        Administrativo,
        Ingeniero,
        Especialista,
        Investigador
    }
    public class Empleado  
    {
        //Creo las variables privadas para no se pueda alterar
        //  la informacion que almacenan una vez cargadas.
        // Estan estrechamente relacionadas con el "new" que 
        // se utiliza posteriormente en program.cs 
        private string nombre;
        private string apellido;
        private DateTime fechaNacimiento;
        private string estadoCivil;
        private DateTime fechaIngreso;
        private double sueldoBasico;
        private Cargos cargo;

        //La informacion que recibe la funcion NO SON LAS DECLARADAS COMO PRIVADAS,estas 
        //solo son las que se reciben como dato para luego ser almaceandas en privado.
        //Las que si son PRIVADAS, son aquellas que estan acompañadas del this:  this.VarPriv=VarDato
        public Empleado(string nombre, string apellido, DateTime fechaNacimiento,string estadoCivil,DateTime fechaIngreso, double sueldoBasico, Cargos cargo)
        {
            this.nombre=nombre;
            this.apellido=apellido;
            this.fechaNacimiento=fechaNacimiento;
            this.estadoCivil=estadoCivil;
            this.fechaIngreso=fechaIngreso;
            this.sueldoBasico=sueldoBasico;
            this.cargo=cargo;
        }
        //Estas variables publicas solo son muestras de 
        // las variables privadadas decalradas y asignadas anteriormente. 
        // Osea que una vez guardados los datos de la persona
        // ,solo podremos visualizar su contenido sin modificarlo.
        public string Nombre => nombre;
        public string Apellido=>apellido;
        public DateTime FechaDeNacimiento=>fechaNacimiento;
        public string EstadoCivil=>estadoCivil;
        public DateTime FechaDeIngreso=>fechaIngreso;
        public double SueldoBasico=>sueldoBasico;
        public Cargos Cargo=>cargo;


        //apartado b
        public int Antiguedad //terminar
        {
            get
            {
                DateTime hoy=DateTime.Today;
                int antiguedad = hoy.Year-fechaIngreso.Year;
                if (fechaIngreso > hoy.AddYears(-antiguedad))
                {
                    antiguedad--;
                }
                return antiguedad;
            }
        }
        public int Edad //terminar
        { 
            get
            {
                DateTime hoy=DateTime.Today;
                int edad=hoy.Year-fechaNacimiento.Year;
                if (fechaNacimiento > hoy.AddYears(-edad))
                {
                    edad--;
                }
                return edad;
            }
        }
        public int AniosParaJubirse
        {
            get
            {
                int faltantes=65-Edad;
                return faltantes<0?0:faltantes;
            }
        }

        public double Salario
        {
            get
            {
                double adicional;
                adicional=Antiguedad/100.0;

                if(cargo==Cargos.Ingeniero || cargo == Cargos.Especialista)
                {
                    adicional=adicional+(adicional*0.5);     

                    if (estadoCivil == "Casado")
                    {
                        adicional=adicional+150000;                        
                    }
                }

                double SalarioFinal=sueldoBasico+adicional;
                return SalarioFinal;
                
            }
        }


    }
}

