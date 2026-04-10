using System;

namespace Clase1.Logica.IO;

public class ConsolaWrapper : IConsola
{
    public void Escribir(string texto) => Console.Write(texto);
    public void EscribirLinea(string texto = "") => Console.WriteLine(texto);

    
    public char LeerTecla() => Console.ReadKey().KeyChar;

    public int LeerNumero()
    {
        int numero;
        while (!int.TryParse(Console.ReadLine(), out numero) || numero > 100 || numero < 1)
        {
            Console.WriteLine("Ingresá un número válido:");
        }
        return numero;
    }

}
