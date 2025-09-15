using System;

public class Circulo : Figure
{
    public double Radio { get; set; }

    public Circulo(string nombre, double radio) : base(nombre)
    {
        Radio = radio;
    }

    public override double CalcularArea() => Math.PI * Math.Pow(Radio, 2);
    public override double CalcularPerimetro() => 2 * Math.PI * Radio;
}