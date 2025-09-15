using System;
using System.Collections.Generic;

namespace Geometry
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var circulo = new Circulo(nameof(Circulo), 5);
            var cuadrado = new Cuadrado(nameof(Cuadrado), 10);
            var rombo = new Rombo(nameof(Rombo), 5, 7, 10);
            var cometa = new Cometa(nameof(Cometa), 7, 6, 5, 8);
            var rectangulo = new Rectangulo(nameof(Rectangulo), 4.568, 67.790);
            var paralelogramo = new Paralelogramo(nameof(Paralelogramo), 14.65, 54.67, 23.09);
            var triangulo = new Triangulo(nameof(Triangulo), 45.56, 12.34, 27.09, 15);
            var trapecio = new Trapecio(nameof(Trapecio), 10, 20, 30, 40, 20);

            var figuras = new List<Figure>()
            {
                circulo, cuadrado, rombo, cometa, rectangulo, paralelogramo, triangulo, trapecio
            };

            foreach (var figura in figuras)
            {
                Console.WriteLine(figura);
            }

            Console.ReadLine();
        }
    }
}

