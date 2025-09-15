public class Cometa : Figure
{
    public double D1 { get; set; }
    public double D2 { get; set; }
    public double LadoA { get; set; }
    public double LadoB { get; set; }

    public Cometa(string nombre, double d1, double d2, double ladoA, double ladoB) : base(nombre)
    {
        D1 = d1;
        D2 = d2;
        LadoA = ladoA;
        LadoB = ladoB;
    }

    public override double CalcularArea() => (D1 * D2) / 2;
    public override double CalcularPerimetro() => 2 * (LadoA + LadoB);
}
