public class Trapecio : Figure
{
    public double LadoA { get; set; }
    public double BaseB { get; set; }
    public double LadoC { get; set; }
    public double BaseD { get; set; }
    public double Altura { get; set; }

    public Trapecio(string nombre, double ladoA, double baseB, double ladoC, double baseD, double altura) : base(nombre)
    {
        LadoA = ladoA;
        BaseB = baseB;
        LadoC = ladoC;
        BaseD = baseD;
        Altura = altura;
    }

    public override double CalcularArea() => (BaseB + BaseD) * Altura / 2;
    public override double CalcularPerimetro() => LadoA + BaseB + LadoC + BaseD;
}
