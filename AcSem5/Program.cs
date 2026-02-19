using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AcSem5
{
    internal class Program
    {


        class Persona
        {
            public string Nombre { get; set; }
            public int Edad { get; set; }
            public int MesNacimiento { get; set; }
            public string Nacionalidad { get; set; }

            public void ImprimirDatos()
            {
                Console.WriteLine("--------- Datos personales ----------");
                Console.WriteLine($"Nombre: {Nombre}");
                Console.WriteLine($"Edad: {Edad}");
                Console.WriteLine($"Mes de Nacimiento: {MesNacimiento}");
                Console.WriteLine($"Nacionalidad: {Nacionalidad}");
                Console.WriteLine($"Signo zodiacal: {ObtenerSignoZodiacal(MesNacimiento)}");
            }
            private string ObtenerSignoZodiacal(int mesNacimiento)
            {
                switch (mesNacimiento)
                {
                    case 1:
                        return "Capricornio / Acuario";
                    case 2:
                        return "Acuario / Piscis " ;
                    case 3:
                        return "Piscis / Aries";
                    case 4:
                        return "Aries / Tauro";
                    case 5:
                        return "Tauro / Géminis";
                    case 6:
                        return "Géminis / Cáncer";
                    case 7:
                        return "Cáncer / Leo";
                    case 8:
                        return "Leo / Virgo";
                    case 9:
                        return "Virgo / Libra";
                    case 10:
                        return "Libra / Escorpio";
                    case 11:
                        return "Escorpio / Sagitario";
                    case 12:
                        return "Sagitario / Capricornio";
                    default:
                        return "Mes de nacimiento inválido";
                }
            }
        }

        class Auto
        {
            public string Marca { get; set; }
            public string Modelo { get; set; }
            public string Tipo { get; set; }
            public int Año { get; set; }

            public void ImprimirDatos()
            {
                Console.WriteLine("--------- Datos del auto ----------");
                Console.WriteLine($"Marca: {Marca}");
                Console.WriteLine($"Modelo: {Modelo}");
                Console.WriteLine($"Tipo: {Tipo}");
                Console.WriteLine($"Año: {Año}");
                int capacidad = ObtenerCapacidad(Tipo);
                if (capacidad > 0)
                {
                    Console.WriteLine($"Capacidad máxima: {capacidad} personas");
                }
                else
                {
                    Console.WriteLine("No se reconoce el tipo de auto");
                }
            }

            private int ObtenerCapacidad(string tipo)
            {
                switch (tipo.ToLower())
                {
                    case "sedan":
                        return 5;
                    case "suv":
                        return 7;
                    case "motocicleta":
                        return 2;
                    case "camioneta":
                        return 5;
                    case "autobús":
                        return 4;
                    default:
                        return 0; // No se reconoce el tipo de auto
                }
            }

        }
        static void Main(string[] args)
        {
            // Datos de la persona :)
            Persona persona = new Persona();
            Console.WriteLine("Ingrese el nombre de la persona:");
            persona.Nombre = Console.ReadLine();

            Console.WriteLine("Ingrese la edad:");
            persona.Edad = int.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese el mes de nacimiento (1-12):");
            persona.MesNacimiento = int.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese la nacionalidad:");
            persona.Nacionalidad = Console.ReadLine();

            // Datos del Auto :D
            Auto auto = new Auto();
            Console.WriteLine("\nIngrese la marca del auto:");
            auto.Marca = Console.ReadLine();

            Console.WriteLine("Ingrese el modelo del auto:");
            auto.Modelo = Console.ReadLine();

            Console.WriteLine("Ingrese el año del auto (en número):");
            auto.Año = int.Parse(Console.ReadLine());

            Console.WriteLine("\nSeleccione el tipo de auto (escriba una opción tal como aparece):");
            Console.WriteLine("Sedán, SUV, Motocicleta, Camioneta, Autobús");
            auto.Tipo = Console.ReadLine();

            // Mostrar los datos $$
            persona.ImprimirDatos();
            auto.ImprimirDatos();
        }



    }
}
