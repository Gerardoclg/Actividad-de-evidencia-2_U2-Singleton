using Singleton;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
internal class Program
{
    static void Main(string[] args)
    {
        Central_911 Llamada1 = Central_911.Obtener_Instancia();
        Central_911 Llamada2 = Central_911.Obtener_Instancia();
        Central_911 Llamada3 = Central_911.Obtener_Instancia();
        Central_911 Llamada4 = Central_911.Obtener_Instancia();
        Central_911 Llamada5 = Central_911.Obtener_Instancia();

        Operador op1 = new Operador(1, "Laura");
        Operador op2 = new Operador(2, "Carlos");
        Operador op3 = new Operador(3, "Ana");
        Operador op4 = new Operador(4, "Luis");

        Llamada1.ConectarLlamada(op1, "Incendio");
        Llamada2.ConectarLlamada(op2, "Violeta");
        Llamada1.ConectarLlamada(op3, "Accidente");
        Llamada2.ConectarLlamada(op4, "Intento de suicidio");
        Llamada3.ConectarLlamada(op1, "matrato animal");
        Llamada4.ConectarLlamada(op2, "Bombazo");
        Llamada5.ConectarLlamada(op3, "proteccion civil");

        Console.WriteLine("\nReferenceEquals: "+ ReferenceEquals(Llamada1, Llamada2));

        Console.ReadKey();
    }
}
