using System;

// CLASE PROTEGIDA (Encapsulación aplicada)
public class Heroe 
{
    private string nombre; 
    private int puntosVida;

    // Propiedad para puntosVida
    public int PuntosVida
    {
        get { return puntosVida; }
        set 
        {
            if (value < 0)
                puntosVida = 0;
            else
                puntosVida = value;
        }
    }

    // Propiedad para nombre (opcional pero recomendable)
    public string Nombre
    {
        get { return nombre; }
        set { nombre = value; }
    }
}

class Program 
{
    static void Main() 
    {
        Heroe miHeroe = new Heroe();
        
        miHeroe.Nombre = "Arturo";
        miHeroe.PuntosVida = -500; // Ahora se corrige automáticamente a 0

        Console.WriteLine("Héroe: " + miHeroe.Nombre + "Vida:" + miHeroe.PuntosVida );

        Console.ReadKey();
    }
}