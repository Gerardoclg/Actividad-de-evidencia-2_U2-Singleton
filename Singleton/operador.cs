using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Singleton
{
    public class Operador
    {
        public int Id_Operador { get; set; }
        public string Nombre { get; set; }

        public Operador(int id, string nombre)
        {
            Id_Operador = id;
            Nombre = nombre;
        }

        public void AtiendeEmergencia(String tipoEmergencia)
        {
            Console.WriteLine($"Operador{Nombre} atendiendo emergencia de tipo:{tipoEmergencia}");


            switch (tipoEmergencia)
            {
                case "Intendo de Suicidio":
                    Console.WriteLine("Enviando unidades de apoyo y rescate");
                    break;
                case "Incendio":
                    Console.WriteLine("Enviando Bomberos");
                    break;
                case "Accidente":
                    Console.WriteLine("Enviando paramedicos y oficiales");
                    break;
                case "Violeta":
                    Console.WriteLine("Enviando patrulla Violeta");
                    break;
                case "matrato animal":
                    Console.WriteLine("Enviando patrulla de protección animal");
                    break;
                case "Bombazo":
                    Console.WriteLine("Enviando equipo de desactivación de bombas");
                    break;
                case "proteccion civil":
                    Console.WriteLine("Enviando equipo de protección civil");
                    break;
                default:
                    Console.WriteLine("Tipo de emergencia no reconocido.");
                    break;
            }
        }
    }
    }
