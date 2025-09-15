public class Cuadrado : Figure
{
    public double Lado { get; set; }

    public Cuadrado(string nombre, double lado) : base(nombre)
    {
        Lado = lado;
    }

    public override double CalcularArea() => Lado * Lado;
    public override double CalcularPerimetro() => 4 * Lado;
}