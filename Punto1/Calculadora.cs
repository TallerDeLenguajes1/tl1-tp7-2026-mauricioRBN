namespace EspacioCalculadora;
public class Calculadora
{
    //atributo privado para que no se pueda modificar 
    private double dato;

    //propiedad publica 
    public double Resultado
    {
        get => dato; //retorna la variable resultado a program.cs
    }
    //metodos
    public void Sumar(double Termino)
    {
        dato+=Termino;
    }
    public void Restar(double Termino)
    {
        dato-=Termino;
    }
    public void Multiplicar(double Termino)
    {
        dato*=Termino;
    }
    public void Dividir(double Termino)
    {
        if (Termino != 0)
        {
            dato/=Termino;
        }
        else
        {
            Console.WriteLine("Error:No se puede dividir por cero");
        }
    }
    public void Limpiar()
    {
        dato=0;
    }
}