public class Paralelogramo : Figure
{
    public double LadoA { get; set; }
    public double BaseP { get; set; }
    public double Altura { get; set; }

    public Paralelogramo(string nombre, double ladoA, double baseP, double altura) : base(nombre)
    {
        LadoA = ladoA;
        BaseP = baseP;
        Altura = altura;
    }

    public override double CalcularArea() => BaseP * Altura;
    public override double CalcularPerimetro() => 2 * (LadoA + BaseP);
}
