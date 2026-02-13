using System;

namespace HolaMundoDevOps
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("¡Hola Mundo desde DevOps ITLA!");
            Console.WriteLine("Este programa se ejecuta con GitHub Actions");
            
            DateTime fecha = DateTime.Now;
            Console.WriteLine($"Ejecutado el: {fecha:dd/MM/yyyy HH:mm:ss}");
            
            Console.WriteLine("\n programa ejecutado exitosamente");
        }
    }
}