public class Rombo : Figure
{
    public double D1 { get; set; }
    public double D2 { get; set; }
    public double Lado { get; set; }

    public Rombo(string nombre, double d1, double d2, double lado) : base(nombre)
    {
        D1 = d1;
        D2 = d2;
        Lado = lado;
    }

    public override double CalcularArea() => (D1 * D2) / 2;
    public override double CalcularPerimetro() => 4 * Lado;
}
